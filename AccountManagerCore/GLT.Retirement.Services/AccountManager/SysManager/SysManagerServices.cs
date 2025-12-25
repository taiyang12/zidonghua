using Newtonsoft.Json.Linq;
using SqlSugar;
using System.Data;
using System.Text;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.Extensions.Cache;
using Test.Retirement.IRepository.AccountManager.SysManger;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Services.Basic;

namespace Test.Retirement.Services.AccountManager.SysManager
{
    public class SysManagerServices : BasicServices, ISysManagerServices
    {
        #region 注入

        /// <summary>
        /// 仓储基类
        /// </summary>
        private IBasicRepository _dal;

        private ISysManagerRepository _sysManagerRepository;

        private ICache _cache;

        private IUserInfo _userInfo;

        /// <summary>
        /// 构造函数(使用构造函数注入方式)
        /// </summary>
        /// <param name="dal"> </param>
        public SysManagerServices(IBasicRepository dal, ISysManagerRepository sysManagerRepository, IUserInfo userInfo, ICache cache)
        {
            _dal = dal;
            BaseDal = dal;
            _sysManagerRepository = sysManagerRepository;
            _userInfo = userInfo;
            _cache = cache;
        }

        #endregion 注入

        #region 获取数据

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="Page"> </param>
        /// <param name="rows"> </param>
        /// <param name="CountNO"> </param>
        /// <param name="UserName"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetUser(int Page, int rows, int CountNO, string UserCode, string UserMobile, string UserName, int? UserState)
        {
            //这里进行业务处理 比如数据验证和数据组合,拆分,组织返回参数等
            return await _sysManagerRepository.GetUser(Page, rows, CountNO, UserCode, UserMobile, UserName, UserState);
        }

        /// <summary>
        /// 获取按钮
        /// </summary>
        /// <param name="Page"> </param>
        /// <param name="rows"> </param>
        /// <param name="CountNO"> </param>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetButton(int Page, int rows, int CountNO, string ButtonName, string ButtonState)
        {
            //这里进行业务处理 比如数据验证和数据组合,拆分,组织返回参数等
            return await _sysManagerRepository.GetButton(Page, rows, CountNO, ButtonName, ButtonState);
        }

        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <param name="RoleID"> </param>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetMenu(long[] RoleID, long ID)
        {
            //是否又缓存操作
            List<Menu> MenuList = new List<Menu>();
            MenuList = await _dal.Query<Menu>();
            UIDataGrid uIDataGrid = new UIDataGrid();
            JObject jObject1 = new JObject();

            JArray jArray = new JArray();
            if (MenuList.Count > 0)
            {
                jArray.Add(jObject1);
                foreach (var dr in MenuList)
                {
                    JObject jObject = new JObject();
                    jObject["authorityId"] = dr.MenuID;//
                    jObject["authorityName"] = dr.MenuName.ToString();//
                    jObject["menuTitle"] = dr.MenuTitle?.ToString() == null ? "" : dr.MenuTitle?.ToString();//
                    jObject["menuIcon"] = dr.MenuIcon?.ToString();//
                    jObject["menuUrl"] = dr.MenuLink?.ToString();//
                    jObject["MenuState"] = dr.MenuState;//
                    jObject["orderNumber"] = dr.MenuSort.ToString();//
                    jObject["parentId"] = dr.MenuParentID.ToLong() == 0 ? 0 : dr.MenuParentID.ToLong();//
                    jArray.Add(jObject);
                }
            }
            uIDataGrid.code = "0";
            uIDataGrid.count = MenuList.Count.ToString();
            uIDataGrid.data = jArray;
            return uIDataGrid;
        }

        public async Task<UIDataGrid> GetDept()
        {
            List<Dept> DeptList = new List<Dept>();
            DeptList = await _sysManagerRepository.GetDept();

            //这里进行业务处理 比如数据验证和数据组合,拆分,组织返回参数等
            UIDataGrid uIDataGrid = new UIDataGrid();
            JObject jObject1 = new JObject();

            JArray jArray = new JArray();
            if (DeptList.Count > 0)
            {
                //jObject1["DeptID"] = 0;
                //jObject1["DeptName"] = "GLTKJ";//
                //jObject1["DeptParentID"] = -1;//
                //jArray.Add(jObject1);
                foreach (var dr in DeptList)
                {
                    JObject jObject = new JObject();
                    jObject["DeptID"] = dr.DeptID;//
                    jObject["DeptName"] = dr.DeptName.ToString();//
                    jObject["DeptCode"] = dr.DeptCode?.ToString();//
                    jObject["DeptRemark"] = dr.DeptRemark?.ToString();//
                    jObject["DeptHost"] = dr.DeptHost?.ToString();//
                    jObject["DeptTitle"] = dr.DeptTitle?.ToString();//
                    jObject["DeptParentID"] = dr.DeptParentID.ToLong() == 0 ? 0 : dr.DeptParentID.ToLong();//
                    jArray.Add(jObject);
                }
            }
            uIDataGrid.code = "0";
            uIDataGrid.count = DeptList.Count.ToString();
            uIDataGrid.data = jArray;
            return uIDataGrid;
        }

