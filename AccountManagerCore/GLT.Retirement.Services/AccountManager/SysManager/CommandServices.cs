using Amazon.Runtime.Internal.Util;
using JC.Manager.Model.TableEntity;
using SqlSugar;
using System.Text;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.Extensions.Cache;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.SysModels.Main;
using Test.Retirement.Model.TableEntity.Main;
using Machine = Test.Retirement.Model.TableEntity.Main.Machine;

namespace Test.Retirement.Services.AccountManager.SysManager
{
    public class CommandServices : Basic.BasicServices, ICommandServices
    {
        private IBasicRepository _dal;

        private IUserInfo _userInfo;

        public CommandServices(IBasicRepository dal, IUserInfo userInfo)
        {
            _dal = dal;
            BaseDal = dal;
            _userInfo = userInfo;
        }

        /// <summary>
        /// 分配菜单和按钮
        /// </summary>
        /// <param name="dTreeResults"> </param>
        /// <param name="RoleID"> </param>
        /// <returns> </returns>
        public async Task<bool> AllotFunMenuButton(List<DTreeResult> dTreeResults, long RoleID)
        {
            /*
             * 这一块逻辑是这样的 权限粒度到按钮 那么关系就是 角色 -- 机器 -- 命令
             * 传递过来的参数是 菜单和按钮再一起 那么就需要处理的关系就是 角色菜单表 角色菜单按钮表 这两个表去处理
             * 1.从List集合中分离出菜单和按钮 都对应了角色关系
             * 2.先删除后插入
             * 3.处理缓存
             */
            bool bol = false;

            //进行数据拆分按照最小粒度进行分配
            //获取所有的按钮
            List<string> btns = dTreeResults.Where(it => it.context.StartsWith("Act")).Select(q => q.nodeId).ToList();
            List<string> BtnID = new List<string>();
            if (btns.Count > 0)
            {
                //说明分配按钮了
                btns.ForEach(it =>
                {
                    BtnID.Add(it.Split('-')[1]);
                });
            }
            List<string> MeunID = dTreeResults.Where(it => !it.context.StartsWith("Act")).Select(q => q.nodeId).ToList();

            //先删除再插入
            //开启事务
            try
            {
                _dal.BeginTran();
                await _dal.DelByCond<RoleMac>(x => x.RoleID == RoleID);
                await _dal.DelByCond<RoleMacAct>(x => x.RoleID == RoleID);
                var locations = new List<RoleMacAct>();
                var RoleModule = new List<RoleMac>();

                //删除之后开始重新插入
                //添加角色菜单权限
                if (MeunID != null)
                {
                    for (int i = 0; i < MeunID.Count; i++)
                    {
                        RoleMac ModuleFunButton = new RoleMac
                        {
                            MacID = MeunID[i].ToLong(),
                            RoleID = RoleID
                        };
                        RoleModule.Add(ModuleFunButton);
                    }
                    var Inresult = await _dal.Add(RoleModule);
                    if (Inresult < 0)
                    {
                        throw new Exception("失败！");
                    }
                }

                //添加角色按钮权限
                if (BtnID != null)
                {
                    foreach (var item in dTreeResults)
                    {
                        RoleMacAct model = new RoleMacAct();
                        if (item.context.StartsWith("Act"))
                        {
                            model.ActID = item.nodeId.Split('-')[1].ToLong();
                            model.MacID = item.nodeId.Split('-')[0].ToLong();
                            model.RoleID = RoleID;
                            locations.Add(model);
                        }
                    }
                    var Inresult = await _dal.Add(locations);
                    if (Inresult < 0)
                    {
                        throw new Exception("失败！");
                    }
                }
                _dal.CommitTran();

                bol = true;
            }
            catch (Exception ex)
            {
                _dal.RollbackTran();

                throw new Exception(ex.Message);
            }
            return bol;
        }

