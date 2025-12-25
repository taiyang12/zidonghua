using JC.Manager.Model.SysModels;
using SqlSugar;
using System.Globalization;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.SysModels.Main;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Services.Basic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Test.Retirement.Services.AccountManager.SysManager
{
    public class TestPlanServices : BasicServices, ITestPlanServices
    {
        #region 注入

        private IBasicRepository _dal;

        private IUserInfo _userInfo;

        public TestPlanServices(IBasicRepository dal, IUserInfo userInfo)
        {
            _dal = dal;
            BaseDal = dal;
            _userInfo = userInfo;
        }

        #endregion 注入

        public async Task<UIDataGrid> GetPlanData(TestPlanSearch testPlanSearch)
        {
            var exp = Expressionable.Create<RulePlan>();
            exp.AndIF(!string.IsNullOrWhiteSpace(testPlanSearch.Name), it => it.Name.Contains(testPlanSearch.Name));
            var Search = exp.ToExpression();

            return await _dal.QuerySinglePageAsync(testPlanSearch.page, testPlanSearch.limit, testPlanSearch.CountNo,

                (testPlan) => new RulePlan()
                {
                    ID = testPlan.ID.SelectAll(),
                }, Search, RulePlan.OrdeName);
        }

        public async Task<UIDataGrid> GetCommaData(TestPlanSearch testPlanSearch)
        {
            var exp = Expressionable.Create<Commands>();
            exp.AndIF(!string.IsNullOrWhiteSpace(testPlanSearch.MachineID), it => it.MachineID == testPlanSearch.MachineID.ToLong());
            exp.AndIF(!string.IsNullOrWhiteSpace(testPlanSearch.SeriesNo), it => it.SeriesNo == testPlanSearch.SeriesNo);
            var Search = exp.ToExpression();

            return await _dal.QuerySinglePageAsync(1, 100000, 0,
                (commands) => new Commands
                {
                    ID = commands.ID,
                    SeriesNo = commands.SeriesNo,
                    ActName = commands.ActName,
                    CommandType = commands.CommandType,
                    CheckValue = commands.CheckValue,
                    CheckBit = commands.CheckBit,
                    Sort = commands.Sort,
                }, Search, Commands.OrdeName);
        }

        public async Task<MessageResult> SavePlan(ActivePlan activePlan)
        {
            MessageResult messageResult = new MessageResult();
            var id = YitIdHelper.NextId();
            RulePlan rulePlan = new RulePlan();
            rulePlan.Name = activePlan.Name;
            rulePlan.Code = activePlan.Code;
            rulePlan.SeriesNo = activePlan.SeriesNo;
            rulePlan.MachineID = activePlan.MachineID.ToLong();
            rulePlan.ID = id;
            List<Rule> rules = new List<Rule>();
            foreach (var item in activePlan.commands)
            {
                Rule rule = new Rule();
                rule.Commands = item.ID;
                rule.TestPlanID = id;
                rule.ID = YitIdHelper.NextId();
                rule.RuleState = (int)CommandStateEnum.正常;
                rules.Add(rule);
            }
            try
            {
                _dal.BeginTran();
                await _dal.Add(rulePlan);
                await _dal.Add(rules);
                _dal.CommitTran();
                messageResult.Succeed = true;
            }
            catch (Exception exz)
            {
                _dal.RollbackTran();
                messageResult.Succeed = false;
            }

            return messageResult;
        }

        public async Task<MessageResult> EditPlan(ActivePlan activePlan)
        {
            MessageResult messageResult = new MessageResult();
            RulePlan rulePlan = new RulePlan();
            rulePlan.Name = activePlan.Name;
            rulePlan.Code = activePlan.Code;
            rulePlan.SeriesNo = activePlan.SeriesNo;
            rulePlan.MachineID = activePlan.MachineID.ToLong();
            rulePlan.ID = activePlan.Plan.ToLong();
            List<Rule> rules = new List<Rule>();
            foreach (var item in activePlan.commands)
            {
                Rule rule = new Rule();
                rule.Commands = item.ID;
                rule.TestPlanID = activePlan.Plan.ToLong();
                rule.ID = YitIdHelper.NextId();
                rule.RuleState = item.CommandState;
                rules.Add(rule);
            }
            try
            {
                _dal.BeginTran();
                await _dal.Update(rulePlan);

                //根据计划ID删除 在插入
                await _dal.DelByCond<Rule>(x => x.TestPlanID == activePlan.Plan.ToLong());
                await _dal.Add(rules);
                _dal.CommitTran();
                messageResult.Succeed = true;
            }
            catch (Exception exz)
            {
                _dal.RollbackTran();
                messageResult.Succeed = false;
            }
            return messageResult;
        }

        public async Task<MessageResult> AllotPlanUser(long Plan, long[] UserID)
        {
            MessageResult messageResult = new MessageResult();
            try
            {
                List<UserPlan> userRoles = new List<UserPlan>();
                foreach (var item in UserID)
                {
                    UserPlan userPlan = new UserPlan();
                    userPlan.UserID = item.ToLong();
                    userPlan.PlanID = Plan;
                    userRoles.Add(userPlan);
                }

                //开始开启事务
                _dal.BeginTran();

                //避免重复分配,如果存在就删掉 一条计划修改之后 只保留当前选择的用户
                await _dal.DelByCond<UserPlan>(x => x.PlanID == Plan&& UserID.Contains(x.UserID));

                //开始批量插入
                var bol = await _dal.Add(userRoles);

                //提交事务
                _dal.CommitTran();
                messageResult.Succeed = true;
            }
            catch (Exception ex)
            {
                _dal.RollbackTran();
                messageResult.Succeed = false;
                messageResult.msg = ex.Message;
            }
            return messageResult;
        }

        public async Task<RulePlanModel> GetPlan(long PlanID)
        {
            RulePlanModel rulePlanModel = new RulePlanModel();
            var da = await _dal.QuerySingle<RulePlan>(x => x.ID == PlanID);
            if (da.IsNotNull())
            {
                //在查询机器
                var mac = await _dal.QuerySingle<Machine>(x => x.ID == da.MachineID);
                if (mac.IsNotNull())
                {
                    rulePlanModel.Code = da.Code;
                    rulePlanModel.Name = da.Name;
                    rulePlanModel.SeriesNo = da.SeriesNo;
                    rulePlanModel.MachineName = mac.Name;
                    rulePlanModel.MachineID = mac.ID.ToString();
                    rulePlanModel.MachineVersion = mac.MachineBatch;
                }
            }

            var lst = await _dal.QueryMuchAsync<Rule, Commands, CommandsModel>((ru, cmd) => new object[] {
                                JoinType.Inner, ru.Commands == cmd.ID
                                }, (ru, cmd) => new CommandsModel()
                                {
                                    SeriesNo = cmd.SeriesNo,
                                    ActName = cmd.ActName,
                                    Name = cmd.Name,
                                    CommandType = cmd.CommandType,
                                    CheckValue = cmd.CheckValue,
                                    CheckBit = cmd.CheckBit,
                                    Sort = cmd.Sort,
                                    ImgUrl = cmd.ImgUrl,
                                    ID = cmd.ID,
                                    State = ru.RuleState,
                                    CommandTime = cmd.PromptMsg,
                                    CommandText = cmd.CommandText
                                }, (ru, cmd) => ru.TestPlanID == PlanID);
            rulePlanModel.commandsModels = lst;

            var LstUsers = await _dal.QueryMuchAsync<UserPlan, User, MainUserModel>((ru, us) => new object[] {
                                JoinType.Inner, ru.UserID == us.UserID
                                }, (ru, us) => new MainUserModel()
                                {
                                    UserID = us.UserID,
                                    UserCode = us.UserCode,
                                    UserMobile = us.UserMobile,
                                    UserName = us.UserName,
                                    UserGender = us.UserGender.ToString(),
                                    UserIDCard = us.UserIDCard,
                                    UserState = us.UserState,
                                    UserAddress = us.UserAddress,
                                    UserMail = us.UserMail,
                                }, (ru, us) => ru.PlanID == PlanID);
            rulePlanModel.mainUserModels = LstUsers;
            return rulePlanModel;
        }

        public async Task<List<RulePlanModel>> GetPlanList(long UserID)
        {
            List<RulePlanModel> rulePlanModels = new List<RulePlanModel>();
            try
            {
                var da = await _dal.Query<UserPlan>(x => x.UserID == UserID);

                //已经获取分配的计划 开始查询
                var ids = da.Select(x => x.PlanID).ToArray();

                var lst = await _dal.Query<RulePlan>(x => ids.Contains(x.ID));
                foreach (var item in lst)
                {
                    RulePlanModel rulePlanModel = new RulePlanModel();
                    rulePlanModel.ID = item.ID.ToString();
                    rulePlanModel.Code = item.Code;
                    rulePlanModel.Name = item.Name;
                    rulePlanModels.Add(rulePlanModel);
                }
            }
            catch (Exception ex)
            {
                throw;
            }

            return rulePlanModels;
        }

        #region 2025改版获取命令

        public async Task<MachineCommandModel> GetMachineVersion(long MacID)
        {
            var da = await _dal.QuerySingle<Machine>(x => x.ID == MacID);
            MachineCommandModel machineCommandModel = new MachineCommandModel();
            if (da.IsNotNull())
            {
                machineCommandModel.MacID = da.ID;
                machineCommandModel.BaseAct = da.BaseAct;
                machineCommandModel.MachineVersion = da.MachineBatch;
                machineCommandModel.MachinePort = da.MachinePort.ToString();
            }
            return machineCommandModel;
        }

        #endregion 2025改版获取命令

        #region 获取测试报告

        public async Task<PlanWord> GetPlanWord(string WorkNo, string SNCode)
        {
            PlanWord planWord = new PlanWord();
            var planloginfo = await _dal.Query<PlanLog>(x => x.WorkNo == WorkNo && x.PlanSNCode == SNCode);
            var lstime = planloginfo.Where(x => !string.IsNullOrWhiteSpace(x.SendTime)).ToList();
            var lstplanloginfo = GetLatestUniqueRecords(planloginfo);
            if (planloginfo.Count > 0)
            {
                long Plan = planloginfo.FirstOrDefault().Plan.Value;
                var Planinfo = await _dal.QuerySingle<RulePlan>(x => x.ID == Plan);
                var macinfo = await _dal.QuerySingle<Machine>(x => x.ID == Planinfo.MachineID);

                planWord.NowTime = lstime.FirstOrDefault()?.SendTime ?? "";
                planWord.ComStr = planloginfo.FirstOrDefault()?.Comstr ?? "";
                planWord.Bote = planloginfo.FirstOrDefault()?.Botestr ?? "";
                planWord.Version = planloginfo.FirstOrDefault()?.MacVersion ?? "";
                planWord.PlanName = planloginfo.FirstOrDefault()?.PlanName ?? "";

                planWord.WorkNo = planloginfo.FirstOrDefault()?.WorkNo ?? "";
                planWord.UserCode = planloginfo.FirstOrDefault()?.UserCode ?? "";
                planWord.UserName = planloginfo.FirstOrDefault()?.UserName ?? "";
                planWord.PlanSNCode = planloginfo.FirstOrDefault()?.PlanSNCode ?? "";

                //planWord.NowTime = DateTime.Now.ToString("yyyy/M/d ddd", CultureInfo.GetCultureInfo("zh-CN"));
                //planWord.NowTime = planloginfo.Where(x => x.)

                List<Lstcmd> cmds = new List<Lstcmd>();

                foreach (var item in planloginfo)
                {
                    Lstcmd lstcmd = new Lstcmd();
                    lstcmd.Times = item.Time.Value.ToString("yyyy-MM-dd HH:mm:ss");
                    lstcmd.Cmd = item.Command;
                    lstcmd.Content = item.BackResult;
                    lstcmd.CKValue = item.CheckValue;
                    lstcmd.CKBit = item.CheckBit;
                    lstcmd.BackValue = item.BackValue;
                    lstcmd.Res = item.IsOk == 1 ? "成功" : "失败";
                    cmds.Add(lstcmd);
                }
                planWord.lstcmds = cmds;

                var bol = planloginfo.Where(x => x.IsOk == 0).Any();
                planWord.Result = bol ? "产品测试失败" : "产品测试成功";
                return planWord;
            }
            return null;
        }

        public List<PlanLog> GetLatestUniqueRecords(List<PlanLog> records)
        {
            // 检查输入是否有效
            if (records == null || !records.Any())
                return new List<PlanLog>();

            // 按判断重复的键字段分组，然后在每个组中取时间最新的记录
            var uniqueRecords = records
                .GroupBy(r => new
                {
                    // 这里定义判断重复的键字段，根据实际情况修改
                    r.Command,
                    r.CommandName,
                    r.MachineID,
                    r.SeriesNo,
                    r.WorkNo,
                    r.PlanSNCode,
                })
                .Select(g => g.OrderByDescending(r => r.Time).First())
                .ToList();

            return uniqueRecords;
        }

        #endregion 获取测试报告

        #region 根据SNCODE或者MOCODE获取记录

        public async Task<PlanWord> GetPrintInfo(string WorkNo)
        {
            PlanWord planWord = new PlanWord();
            var planloginfo = await _dal.Query<PlanLog>(x => x.WorkNo == WorkNo);
            var lstime = planloginfo.Where(x => !string.IsNullOrWhiteSpace(x.SendTime)).ToList();
            var lstplanloginfo = GetLatestUniqueRecords(planloginfo);
            if (planloginfo.Count > 0)
            {
                long Plan = planloginfo.FirstOrDefault().Plan.Value;
                var Planinfo = await _dal.QuerySingle<RulePlan>(x => x.ID == Plan);
                var macinfo = await _dal.QuerySingle<Machine>(x => x.ID == Planinfo.MachineID);

                planWord.NowTime = lstime.FirstOrDefault()?.SendTime ?? "";
                planWord.ComStr = planloginfo.FirstOrDefault()?.Comstr ?? "";
                planWord.Bote = planloginfo.FirstOrDefault()?.Botestr ?? "";
                planWord.Version = planloginfo.FirstOrDefault()?.MacVersion ?? "";
                planWord.PlanName = planloginfo.FirstOrDefault()?.PlanName ?? "";

                planWord.WorkNo = planloginfo.FirstOrDefault()?.WorkNo ?? "";
                planWord.UserCode = planloginfo.FirstOrDefault()?.UserCode ?? "";
                planWord.UserName = planloginfo.FirstOrDefault()?.UserName ?? "";
                planWord.PlanSNCode = planloginfo.FirstOrDefault()?.PlanSNCode ?? "";

                var bol = planloginfo.Where(x => x.IsOk == 0).Any();
                planWord.Result = bol ? "产品测试失败" : "产品测试成功";
                planWord.IsSuccess = bol;
                return planWord;
            }
            return null;
        }

        #endregion 根据SNCODE或者MOCODE获取记录
    }
}