        /// <summary>
        /// 获取树形下拉框菜单
        /// </summary>
        /// <param name="menus"> </param>
        /// <returns> </returns>
        /// <exception cref="NotImplementedException"> </exception>
        public async Task<List<SelectViewData>> GetTreeMenuList(List<Menu> menus)
        {
            List<SelectViewData> rootNode = new List<SelectViewData>();

            //不一定开不开线程
            await Task.Run(() =>
            {
                var data = menus.FindAll(r => r.MenuParentID == -1);
                foreach (var item in data)
                {
                    SelectViewData jt = new SelectViewData
                    {
                        value = item.MenuID.ToString(),
                        name = item.MenuName,
                        selected = false
                    };
                    jt.children = CreateChildSelectTree(menus, jt);
                    rootNode.Add(jt);
                }
            });

            return rootNode;
        }

        public async Task<List<SelectViewData>> GetTreeDeptList(List<Dept> Depts)
        {
            List<SelectViewData> rootNode = new List<SelectViewData>();

            //不一定开不开线程
            await Task.Run(() =>
            {
                var data = Depts.FindAll(r => r.DeptParentID == -1);
                foreach (var item in data)
                {
                    SelectViewData jt = new SelectViewData
                    {
                        value = item.DeptID.ToString(),
                        name = item.DeptName,
                        selected = false
                    };
                    jt.children = CreateChildSelectTreeDept(Depts, jt);
                    rootNode.Add(jt);
                }
            });
            return rootNode;
        }

        public async Task<List<SelectViewData>> GetTreeDeptList2(List<Dept> Depts)
        {
            List<SelectViewData> rootNode = new List<SelectViewData>();

            //不一定开不开线程
            await Task.Run(() =>
            {
                foreach (var item in Depts)
                {
                    SelectViewData jt = new SelectViewData
                    {
                        value = item.DeptID.ToString(),
                        name = item.DeptName,
                        selected = false
                    };

                    //jt.children = CreateChildSelectTreeDept(Depts, jt);
                    rootNode.Add(jt);
                }
            });

            return rootNode;
        }

        public async Task<List<Menu>> GetMenuList(long[] RoleID, long UserID)
        {
            return await _sysManagerRepository.GetMenu(RoleID, UserID);
        }

        /// <summary>
        /// 获取角色列表数据
        /// </summary>
        /// <param name="Page"> </param>
        /// <param name="rows"> </param>
        /// <param name="CountNO"> </param>
        /// <param name="RoleName"> </param>
        /// <param name="RoleState"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetRoleDataGrid(int Page, int rows, int CountNO, string RoleName, string RoleState)
        {
            //这里进行业务处理 比如数据验证和数据组合,拆分,组织返回参数等
            return await _sysManagerRepository.GetRoleDataGrid(Page, rows, CountNO, RoleName, RoleState);
        }

        public async Task<List<Dept>> GetDeptList()
        {
            return await _sysManagerRepository.GetDept();
        }

        public async Task<List<Dept>> GetDeptList2()
        {
            return await _sysManagerRepository.GetDept();
        }

        /// <summary>
        /// 判断button按钮是否被分配过
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        public async Task<bool> ButtonIsUsing(long ID)
        {
            var bol = false;

            //判断按钮是否被分配 需要查询一下 菜单和按钮关联表
            var data = await _sysManagerRepository.Query<MenuButton>(it => it.ButtonID == ID);
            if (data.Count > 0)
            {
                bol = true;
            }
            return bol;
        }

        /// <summary>
        /// 获取已分配角色的用户
        /// </summary>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetRoleUserDataGrid(int Page, int rows, int CountNO, string RoleID)
        {
            return await _sysManagerRepository.GetRoleUserDataGrid(Page, rows, CountNO, RoleID);
        }