        /// <summary>
        /// 获取命令
        /// </summary>
        /// <param name="Page"> </param>
        /// <param name="rows"> </param>
        /// <param name="CountNO"> </param>
        /// <param name="ClientID"> </param>
        /// <returns> </returns>
        /// <exception cref="NotImplementedException"> </exception>
        public async Task<UIDataGrid> GetSeriesData(long MachineID)
        {
            var da = await _dal.QueryMuchPageAsync<Machine, MachineSeries, CommandsModel>(1, 1000000, 0, (mac, comm) => new object[] {
                                JoinType.Inner, mac.ID == comm.MachineID&&comm.State==(int)CommandStateEnum.正常&&comm.MachineID==MachineID,
                                }, (mac, comm) => new CommandsModel()
                                {
                                    SeriesNo = comm.SeriesNo,
                                    ID = comm.ID
                                }, (mac, comm) => comm.State == (int)CommandStateEnum.正常);
            return da;
        }

        /// <summary>
        /// 获取命令
        /// </summary>
        /// <param name="MachineID"> </param>
        /// <param name="SeriesNo"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetCommandData(CommandsSearch commandsSearch)
        {
            var exp = Expressionable.Create<Commands>();
            if (commandsSearch.level == "1")
            {
                exp.AndIF(!string.IsNullOrWhiteSpace(commandsSearch.nodeId), it => it.MachineID == commandsSearch.nodeId.ToLong());
            }
            if (commandsSearch.level == "2")
            {
                exp.AndIF(!string.IsNullOrWhiteSpace(commandsSearch.SeriesNo), it => it.SeriesNo.Equals(commandsSearch.SeriesNo));
            }
            exp.AndIF(!string.IsNullOrWhiteSpace(commandsSearch.ActName), it => it.ActName.Contains(commandsSearch.ActName));
            if (commandsSearch.CommandType != "0")
            {
                exp.AndIF(!string.IsNullOrWhiteSpace(commandsSearch.CommandType), it => it.CommandType == commandsSearch.CommandType.ToInt());
            }

            var Search = exp.ToExpression();

            //调用方法
            return await _dal.QuerySinglePageAsync(commandsSearch.page, commandsSearch.limit, commandsSearch.CountNo, (commands) => new Commands
            {
                ID = commands.ID,
                SeriesNo = commands.SeriesNo,
                Name = commands.Name,
                ActName = commands.ActName,
                CommandType = commands.CommandType,
                CheckValue = commands.CheckValue,
                CheckBit = commands.CheckBit,
                Sort = commands.Sort,
            }, Search, Commands.OrdeName);
        }

        public async Task<UIDataGrid> GetMachineData(MachineSearch machineSearch)
        {
            var exp = Expressionable.Create<Machine>();
            exp.AndIF(!string.IsNullOrWhiteSpace(machineSearch.MachineName), it => it.Name.Contains(machineSearch.MachineName));
            var Search = exp.ToExpression();

            //调用方法
            return await _dal.QuerySinglePageAsync(machineSearch.page, 10000, machineSearch.CountNo, (mach) => new Machine
            {
                ID = mach.ID,
                Name = mach.Name,
                MachinePort = mach.MachinePort,
                State = mach.State
            }, Search, Machine.OrdeName);
        }

        #region 获取命令树

        /// <summary>
        /// </summary>
        /// <returns> </returns>
        public async Task<List<TreeGridModel>> GetCommandsData()
        {
            var Machinelist = await _dal.Query<Machine>();
            var commandslist = await _dal.Query<Commands>();
            var model = GetCommandsDataForEdit(-1, Machinelist, commandslist);
            return model;
        }

        /// <summary>
        /// 角色管理--分配权限获取权限树
        /// </summary>
        /// <param name="pid"> </param>
        /// <param name="lst"> </param>
        /// <param name="buttonlist"> </param>
        /// <returns> </returns>
        public List<TreeGridModel> GetCommandsDataForEdit(long pid, List<Machine> machinelst, List<Commands> commandlst)
        {
            var model = new List<TreeGridModel>();
            if (machinelst.Count > 0)
            {
                foreach (var cmd in machinelst)
                {
                    TreeGridModel treeGridModel = new TreeGridModel();
                    treeGridModel.id = cmd.ID.ToString();
                    treeGridModel.title = cmd.Name;
                    treeGridModel.spread = true;
                    treeGridModel.checkArr = new checkArrInfo() { type = "0", @checked = "0" };

                    var strChildren = GetCommandEdit(cmd.ID, commandlst);
                    if (strChildren.Count > 0)
                    {
                        treeGridModel.children = strChildren;
                    }
                    model.Add(treeGridModel);
                }
            }
            return model;
        }

