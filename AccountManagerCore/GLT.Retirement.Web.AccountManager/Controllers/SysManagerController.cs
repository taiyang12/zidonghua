using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections;
using Test.Retirement.Common;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.Extensions.Cache;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Web.AccountManager.Filter;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    /// <summary>
    /// 系统管理控制器
    /// </summary>
    public class SysManagerController : BaseController
    {
        private string CaCheName = GlobalContext.SystemConfig.CacheName;

        #region 注入

        /// <summary>
        /// 注入日志组件
        /// </summary>
        private readonly ILogger<SysManagerController> _logger;

        /// <summary>
        /// 注入接口
        /// </summary>
        private readonly ISysManagerServices _sysManagerServices;

        /// <summary>
        /// 获取用户
        /// </summary>
        private readonly IUserInfo _userInfo;

        private readonly ICache _cache;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public SysManagerController(ILogger<SysManagerController> logger, ISysManagerServices sysManagerServices, IUserInfo userInfo, IWebHostEnvironment webHostEnvironment, ICache cache)
        {
            _logger = logger;
            _sysManagerServices = sysManagerServices;
            _userInfo = userInfo;
            _webHostEnvironment = webHostEnvironment;
            _cache = cache;
        }

        #endregion 注入

        #region 视图页面返回

        /// <summary>
        /// 按钮
        /// </summary>
        /// <returns> </returns>
        [AuthCheck(true, "menu", "")]
        public IActionResult Button()
        {
            return View();
        }

        /// <summary>
        /// 用户
        /// </summary>
        /// <returns> </returns>
        [AuthCheck(true, "menu", "")]
        public IActionResult User()
        {
            return View();
        }

        /// <summary>
        /// 菜单
        /// </summary>
        /// <returns> </returns>
        [AuthCheck(true, "menu", "")]
        public IActionResult Menu()
        {
            return View();
        }

        /// <summary>
        /// 部门
        /// </summary>
        /// <returns> </returns>
        [AuthCheck(true, "menu", "")]
        public IActionResult Dept()
        {
            return View();
        }

        [AuthCheck(true, "menu", "")]
        public IActionResult AllotMenuBtn(string menu)
        {
            ViewBag.menu = menu;
            return View();
        }

        [AuthCheck(true, "menu", "")]
        public IActionResult AllotRoleUser(string Role)
        {
            ViewBag.Role = Role;
            return View();
        }

        /// <summary>
        /// 角色
        /// </summary>
        /// <returns> </returns>
        [AuthCheck(true, "menu", "")]
        public IActionResult Role()
        {
            return View();
        }

        /// <summary>
        /// 参数配置
        /// </summary>
        /// <returns> </returns>
        [AuthCheck(true, "menu", "")]
        public IActionResult ConfigManager()
        {
            return View();
        }

        #endregion 视图页面返回

        #region 获取列表数据

        /// <summary>
        /// 获取按钮列表
        /// </summary>
        /// <param name="layuiGridPager"> </param>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetButtonsDataGrid(LayuiGridPager layuiGridPager, string? ButtonName, string? ButtonState)
        {
            return await _sysManagerServices.GetButton(layuiGridPager.page, layuiGridPager.limit, layuiGridPager.CountNo, ButtonName, ButtonState);
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="layuiGridPager"> </param>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetUserDataGrid(LayuiGridPager layuiGridPager, string? UserCode, string? UserMobile, string? UserName, int? UserState)
        {
            return await _sysManagerServices.GetUser(layuiGridPager.page, layuiGridPager.limit, layuiGridPager.CountNo, UserCode, UserMobile, UserName, UserState);
        }

        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <param name="layuiGridPager"> </param>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetTreeMenu()
        {
            return await _sysManagerServices.GetMenu(_userInfo.RoleID, _userInfo.Id);
        }

        /// <summary>
        /// 根据角色ID和用户ID获取下拉菜单
        /// </summary>
        /// <returns> </returns>
        public async Task<IActionResult> GetMenuList()
        {
            List<Menu> menus = new List<Menu>();
            menus = await _sysManagerServices.GetMenuList(_userInfo.RoleID, _userInfo.Id);
            return Success(await _sysManagerServices.GetTreeMenuList(menus));
        }

        #endregion 获取列表数据

        #region 获取部门数据

        /// 获取部门 </summary> <param name="layuiGridPager"></param> <param name="ButtonName"></param> <returns></returns>
        public async Task<UIDataGrid> GetTreeDept()
        {
            return await _sysManagerServices.GetDept();
        }

        /// <summary>
        /// 获取部门下拉菜单
        /// </summary>
        /// <returns> </returns>
        public async Task<IActionResult> GetDeptList()
        {
            List<Dept> Depts = new List<Dept>();
            Depts = await _sysManagerServices.GetDeptList();
            return Success(await _sysManagerServices.GetTreeDeptList(Depts));
        }

        public async Task<IActionResult> GetDeptList2()
        {
            List<Dept> Depts = new List<Dept>();
            Depts = await _sysManagerServices.GetDeptList2();
            return Success(await _sysManagerServices.GetTreeDeptList2(Depts));
        }

        #endregion 获取部门数据

        #region 按钮数据操作

        /// <summary>
        /// 新增按钮
        /// </summary>
        /// <param name="button"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> InsertButton([FromBody] Button button)
        {
            Button buttonInfo;

            if (button.ID != 0)
            {
                //2023-08-16 加入判断 按钮一旦被引用就无法进行修改
                var bol = await _sysManagerServices.ButtonIsUsing(button.ID);
                if (bol)
                {
                    return BadResult("按钮已经被分配,无法进行修改");
                }
                buttonInfo = await _sysManagerServices.QuerySingle<Button>(it => it.ID == button.ID);
            }
            else
            {
                buttonInfo = new Button();
            }

            buttonInfo.ButtonCode = button.ButtonCode;
            buttonInfo.ButtonName = button.ButtonName;
            buttonInfo.ButtonEvent = button.ButtonEvent;
            buttonInfo.ButtonIcon = button.ButtonIcon;
            buttonInfo.ButtonNotes = button.ButtonNotes;
            buttonInfo.ButtonState = button.ButtonState;
            buttonInfo.ButtonType = button.ButtonType;

            if (button.ID != 0)
            {
                var bol = await _sysManagerServices.Update(buttonInfo);
                await _sysManagerServices.Add(new LoggerEntity()
                {
                    LogTime = DateTime.Now,
                    LogContent = $"修改按钮-{buttonInfo.ButtonName}",
                    LogMethod = "修改按钮",
                    LogURL = "按钮管理",
                    LogCreateBy = _userInfo.Id,
                });
                return Result(bol);
            }
            else
            {
                button.ID = YitIdHelper.NextId();
                await _sysManagerServices.Add(buttonInfo);
                await _sysManagerServices.Add(new LoggerEntity()
                {
                    LogTime = DateTime.Now,
                    LogContent = $"新增按钮-{buttonInfo.ButtonName}",
                    LogMethod = "新增按钮",
                    LogURL = "按钮管理",
                    LogCreateBy = _userInfo.Id,
                });
                await _sysManagerServices.Add(new LoggerEntity() { });
                return Success();
            }
        }

        /// <summary>
        /// 删除按钮
        /// </summary>
        /// <param name="id"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> DeleteButton([FromQuery] string id)
        {
            //删除可以使用基类里面的 del
            var bo2l = await _sysManagerServices.Query<MenuButton>(it => it.ButtonID == id.ToLong());
            if (bo2l.Count > 0)
            {
                //分配按钮
                return BadResult("按钮已分配，无法删除");
            }
            var button1 = await _sysManagerServices.QuerySingle<Button>(it => it.ID == id.ToLong());

            //删除可以使用基类里面的 del
            var bol = await _sysManagerServices.Del<Button>(id.ToLong());

            //判断返回值 true就返回成功
            //也可以自己写删除 更新接口 然后再DAL中写SQL语句
            await _sysManagerServices.Add(new LoggerEntity()
            {
                LogTime = DateTime.Now,
                LogContent = $"删除按钮-{button1?.ButtonName}",
                LogMethod = "删除按钮",
                LogURL = "按钮管理",
                LogCreateBy = _userInfo.Id,
            });
            return Success();
        }

        #endregion 按钮数据操作

        #region 部门数据操作

        /// <summary>
        /// 删除按钮
        /// </summary>
        /// <param name="id"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> DeleteDept([FromQuery] string DeptID)
        {
            //删除可以使用基类里面的 del
            var bol2 = await _sysManagerServices.Query<Dept>(it => it.DeptParentID == DeptID.ToLong());
            if (bol2.Count > 0)
            {
                //分配按钮
                return BadResult("存在子级，请先删除下级");
            }

            //删除可以使用基类里面的 del
            var bol3 = await _sysManagerServices.Query<User>(it => it.UserDeptID == DeptID.ToLong());
            if (bol3.Count > 0)
            {
                //分配按钮
                return BadResult("部门存在人员，请先删除人员");
            }

            //删除可以使用基类里面的 del
            var dept1 = await _sysManagerServices.QuerySingle<Dept>(it => it.DeptID == DeptID.ToLong());
            var bol = await _sysManagerServices.Del<Dept>(DeptID.ToLong());

            //判断返回值 true就返回成功
            //也可以自己写删除 更新接口 然后再DAL中写SQL语句
            await _sysManagerServices.Add(new LoggerEntity()
            {
                LogTime = DateTime.Now,
                LogContent = $"删除部门-{dept1?.DeptName}",
                LogMethod = "删除部门",
                LogURL = "部门管理",
                LogCreateBy = _userInfo.Id,
            });
            return Success();
        }

        public async Task<IActionResult> InsertDept([FromBody] Dept dept)
        {
            if (dept.DeptID != 0)
            {
                //特殊情况 因为这个Button有密码等其他敏感信息 如果使用封装的实体类进行更新的话 需要查询一次
                //再赋值的形式去更新 那我们就直接更新我们让修改的部分

                var deptinfo = await _sysManagerServices.QuerySingle<Dept>(it => it.DeptID == dept.DeptID);
                if (deptinfo != null)
                {
                    deptinfo.DeptName = dept.DeptName;
                    deptinfo.DeptCode = dept.DeptCode;
                    deptinfo.DeptParentID = dept.DeptParentID;
                    deptinfo.DeptHost = dept.DeptHost;
                    deptinfo.DeptTitle = dept.DeptTitle;
                    deptinfo.DeptRemark = dept.DeptRemark;
                }
                var bol = await _sysManagerServices.Update(deptinfo);
                await _sysManagerServices.Add(new LoggerEntity()
                {
                    LogTime = DateTime.Now,
                    LogContent = $"修改部门-{deptinfo.DeptName}",
                    LogMethod = "修改部门",
                    LogURL = "部门管理",
                    LogCreateBy = _userInfo.Id,
                });

                //实体参数
                return Result(bol);
            }

            dept.DeptID = YitIdHelper.NextId();
            await _sysManagerServices.Add(dept);
            await _sysManagerServices.Add(new LoggerEntity()
            {
                LogTime = DateTime.Now,
                LogContent = $"新增部门-{dept.DeptID}",
                LogMethod = "新增部门",
                LogURL = "部门管理",
                LogCreateBy = _userInfo.Id,
            });

            //实体参数
            return Success();
        }

        #endregion 部门数据操作

        #region 菜单数据操作

        /// <summary>
        /// 新增菜单
        /// </summary>
        /// <param name="menu"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> InsertMenu([FromBody] Menu menu)
        {
            if (menu.MenuID != 0)
            {
                //判断这个菜单有没有已经分配按钮  能不能修改
                var menus = await _sysManagerServices.Query<MenuButton>(it => it.MenuID == menu.MenuID);
                if (menus.Count > 0)
                {
                    return BadResult("该菜单已分配按钮,不能修改!");
                }

                //特殊情况 因为这个Button有密码等其他敏感信息 如果使用封装的实体类进行更新的话 需要查询一次
                //再赋值的形式去更新 那我们就直接更新我们让修改的部分

                var menuinfo = await _sysManagerServices.QuerySingle<Menu>(it => it.MenuID == menu.MenuID);
                if (menuinfo != null)
                {
                    await _sysManagerServices.Add(new LoggerEntity()
                    {
                        LogTime = DateTime.Now,
                        LogContent = $"修改菜单-{menu.MenuName}",
                        LogMethod = "修改菜单",
                        LogURL = "菜单管理",
                        LogCreateBy = _userInfo.Id,
                    });
                    if (menuinfo.MenuName == menu.MenuName)
                    {
                        menuinfo.MenuName = menu.MenuName;
                        menuinfo.MenuSort = menu.MenuSort;
                        menuinfo.MenuParentID = menu.MenuParentID;
                        menuinfo.MenuLink = menu.MenuLink;
                        menuinfo.MenuRemark = menu.MenuRemark;
                        menuinfo.MenuIcon = menu.MenuIcon;
                        menuinfo.MenuState = menu.MenuState;
                        var bol = await _sysManagerServices.Update(menuinfo);

                        //实体参数
                        return Result(bol);
                    }
                    else
                    {
                        var exMenuName = await _sysManagerServices.ExistBol<Menu>(it => it.MenuName == menu.MenuName);
                        if (exMenuName)
                        {
                            return BadResult($"该菜单-{menu.MenuName}-已经存在");
                        }
                        var bol = await _sysManagerServices.Update(menu);
                        return Result(bol);
                    }
                }
                else
                {
                    return BadResult($"无效请求");
                }
            }

            //增加判断 如果存在就不能新增菜单
            var ex = await _sysManagerServices.ExistBol<Menu>(it => it.MenuName == menu.MenuName);
            if (ex)
            {
                return BadResult($"该菜单-{menu.MenuName}-已经存在");
            }
            menu.MenuID = YitIdHelper.NextId();
            await _sysManagerServices.Add(menu);

            //添加菜单的操作需要记录
            await _sysManagerServices.Add(new LoggerEntity()
            {
                LogTime = DateTime.Now,
                LogContent = $"新增菜单-{menu.MenuName}",
                LogMethod = "新增菜单",
                LogURL = "菜单管理",
                LogCreateBy = _userInfo.Id,
            });
            return Success();
        }

        /// <summary>
        /// 菜单删除
        /// </summary>
        /// <param name="Menu"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> DeleteMenu([FromQuery] string Menu)
        {
            //删除可以使用基类里面的 del
            var menuinfo = await _sysManagerServices.QuerySingle<Menu>(it => it.MenuID == Menu.ToLong());
            if (menuinfo != null)
            {
                //判断一下是否存在
                var IsAllot = await _sysManagerServices.IsAllotMenu(Menu.ToLong());
                if (IsAllot)
                {
                    return BadResult("已经分配了菜单不能删除");
                }
                var bol = await _sysManagerServices.Del<Menu>(Menu.ToLong());

                //删除菜单的操作需要记录
                await _sysManagerServices.Add(new LoggerEntity()
                {
                    LogTime = DateTime.Now,
                    LogContent = $"删除菜单-{menuinfo.MenuName}",
                    LogMethod = "菜单删除",
                    LogURL = "菜单管理",
                    LogCreateBy = _userInfo.Id,
                });
            }
            else
            {
                return BadResult("菜单不存在,请正确先择");
            }
            return Success();
        }

        #endregion 菜单数据操作

        #region 用户数据操作

        public async Task<IActionResult> InsertUser([FromBody] User user)
        {
            if (user.UserID != 0)
            {
                //特殊情况 因为这个User有密码等其他敏感信息 如果使用封装的实体类进行更新的话 需要查询一次
                //再赋值的形式去更新 那我们就直接更新我们让修改的部分
                var userrole = await _sysManagerServices.Query<UserRole>(it => it.UserID == user.UserID);
                if (userrole.Count > 0 && user.UserState == 0)
                {
                    return BadResult("已分配角色无法修改状态!");
                }
                var userInfo = await _sysManagerServices.QuerySingle<User>(it => it.UserID == user.UserID);
                if (userInfo != null)
                {
                    userInfo.UserCode = user.UserCode;

                    //md5加密
                    //userInfo.UserPwd = MD5Encrypt.MD5Hash(user.UserPwd);
                    //userInfo.UserPwd = user.UserPwd;
                    userInfo.UserName = user.UserName;
                    userInfo.UserGender = user.UserGender;
                    userInfo.UserMobile = user.UserMobile;
                    userInfo.UserIDCard = user.UserIDCard;
                    userInfo.UserAddress = user.UserAddress;
                    userInfo.UserCreateDate = user.UserCreateDate;
                    userInfo.UserMail = user.UserMail;
                    userInfo.UserDeptID = user.UserDeptID;
                    userInfo.UserSheng = user.UserSheng;
                    userInfo.UserShi = user.UserShi;
                    userInfo.UserQu = user.UserQu;
                    userInfo.UserState = user.UserState;
                }
                var bol1 = await _sysManagerServices.Update(userInfo);
                await _sysManagerServices.Add(new LoggerEntity()
                {
                    LogTime = DateTime.Now,
                    LogContent = $"修改用户-{userInfo.UserName}",
                    LogMethod = "修改用户",
                    LogURL = "用户管理",
                    LogCreateBy = _userInfo.Id,
                });

                //实体参数
                return Result(bol1);
            }

            if (string.IsNullOrWhiteSpace(user.UserPwd))
            {
                return BadResult("密码不能为空");
            }

            user.UserID = YitIdHelper.NextId();
            user.UserPwd = MD5Encrypt.MD5Hash(user.UserPwd);
            var bol = await _sysManagerServices.Add(user);
            await _sysManagerServices.Add(new LoggerEntity()
            {
                LogTime = DateTime.Now,
                LogContent = $"新增用户-{user.UserName}",
                LogMethod = "新增用户",
                LogURL = "用户管理",
                LogCreateBy = _userInfo.Id,
            });

            //实体参数
            return Success();
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="id"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> DeleteUser([FromQuery] string UserID)
        {
            var res = await _sysManagerServices.DelUser(UserID.ToLong());
            if (string.IsNullOrWhiteSpace(res))
            {
                return Success();
            }
            return BadResult(res);
        }

        /// <summary>
        /// 用户密码初始化
        /// </summary>
        /// <param name="UserID"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> Userinitialization([FromQuery] string UserID)
        {
            var userInfo = await _sysManagerServices.QuerySingle<User>(it => it.UserID == UserID.ToLong());
            userInfo.UserPwd = MD5Encrypt.MD5Hash("123456");
            var bol = await _sysManagerServices.Update(userInfo);
            await _sysManagerServices.Add(new LoggerEntity()
            {
                LogTime = DateTime.Now,
                LogContent = $"初始化密码-{userInfo.UserName}",
                LogMethod = "初始化密码",
                LogURL = "用户管理",
                LogCreateBy = _userInfo.Id,
            });

            //实体参数
            return Result(bol);
        }

        #endregion 用户数据操作

        #region 菜单分配按钮

        /// <summary>
        /// 分配按钮
        /// </summary>
        /// <param name="keyValuePairs"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> SaveMenuBtn([FromBody] JObject keyValuePairs)
        {
            //开始解析参数 menu是菜单ID menubtn是按钮数组
            if (keyValuePairs == null)
            {
                return BadResult("参数不正确");
            }

            //判断参数
            if (string.IsNullOrWhiteSpace(keyValuePairs["menu"]?.ToString()))
            {
                return BadResult("请选择菜单进行分配按钮");
            }
            if (string.IsNullOrWhiteSpace(keyValuePairs["menubtn"]?.ToString()))
            {
                return BadResult("请分配按钮");
            }

            //获取菜单ID
            var menu = keyValuePairs["menu"]?.ToLong();

            //获取菜单按钮
            var menubtn = keyValuePairs["menubtn"]?.ToString();

            //开始组织参数
            ArrayList ary = new ArrayList();

            //转换传递的字符串long数组
            JArray JArrayMX = JsonConvert.DeserializeObject<JArray>(menubtn);//这个是所选按钮明细
            for (int i = 0; i < JArrayMX.Count; i++)
            {
                ary.Add(JArrayMX[i].ToLong());
            }
            long[] result = (long[])ary.ToArray(typeof(long));
            var ret = await _sysManagerServices.AllotMenuBtn(menu.Value, result);

            return string.IsNullOrWhiteSpace(ret) ? Success() : BadResult(ret);
        }

        /// <summary>
        /// 获取已分配的按钮
        /// </summary>
        /// <param name="keyValuePairs"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> GetMenuBtn([FromBody] JObject keyValuePairs)
        {
            //开始解析参数 menu是菜单ID menubtn是按钮数组
            if (keyValuePairs == null)
            {
                return BadResult("参数不正确");
            }

            //判断参数
            if (string.IsNullOrWhiteSpace(keyValuePairs["menu"]?.ToString()))
            {
                return Success();
            }

            //获取菜单ID
            var menuID = keyValuePairs["menu"]?.ToLong();

            //根据菜单ID获取菜单按钮
            var data = await _sysManagerServices.GetMenuBtn(menuID.Value);
            return Success(data);
        }

        #endregion 菜单分配按钮

        #region 角色数据操作

        /// <summary>
        /// 获取角色表格数据
        /// </summary>
        /// <param name="layuiGridPager"> </param>
        /// <param name="RoleName"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetRoleDataGrid(LayuiGridPager layuiGridPager, string? RoleName, string? RoleState)
        {
            return await _sysManagerServices.GetRoleDataGrid(layuiGridPager.page, layuiGridPager.limit, layuiGridPager.CountNo, RoleName, RoleState);
        }

        /// <summary>
        /// 新增按钮
        /// </summary>
        /// <param name="button"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> InsertRole([FromBody] Role role)
        {
            if (role.ID != 0)
            {
                if (string.IsNullOrWhiteSpace(role.RoleScope))
                {
                    role.RoleScope = "0";
                }
                var bol = false;
                var roleInfo = await _sysManagerServices.QuerySingle<Role>(it => it.ID == role.ID);
                if (roleInfo != null)
                {
                    //2023-12-2 如果角色下已经分配了用户,不允许进行修改了
                    var data = await _sysManagerServices.GetRoleUser(role.ID.ToLong());
                    if (data.Length > 0)
                    {
                        //说明里面有已经分配的了用户 不让删除
                        return BadResult("该角色已经分配了用户,不能进行修改!");
                    }

                    //2023-08-16 修复禅道BUG 再修改的时候需要提示出来名称重复
                    if (roleInfo.RoleName == role.RoleName)
                    {
                        roleInfo.RoleCode = role.RoleCode;
                        roleInfo.RoleName = role.RoleName;
                        roleInfo.RoleRemark = role.RoleRemark;
                        roleInfo.RoleState = role.RoleState;
                        roleInfo.RoleScope = role.RoleScope;
                        bol = await _sysManagerServices.Update(roleInfo);

                        //实体参数
                    }
                    else
                    {
                        var ExistPostName = await _sysManagerServices.ExistBol<Role>(it => it.RoleName == role.RoleName);
                        if (ExistPostName)
                        {
                            return BadResult("已经存在角色");
                        }
                        bol = await _sysManagerServices.Update(role);
                        _sysManagerServices.WriteLog(new LoggerEntity
                        {
                            LogTime = DateTime.Now,
                            LogContent = $"修改角色-{role.RoleName}",
                            LogMethod = "新增角色",
                            LogURL = "角色管理",
                            LogCreateBy = _userInfo.Id,
                        });
                    }
                    return Result(bol);
                }
                else
                {
                    return BadResult("无效请求");
                }
            }

            //新增的时候 加入判断是否存在当前角色名称 如果存在不让添加
            var ExistName = await _sysManagerServices.ExistBol<Role>(it => it.RoleName == role.RoleName);
            if (ExistName)
            {
                return BadResult("已经存在角色");
            }
            role.ID = YitIdHelper.NextId();
            if (string.IsNullOrWhiteSpace(role.RoleScope))
            {
                role.RoleScope = "0";
            }
            await _sysManagerServices.Add(role);
            _sysManagerServices.WriteLog(new LoggerEntity
            {
                LogTime = DateTime.Now,
                LogContent = $"新增角色-{role.RoleName}",
                LogMethod = "新增角色",
                LogURL = "角色管理",
                LogCreateBy = _userInfo.Id,
            });

            //实体参数
            return Success();
        }

        /// <summary>
        /// 删除按钮
        /// </summary>
        /// <param name="id"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> DeleteRole([FromQuery] string id)
        {
            //删除可以使用基类里面的 del
            var Roleinfo = await _sysManagerServices.QuerySingle<Role>(it => it.ID == id.ToLong());
            if (Roleinfo != null)
            {
                //判断一下是否已经分配了用户 如果有用户 那么不允许删除
                var data = await _sysManagerServices.GetRoleUser(id.ToLong());
                if (data.Length > 0)
                {
                    //说明里面有已经分配的了用户 不让删除
                    return BadResult("该角色已经分配了用户,不能删除!");
                }

                //删除可以使用基类里面的 del
                var bol = await _sysManagerServices.Del<Role>(id.ToLong());

                //删除菜单的操作需要记录
                await _sysManagerServices.Add(new LoggerEntity()
                {
                    LogTime = DateTime.Now,
                    LogContent = $"删除角色-{Roleinfo.RoleName}",
                    LogMethod = "角色删除",
                    LogURL = "角色管理",
                    LogCreateBy = _userInfo.Id,
                });
                return Success();
            }
            else
            {
                return BadResult("角色不存在,请正确先择");
            }
        }

        /// <summary>
        /// 获取所有的菜单
        /// </summary>
        /// <returns> </returns>
        public async Task<IActionResult> GetModelData()
        {
            var data = await _sysManagerServices.GetMenuTreeData();

            return new JsonResult(new { status = new StatusInfo { code = 200, message = "操作成功" }, data });
        }

        /// <summary>
        /// 根据ID获取对应权限菜单
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> GetRoleModelData(string ID)
        {
            var data = await _sysManagerServices.GetRoleModelData(ID);

            var info = data.ToArray();

            //20231128 判断info  没有已经分配权限时 返回 null
            if (info.Length == 0)
            {
                return null;
            }
            return Success(info.Aggregate((a, b) => a + "," + b));
        }

        /// <summary>
        /// 分配菜单和按钮
        /// </summary>
        /// <param name="dTreeResult"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> AllotMenubutton([FromBody] JObject keyValuePairs)
        {
            //获取菜单和按钮
            JArray JArrayMX = JsonConvert.DeserializeObject<JArray>(keyValuePairs["Menubutton"].ToString());//这个是所选按钮明细
            List<DTreeResult> list = JArrayMX.ToObject<List<DTreeResult>>();

            //传递给业务层进行处理
            var data = await _sysManagerServices.AllotMenubutton(list, keyValuePairs["ID"].ToLong());
            if (data)
            {
                return Success();
            }
            else
            {
                return BadResult("分配失败");
            }
        }

        /// <summary>
        /// 角色分配用户
        /// </summary>
        /// <param name="keyValuePairs"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> GetRoleUser([FromBody] JObject keyValuePairs)
        {
            //开始解析参数 Role是角色ID
            if (keyValuePairs == null)
            {
                return BadResult("参数不正确");
            }

            //判断参数
            if (string.IsNullOrWhiteSpace(keyValuePairs["Role"]?.ToString()))
            {
                return Success();
            }

            //获取角色ID
            var RoleID = keyValuePairs["Role"]?.ToLong();

            //根据角色ID获取角色
            var data = await _sysManagerServices.GetRoleUser(RoleID.Value);
            return Success(data);
        }

        /// <summary>
        /// 分配用户
        /// </summary>
        /// <param name="keyValuePairs"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> AllotUserRole([FromBody] JObject keyValuePairs)
        {
            //开始解析参数 Role是角色ID RoleUser是角色用户
            if (keyValuePairs == null)
            {
                return BadResult("参数不正确");
            }

            //判断参数
            if (string.IsNullOrWhiteSpace(keyValuePairs["Role"]?.ToString()))
            {
                return BadResult("请选择菜单进行分配按钮");
            }
            if (string.IsNullOrWhiteSpace(keyValuePairs["RoleUser"]?.ToString()))
            {
                return BadResult("请分配按钮");
            }

            //获取角色ID
            var Role = keyValuePairs["Role"]?.ToLong();

            //获取用户
            var RoleUser = keyValuePairs["RoleUser"]?.ToString();

            //开始组织参数
            ArrayList ary = new ArrayList();

            //转换传递的字符串long数组
            if (RoleUser != "0")
            {
                JArray JArrayMX = JsonConvert.DeserializeObject<JArray>(RoleUser);//这个是所选按钮明细
                for (int i = 0; i < JArrayMX.Count; i++)
                {
                    ary.Add(JArrayMX[i].ToLong());
                }
            }
            long[] result = (long[])ary.ToArray(typeof(long));
            var res = await _sysManagerServices.AllotRoleUser(Role.Value, result);
            if (!string.IsNullOrWhiteSpace(res))
            {
                return BadResult(res);
            }

            //处理日志
            //采用另起线程异步处理,但是不进行等待
            Task.Run(async () =>
            {
                //开始 先查询
                var userinfo = await _sysManagerServices.Query<User>(it => result.Contains(it.UserID));

                //获取名称集合
                string buttonname = string.Join(",", userinfo.Select(it => it.UserName).ToArray());
                _sysManagerServices.Add(new LoggerEntity
                {
                    LogTime = DateTime.Now,
                    LogContent = $"角色管理分配用户-{buttonname}",
                    LogMethod = "角色管理分配用户",
                    LogURL = "角色管理",
                    LogCreateBy = _userInfo.Id,
                });
            });
            return Success();
        }

        public async Task<UIDataGrid> GetRoleUserDataGrid(LayuiGridPager layuiGridPager, string RoleID)
        {
            //查询用户数据返回 返回的用户数据
            return await _sysManagerServices.GetRoleUserDataGrid(layuiGridPager.page, layuiGridPager.limit, layuiGridPager.CountNo, RoleID);
        }

        #endregion 角色数据操作

        #region 参数配置

        /// <summary>
        /// 获取参数
        /// </summary>
        /// <param name="pager"> </param>
        /// <param name="totalCount"> </param>
        /// <param name="jObject"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetSysConfigDataGrid(LayuiGridPager pager, int totalCount, string? jObject)
        {
            return await _sysManagerServices.GetConfigGridData(pager.page, pager.limit, totalCount, jObject);
        }

        /// <summary>
        /// 保存字典
        /// </summary>
        /// <param name="itemInfos"> </param>
        /// <returns> </returns>
        [HttpPost]
        public async Task<IActionResult> EditConfig([FromBody] SysConfig sysConfig)
        {
            bool result;

            //根据获取到的ID重新获取一次参数配置
            var sysCon = await _sysManagerServices.QuerySingle<SysConfig>(it => it.ID == sysConfig.ID);
            sysCon.ConfigValue = sysConfig.ConfigValue;
            result = await _sysManagerServices.Update(sysCon);

            if (result)
            {
                return this.Success();
            }
            else
            {
                return this.BadResult();
            }
        }

        #endregion 参数配置
    }
}