        private List<SelectViewData> CreateChildSelectTree(List<Menu> dt, SelectViewData jt)
        {
            string keyid = jt.value.ToString();//根节点ID
            List<SelectViewData> nodeList = new List<SelectViewData>();
            var List = dt.FindAll(q => q.MenuState == 1 && q.MenuParentID == keyid.ToLong());
            foreach (var dr in List)
            {
                SelectViewData node = new SelectViewData
                {
                    value = dr.MenuID.ToString(),
                    name = dr.MenuName,
                    selected = false
                };
                node.children = CreateChildSelectTree(dt, node);
                nodeList.Add(node);
            }
            return nodeList;
        }

        private List<SelectViewData> CreateChildSelectTreeDept(List<Dept> dt, SelectViewData jt)
        {
            string keyid = jt.value.ToString();//根节点ID
            List<SelectViewData> nodeList = new List<SelectViewData>();
            var List = dt.FindAll(q => q.DeptParentID == keyid.ToLong());
            foreach (var dr in List)
            {
                SelectViewData node = new SelectViewData
                {
                    value = dr.DeptID.ToString(),
                    name = dr.DeptName,
                    selected = false
                };
                node.children = CreateChildSelectTreeDept(dt, node);
                nodeList.Add(node);
            }
            return nodeList;
        }

        #endregion 获取数据

        #region 菜单配分按钮

        /// <summary>
        /// 菜单分配按钮批量
        /// </summary>
        /// <param name="keyValuePairs"> </param>
        /// <returns> </returns>
        public async Task<string> AllotMenuBtn(long MenuID, long[] BtnID)
        {
            try
            {
                List<MenuButton> menuButtons = new List<MenuButton>();

                //首先获取一下按钮的状态 如果出现状态不是正常的按钮要给出提示
                var Btnbol = await _sysManagerRepository.ButtonIsNormal(BtnID);
                if (!Btnbol)
                {
                    return "有被禁用的按钮,请重新选择分配";
                }

                //开始开启事务
                _dal.BeginTran();

                //先判断是否存在该菜单和按钮,避免重复分配,如果存在就删掉
                await _sysManagerRepository.ExistMenuBtn(MenuID);

                //开始批量插入
                foreach (var item in BtnID)
                {
                    MenuButton menuButton = new MenuButton();
                    menuButton.ButtonID = item.ToLong();
                    menuButton.MenuID = MenuID;
                    menuButtons.Add(menuButton);
                }
                var bol = await _dal.Add(menuButtons);

                //提交事务
                _dal.CommitTran();

                return "";
            }
            catch (Exception ex)
            {
                _dal.RollbackTran();
                return ex.Message;
            }
        }

        /// <summary>
        /// 根据菜单返回按钮
        /// </summary>
        /// <param name="MenuID"> </param>
        /// <returns> </returns>
        public async Task<long[]> GetMenuBtn(long MenuID)
        {
            var btninfo = await _dal.Query<MenuButton>(it => it.MenuID == MenuID);
            var arr = (from item in btninfo
                       select item.ButtonID).ToArray();
            return arr;
        }

        /// <summary>
        /// 判断菜单是否被分配
        /// </summary>
        /// <param name="MenuID"> </param>
        /// <returns> </returns>
        public async Task<bool> IsAllotMenu(long MenuID)
        {
            var IsAllot = await _sysManagerRepository.Query<RoleMenu>(it => it.MenuID == MenuID);
            if (IsAllot.Count > 0)
            {
                return true;
            }
            return false;
        }

        #endregion 菜单配分按钮

        #region 分配按钮

        #region 分配权限按钮

        /// <summary>
        /// 获取所有的菜单列表
        /// </summary>
        /// <returns> </returns>
        public async Task<List<TreeGridModel>> GetMenuTreeData()
        {
            var menulist = await _sysManagerRepository.GetMenu();
            var buttonlist = await _sysManagerRepository.GetButtonList();
            var model = GetTreeMenuJsonForEdit(-1, menulist, buttonlist);
            return model;
        }