        /// <summary>
        /// 获取按钮
        /// </summary>
        /// <param name="pid"> </param>
        /// <param name="lst"> </param>
        /// <returns> </returns>
        public List<TreeGridModel> GetCommandEdit(long pid, List<Commands> lst)
        {
            var model = new List<TreeGridModel>();
            StringBuilder bulider = new StringBuilder();
            var drs = lst.Where(it => it.MachineID.ToLong() == pid);
            foreach (var dr in drs)
            {
                TreeGridModel treeGridModel = new TreeGridModel();
                treeGridModel.id = pid.ToString() + "-" + dr.ID.ToString();
                treeGridModel.title = "Act" + dr.Name;
                treeGridModel.spread = true;
                treeGridModel.checkArr = new checkArrInfo() { type = "0", @checked = "0" };
                model.Add(treeGridModel);
            }
            return model;
        }

        #endregion 获取命令树

        public async Task<List<string>> GetRoleModelData(string ID)
        {
            var exp = Expressionable.Create<Machine, RoleMac>();
            exp.And((mac, Rolemac) => Rolemac.RoleID == ID.ToLong());
            var Search = exp.ToExpression();

            var data = await _dal.QueryMuchAsync((mac, Rolemac) => new object[] {
                             JoinType.Inner, mac.ID == Rolemac.MacID&& mac.State >=1
                                }, (mac, Rolemac) => new Machine()
                                {
                                    ID = Rolemac.MacID,
                                }, Search, " Rolemac.MacID ASC");

            var Button = await _dal.Query<RoleMacAct>(x => x.RoleID == ID.ToLong());
            List<string> strings = new List<string>();
            string No = string.Empty;
            foreach (var dr2 in data)
            {
                strings.Add(dr2.ID.ToString());
            }
            foreach (var item in Button)
            {
                strings.Add(item.MacID.ToString() + "-" + item.ActID.ToString());
            }
            return strings;
        }

        public async Task<List<MachineCommandModel>> MachineCommandModels(string Code, long RoleID)
        {
            //            SELECT* FROM  Test_Machine tm
            //LEFT JOIN Sys_RoleMac srm ON tm.ID = srm.MacID
            //LEFT JOIN Sys_RoleMacAct srma ON srma.MacID = tm.ID
            //WHERE tm.MachineCode = '22' AND srm.RoleID = '1'

            var exp = Expressionable.Create<RoleMac, Machine, RoleMacAct, Commands>();
            exp.And((Rolemac, mac, Rolemacact, cmd) => mac.MachineCode == Code && Rolemac.RoleID == RoleID);
            var Search = exp.ToExpression();
            var data = await _dal.QueryMuchAsync((Rolemac, mac, Rolemacact, cmd) => new object[] {
                             JoinType.Left, Rolemac.MacID == mac.ID,
                             JoinType.Left, mac.ID == Rolemacact.MacID,
                             JoinType.Left,cmd.ID==Rolemacact.ActID
                                }, (Rolemac, mac, Rolemacact, cmd) => new MachineCommandModel()
                                {
                                    MacID = Rolemac.MacID,
                                    ActID = Rolemacact.ActID,
                                    MachineName = mac.Name,
                                    MachinePort = mac.MachinePort.ToString(),
                                    MachineCode = mac.MachineCode,
                                    ActName = cmd.ActName,
                                    CommandName = cmd.Name,
                                    Sort = cmd.Sort,
                                    BaseAct = mac.BaseAct,
                                    CheckBit = cmd.CheckBit,
                                    CheckValue = cmd.CheckValue,
                                }, Search, " Rolemac.MacID ASC");
            return data;
        }

        #region 新版命令