        /// <summary>
        /// 角色管理--分配权限获取权限树
        /// </summary>
        /// <param name="pid"> </param>
        /// <param name="lst"> </param>
        /// <param name="buttonlist"> </param>
        /// <returns> </returns>
        public List<TreeGridModel> GetTreeMenuJsonForEdit(long pid, List<Menu> lst, List<Button> buttonlist)
        {
            var model = new List<TreeGridModel>();
            StringBuilder bulider = new StringBuilder();
            var drs = lst.Where(it => it.MenuParentID == pid);
            if (drs.Count() != 0)
            {
                foreach (var dr in drs)
                {
                    TreeGridModel treeGridModel = new TreeGridModel();
                    treeGridModel.id = dr.MenuID.ToString();
                    treeGridModel.title = dr.MenuName;
                    treeGridModel.parentId = dr.MenuParentID.ToString();
                    treeGridModel.spread = true;
                    treeGridModel.checkArr = new checkArrInfo() { type = "0", @checked = "0" };

                    //加载tree
                    var strChildren = GetTreeMenuJsonForEdit(dr.MenuID.ToLong(), lst, buttonlist);
                    if (strChildren.Count > 0)
                    {
                        treeGridModel.children = strChildren;
                    }
                    else
                    {
                        //说明下面没有菜单了 开始循环按钮\
                        var strbtnChildren = GetTreeButtonJsonForEdit(dr.MenuID.ToLong(), buttonlist);
                        if (strbtnChildren.Count > 0)
                        {
                            treeGridModel.children = strbtnChildren;
                        }
                    }
                    model.Add(treeGridModel);
                }
                return model;
            }
            else
            {
                return new List<TreeGridModel>();
            }
        }

        /// <summary>
        /// 获取按钮
        /// </summary>
        /// <param name="pid"> </param>
        /// <param name="lst"> </param>
        /// <returns> </returns>
        public List<TreeGridModel> GetTreeButtonJsonForEdit(long pid, List<Button> lst)
        {
            var model = new List<TreeGridModel>();
            StringBuilder bulider = new StringBuilder();
            var drs = lst.Where(it => it.ButtonEvent.ToLong() == pid);
            foreach (var dr in drs)
            {
                TreeGridModel treeGridModel = new TreeGridModel();
                treeGridModel.id = pid.ToString() + "-" + dr.ID.ToString();
                treeGridModel.title = "Btn" + dr.ButtonName;
                treeGridModel.parentId = pid.ToString();
                treeGridModel.spread = true;
                treeGridModel.checkArr = new checkArrInfo() { type = "0", @checked = "0" };
                model.Add(treeGridModel);
            }
            return model;
        }

        #endregion 分配权限按钮

        /// <summary>
        /// 已经存在的权限
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        /// <exception cref="NotImplementedException"> </exception>
        public async Task<List<string>> GetRoleModelData(string ID)
        {
            return await _sysManagerRepository.GetRoleModelData(ID);
        }

        /// <summary>
        /// 分配菜单和按钮
        /// </summary>
        /// <param name="dTreeResults"> </param>
        /// <param name="RoleID"> </param>
        /// <returns> </returns>
        public async Task<bool> AllotMenubutton(List<DTreeResult> dTreeResults, long RoleID)
        {
            /*
             * 这一块逻辑是这样的 权限粒度到按钮 那么关系就是 角色 -- 菜单 -- 按钮
             * 传递过来的参数是 菜单和按钮再一起 那么就需要处理的关系就是 角色菜单表 角色菜单按钮表 这两个表去处理
             * 1.从List集合中分离出菜单和按钮 都对应了角色关系
             * 2.先删除后插入
             * 3.处理缓存
             */
            bool bol = false;

            //进行数据拆分按照最小粒度进行分配
            //获取所有的按钮
            List<string> btns = dTreeResults.Where(it => it.context.StartsWith("Btn")).Select(q => q.nodeId).ToList();
            List<string> BtnID = new List<string>();
            if (btns.Count > 0)
            {
                //说明分配按钮了
                btns.ForEach(it =>
                {
                    BtnID.Add(it.Split('-')[1]);
                });
            }
            List<string> MeunID = dTreeResults.Where(it => !it.context.StartsWith("Btn")).Select(q => q.nodeId).ToList();

            //先删除再插入
            //开启事务
            try
            {
                _dal.BeginTran();
                await _sysManagerRepository.DeleteRoleModButtonByRoleID(RoleID);
                await _sysManagerRepository.DeleteRoleModuleByRoleID(RoleID);
                var locations = new List<RoleMenuBtn>();
                var RoleModule = new List<RoleMenu>();

                //删除之后开始重新插入
                //添加角色菜单权限
                if (MeunID != null)
                {
                    for (int i = 0; i < MeunID.Count; i++)
                    {
                        RoleMenu ModuleButton = new RoleMenu
                        {
                            MenuID = MeunID[i].ToLong(),
                            RoleID = RoleID
                        };
                        RoleModule.Add(ModuleButton);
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
                        RoleMenuBtn model = new RoleMenuBtn();
                        if (item.context.StartsWith("Btn"))
                        {
                            model.BtnID = item.nodeId.Split('-')[1].ToLong();
                            model.MenuID = item.parentId.ToLong();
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

        #endregion 分配按钮

        #region 分配用户

        /// <summary>
        /// 获取已分配的用户
        /// </summary>
        /// <param name="RoleID"> </param>
        /// <returns> </returns>
        /// <exception cref="NotImplementedException"> </exception>
        public async Task<long[]> GetRoleUser(long RoleID)
        {
            var UserInfo = await _dal.Query<UserRole>(it => it.RoleID == RoleID);
            var arr = (from item in UserInfo
                       select item.UserID).ToArray();
            return arr;
        }

        /// <summary>
        /// 分配用户
        /// </summary>
        /// <param name="RoleID"> </param>
        /// <param name="UserID"> </param>
        /// <returns> </returns>
        /// <exception cref="NotImplementedException"> </exception>
        public async Task<string> AllotRoleUser(long RoleID, long[] UserID)
        {
            try
            {
                List<UserRole> userRoles = new List<UserRole>();

                //分配之前判断用户是否是正常
                var userbol = await _sysManagerRepository.UserIsNormal(UserID);
                if (!userbol)
                {
                    return "有被注销的用户,请重新选择分配";
                }

                //开始开启事务
                _dal.BeginTran();

                //先判断是否存在该菜单和按钮,避免重复分配,如果存在就删掉
                await _sysManagerRepository.ExistUserRole(RoleID);

                //开始批量插入
                foreach (var item in UserID)
                {
                    UserRole userRole = new UserRole();
                    userRole.UserID = item.ToLong();
                    userRole.RoleID = RoleID;
                    userRoles.Add(userRole);
                }
                var bol = await _dal.Add(userRoles);

                //提交事务
                _dal.CommitTran();
                return "";
            }
            catch (Exception ex)
            {
                _dal.RollbackTran();
                return ex.Message;
            }
        }

        #endregion 分配用户

        #region 删除用户

        public async Task<string> DelUser(long UserID)
        {
            try
            {
                _dal.BeginTran();

                //查询用户数据
                var user1 = await _dal.QuerySingle<User>(it => it.UserID == UserID.ToLong());

                var userol = await _dal.Query<UserRole>(it => it.UserID == UserID.ToLong());
                if (userol.Count > 0)
                {
                    //不允许删除
                    return "已分配角色,无法删除!";
                }

                //删除可以使用基类里面的 del
                var bol = await _dal.Del<User>(UserID.ToLong());

                //判断返回值 true就返回成功
                //也可以自己写删除 更新接口 然后再DAL中写SQL语句
                await _dal.Add(new LoggerEntity()
                {
                    LogTime = DateTime.Now,
                    LogContent = $"删除用户-{user1?.UserName}",
                    LogMethod = "删除用户",
                    LogURL = "用户管理",
                    LogCreateBy = _userInfo.Id,
                });

                //删除关联表数据
                await _dal.Del<UserRole>(UserID.ToLong());

                //删除关联表数据日志
                await _dal.Add(new LoggerEntity()
                {
                    LogTime = DateTime.Now,
                    LogContent = $"删除用户角色权限关联数据-{user1?.UserName}",
                    LogMethod = "删除用户角色权限关联数据",
                    LogURL = "用户角色关联表",
                    LogCreateBy = _userInfo.Id,
                });
                _dal.CommitTran();
                return "";
            }
            catch (Exception ex)
            {
                _dal.RollbackTran();

                //删除关联表数据日志
                await _dal.Add(new LoggerEntity()
                {
                    LogTime = DateTime.Now,
                    LogContent = $"删除用户出现错误-{ex.Message.ToString()}",
                    LogMethod = "删除用户",
                    LogURL = "删除用户",
                    LogCreateBy = _userInfo.Id,
                });
                return "删除出现错误!";
            }
        }

        #endregion 删除用户

        #region 参数配置

        public async Task<UIDataGrid> GetConfigGridData(int Page, int rows, int CountNO, string jObject)
        {
            //动态解析表达式
            var exp = Expressionable.Create<SysConfig>();
            exp.AndIF(!string.IsNullOrWhiteSpace(jObject), it => it.ConfigName.Contains(jObject));
            var Search = exp.ToExpression();

            //调用方法
            return await _dal.QuerySinglePageAsync(Page, rows, CountNO, (Config) => new SysConfig
            {
                ID = Config.ID.SelectAll()
            }, Search, SysConfig.OrdeName);
        }

        #endregion 参数配置
    }
}