        public async Task<List<TreeGridModel>> GetSeries(long machineid)
        {
            List<TreeGridModel> rootNode = new List<TreeGridModel>();
            var machinesSeries = await _dal.Query<MachineSeries>(x => x.State == (int)CommandStateEnum.正常);
            var data = machinesSeries.Where(x => x.MachineID == machineid);
            foreach (var item in data)
            {
                TreeGridModel treeGridModel = new TreeGridModel();
                treeGridModel.id = item.ID.ToString();
                treeGridModel.title = item.SeriesNo;
                treeGridModel.parentId = machineid.ToString();
                treeGridModel.spread = true;
                treeGridModel.checkArr = new checkArrInfo() { type = "0", @checked = "0" };
                rootNode.Add(treeGridModel);
            }
            return rootNode;
        }

        public async Task<List<TreeGridModel>> GetTreeData()
        {
            var model = new List<TreeGridModel>();
            var machines = await _dal.Query<Machine>(x => x.State == (int)CommandStateEnum.正常);

            List<TreeGridModel> rootNode = new List<TreeGridModel>();

            //开始循环
            foreach (Machine machine in machines)
            {
                TreeGridModel treeGridModel = new TreeGridModel();
                treeGridModel.id = machine.ID.ToString();
                treeGridModel.title = machine.Name;
                treeGridModel.spread = true;
                treeGridModel.parentId = "-1";
                treeGridModel.checkArr = new checkArrInfo() { type = "0", @checked = "0" };

                var strChildren = await GetSeries(machine.ID);
                if (strChildren.Count > 0)
                {
                    treeGridModel.children = strChildren;
                }
                model.Add(treeGridModel);
            }

            return model;
        }

        #endregion 新版命令

        public async Task<List<SelectViewData>> GetCopyData()
        {
            List<SelectViewData> rootNode = new List<SelectViewData>();
            var machines = await _dal.Query<Machine>(x => x.State == (int)CommandStateEnum.正常);
            foreach (Machine machine in machines)
            {
                SelectViewData jt = new SelectViewData
                {
                    value = machine.ID.ToString(),
                    name = machine.Name,
                    selected = false,
                    disabled = true
                }
            ;
                var strChildren = await GetCopyDataChild(machine.ID);
                if (strChildren.Count > 0)
                {
                    jt.children = strChildren;
                }
                rootNode.Add(jt);
            }

            return rootNode;
        }

        public async Task<List<SelectViewData>> GetCopyDataChild(long machineid)
        {
            List<SelectViewData> rootNode = new List<SelectViewData>();
            var machinesSeries = await _dal.Query<MachineSeries>(x => x.State == (int)CommandStateEnum.正常);
            var data = machinesSeries.Where(x => x.MachineID == machineid);
            foreach (var item in data)
            {
                SelectViewData treeGridModel = new SelectViewData();
                treeGridModel.value = item.ID.ToString();
                treeGridModel.name = item.SeriesNo;
                rootNode.Add(treeGridModel);
            }
            return rootNode;
        }

        public async Task<List<SysConfig>> GetSysConfigs()
        {
            var data = await _dal.Query<SysConfig>();
            return data;
        }

        /// <summary>
        /// 复制
        /// </summary>
        /// <param name="copyItem"> </param>
        /// <returns> </returns>
        public async Task<bool> CopyCommand(CopyItem copyItem)
        {
            bool bol = false;

            //获取From命令列表
            var FromCmd = await _dal.Query<Commands>(x => x.SeriesNo == copyItem.CopyFrom);

            var FromTo = await _dal.Query<Commands>(x => x.SeriesNo == copyItem.CopyTo);

            //开始合并
            FromCmd.ForEach((x) =>
            {
                x.ID = YitIdHelper.NextId();
                x.SeriesNo = copyItem.CopyTo;
            });

            //开始合并
            FromTo.AddRange(FromCmd);

            //开始插入
            try
            {
                _dal.BeginTran();
                await _dal.Add(FromTo);
                _dal.CommitTran();
                bol = true;
            }
            catch (Exception ex)
            {
                _dal.RollbackTran();
            }
            return bol;
        }
    }
}