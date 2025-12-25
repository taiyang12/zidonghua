using SqlSugar;
using SqlSugar.Extensions;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IRepository.AccountManager.SysManger;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SysModels.Main;
using Test.Retirement.Repository.Basic;
using Button = Test.Retirement.Model.TableEntity.Main.Button;
using Dept = Test.Retirement.Model.TableEntity.Main.Dept;
using Menu = Test.Retirement.Model.TableEntity.Main.Menu;
using MenuButton = Test.Retirement.Model.TableEntity.Main.MenuButton;
using Role = Test.Retirement.Model.TableEntity.Main.Role;
using RoleMenu = Test.Retirement.Model.TableEntity.Main.RoleMenu;
using RoleMenuBtn = Test.Retirement.Model.TableEntity.Main.RoleMenuBtn;
using User = Test.Retirement.Model.TableEntity.Main.User;
using UserRole = Test.Retirement.Model.TableEntity.Main.UserRole;

namespace Test.Retirement.Repository.AccountManager.SysManger
{
    public class SysManagerRepository : BasicRepository, ISysManagerRepository
    {
        public SysManagerRepository(ISqlSugarClient sqlSugarClient) : base(sqlSugarClient)
        {
        }

        #region 获取数据

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="Page"></param>
        /// <param name="rows"></param>
        /// <param name="CountNO"></param>
        /// <param name="UserName"></param>
        /// <returns></returns>
        public async Task<UIDataGrid> GetUser(int Page, int rows, int CountNO, string UserCode, string UserMobile, string UserName, int? UserState)
        {
            string sql = @"
SELECT
	`u`.`UserID` AS `UserID`,
	`u`.`UserCode` AS `UserCode`,
	`u`.`UserMobile` AS `UserMobile`,
	`u`.`UserName` AS `UserName`,
	`u`.`UserGender` AS `UserGender`,
	`u`.`UserIDCard` AS `UserIDCard`,
		`u`.`UserState` AS `UserState`,
	`u`.`UserAddress` AS `UserAddress`,
	`u`.`UserMail` AS `UserMail`,
	`u`.`UserDeptID` AS `UserDeptID`,
	group_concat( r.RoleName SEPARATOR '/' ) AS RoleName
FROM
	`Sys_User` `u`
LEFT JOIN `Sys_UserRole` `ur` ON
	( `u`.`UserID` = `ur`.`UserID` )
LEFT JOIN `Sys_Role` `r` ON
	( `ur`.`RoleID` = `r`.`ID` )
LEFT JOIN `Sys_dept` `d` ON
	( `u`.`UserDeptID` = `d`.`DeptID` )
GROUP BY
	`u`.`UserID`,
	`u`.`UserName`,
	`u`.`UserMobile`,
	`u`.UserState
ORDER BY
	`u`.`UserID` DESC ";
            RefAsync<int> totalCount = 0;
            var data = await DB.SqlQueryable<MainUserModel>(sql)
                        .WhereIF(!string.IsNullOrWhiteSpace(UserCode), u => u.UserCode.Contains(UserCode))
                        .WhereIF(!string.IsNullOrWhiteSpace(UserMobile), u => u.UserMobile.Contains(UserMobile))
                        .WhereIF(!string.IsNullOrWhiteSpace(UserName), u => u.UserName.Contains(UserName))
                        .WhereIF(!string.IsNullOrWhiteSpace(UserState.ToString()), u => u.UserState == UserState.Value)
                .OrderBy(fuser => fuser.UserID, OrderByType.Desc).ToPageListAsync(Page, rows, totalCount);

            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ToString(),
                data = data
            };
            return uIDataGrid;

            //        RefAsync<int> totalCount = 0;
            //        var obj = await DB.Queryable<User, UserRole, Role, Dept>((u, ur, r, d) => new object[] {
            //    JoinType.Left, u.UserID == ur.UserID,
            //    JoinType.Left, ur.RoleID == r.ID,
            //    JoinType.Left, u.UserDeptID == d.DeptID
            //})
            //        .Select((u, ur, r, d) => new
            //        {
            //            u.UserID,
            //            u.UserCode,
            //            u.UserMobile,
            //            u.UserName,
            //            u.UserGender,
            //            u.UserState,
            //            u.UserIDCard,
            //            u.UserAddress,
            //            u.UserMail,
            //            RoleNames = r.RoleName,
            //            u.UserDeptID
            //        })
            //        .WhereIF(!string.IsNullOrWhiteSpace(UserCode), u => u.UserCode.Contains(UserCode))
            //        .WhereIF(!string.IsNullOrWhiteSpace(UserMobile), u => u.UserMobile.Contains(UserMobile))
            //        .WhereIF(!string.IsNullOrWhiteSpace(UserName), u => u.UserName.Contains(UserName))
            //        .WhereIF(!string.IsNullOrWhiteSpace(UserState.ToString()), u => u.UserState == UserState.Value)
            //        .OrderBy(u => u.UserID, OrderByType.Desc)
            //        .Distinct()
            //        .ToPageListAsync(Page, rows, totalCount);

            //        var groupedData = obj.GroupBy(d => new { d.UserID, d.UserCode, d.UserMobile, d.UserName, d.UserGender, d.UserState, d.UserIDCard, d.UserAddress, d.UserMail, d.UserDeptID })
            //                .Select(g => new
            //                {
            //                    g.Key.UserID,
            //                    g.Key.UserCode,
            //                    g.Key.UserMobile,
            //                    g.Key.UserName,
            //                    g.Key.UserGender,
            //                    g.Key.UserState,
            //                    g.Key.UserIDCard,
            //                    g.Key.UserAddress,
            //                    g.Key.UserMail,
            //                    g.Key.UserDeptID,
            //                    RoleNames = string.Join(",", g.Select(d => d.RoleNames).Distinct())
            //                })
            //                .ToList();

            //        UIDataGrid uIDataGrid = new UIDataGrid
            //        {
            //            code = "0",
            //            count = totalCount.ObjToString(),
            //            data = groupedData
            //        };
            //        return uIDataGrid;
        }

        /// <summary>
        /// 获取按钮
        /// </summary>
        /// <param name="Page"></param>
        /// <param name="rows"></param>
        /// <param name="CountNO"></param>
        /// <param name="ButtonName"></param>
        /// <returns></returns>
        public async Task<UIDataGrid> GetButton(int Page, int rows, int CountNO, string ButtonName, string ButtonState)
        {
            RefAsync<int> totalCount = 0;

            var obj = await DB.Queryable<Button>()
                .WhereIF(!string.IsNullOrWhiteSpace(ButtonName), it => it.ButtonName.Contains(ButtonName))
                .WhereIF(!string.IsNullOrWhiteSpace(ButtonState), it => it.ButtonState == ButtonState.ToInt() && it.ButtonState == 1)
                .OrderBy(it => it.ID, OrderByType.Desc).ToPageListAsync(Page, rows, totalCount);
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = obj
            };
            return uIDataGrid;
        }

        /// <summary>
        /// 获取管理员菜单
        /// </summary>
        /// <param name="RoleID"></param>
        /// <param name="UserID"></param>
        /// <returns></returns>
        public async Task<List<Menu>> GetMenu(long[] RoleID, long UserID)
        {
            //根据用户ID和角色ID 获取相对应的权限 先管理员使用
            return await DB.Queryable<Menu>().Where(it => it.MenuState == 1)
          .GroupBy((Module) => new
          {
              Module.MenuID,
              Module.MenuParentID,
              Module.MenuName,
              Module.MenuTitle,
              Module.MenuIcon,
              Module.MenuSort,
              Module.MenuLink,
              Module.MenuState,
          }).OrderBy(Module => Module.MenuSort, OrderByType.Desc)
          .Select((Module) => new Menu()
          {
              MenuID = Module.MenuID,
              MenuParentID = Module.MenuParentID,
              MenuName = Module.MenuName,
              MenuTitle = Module.MenuTitle,
              MenuIcon = Module.MenuIcon,
              MenuSort = Module.MenuSort,
              MenuLink = Module.MenuLink,
              MenuState = Module.MenuState,
          }).ToListAsync();
        }

        public async Task<List<Menu>> GetMenu()
        {
            //根据用户ID和角色ID 获取相对应的权限 先管理员使用
            //菜单分配 状态禁用显示不出来
            return await DB.Queryable<Menu>().Where(Model => Model.MenuState != 0)
                 .GroupBy((Module) => new
                 {
                     Module.MenuID,
                     Module.MenuParentID,
                     Module.MenuName,
                     Module.MenuTitle,
                     Module.MenuIcon,
                     Module.MenuSort,
                     Module.MenuLink,
                     Module.MenuState,
                 }).OrderBy(Module => Module.MenuSort, OrderByType.Desc)
                 .Select((Module) => new Menu()
                 {
                     MenuID = Module.MenuID,
                     MenuParentID = Module.MenuParentID,
                     MenuName = Module.MenuName,
                     MenuTitle = Module.MenuTitle,
                     MenuIcon = Module.MenuIcon,
                     MenuSort = Module.MenuSort,
                     MenuLink = Module.MenuLink,
                     MenuState = Module.MenuState,
                 }).ToListAsync();
        }

        public async Task<List<Button>> GetButtonList()
        {
            return await DB.Queryable<MenuButton, Button>((menu, button) => new object[] {
                                JoinType.Inner, menu.ButtonID == button.ID})
                                     .Select((menu, button) => new Button()
                                     {
                                         ID = button.ID,
                                         ButtonName = button.ButtonName,
                                         ButtonIcon = button.ButtonIcon,
                                         ButtonEvent = menu.MenuID.ToString()
                                     }).ToListAsync();
        }

        /// <summary>
        /// 获取角色数据
        /// </summary>
        /// <param name="ButtonName"></param>
        /// <returns></returns>
        public async Task<UIDataGrid> GetRoleDataGrid(int Page, int rows, int CountNO, string RoleName, string RoleState)
        {
            RefAsync<int> totalCount = 0;

            var obj = await DB.Queryable<Role>()
                .WhereIF(!string.IsNullOrWhiteSpace(RoleName), it => it.RoleName.Contains(RoleName))
                .WhereIF(!string.IsNullOrWhiteSpace(RoleState), it => it.RoleState == RoleState.ToInt())
                .OrderBy(it => it.ID, OrderByType.Desc).ToPageListAsync(Page, rows, totalCount);
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = obj
            };
            return uIDataGrid;
        }

        /// <summary>
        /// 获取已分配角色的用户
        /// </summary>
        /// <param name="ButtonName"></param>
        /// <returns></returns>
        public async Task<UIDataGrid> GetRoleUserDataGrid(int Page, int rows, int CountNO, string RoleID)
        {
            RefAsync<int> totalCount = 0;
            var data = await DB.Queryable<User, UserRole>((user, userole) => new object[] {
                                JoinType.Inner, user.UserID == userole.UserID})
                .Where((user, userole) => userole.RoleID == RoleID.ToLong())
                                       .Select((user, userole) => new User()
                                       {
                                           UserName = user.UserName,
                                           UserCode = user.UserCode,
                                           UserMobile = user.UserMobile,
                                           UserGender = user.UserGender,
                                           UserIDCard = user.UserIDCard,
                                           UserAddress = user.UserAddress,
                                           UserState = user.UserState,
                                           UserMail = user.UserMail,
                                       }).ToPageListAsync(Page, rows, totalCount);
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = data
            };
            return uIDataGrid;
        }

        #endregion 获取数据

        #region 分配按钮

        /// <summary>
        /// 判断页面是否存在按钮,如果存在就删掉 不存在就直接返回true
        /// </summary>
        /// <param name="menuID"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> ExistMenuBtn(long MenuID)
        {
            if (await DB.Queryable<MenuButton>().AnyAsync(it => it.MenuID == MenuID))
            {
                var delresult = await DB.Deleteable<MenuButton>().Where(it => it.MenuID == MenuID).ExecuteCommandAsync();
                //先删除页面按钮
                if (delresult < 0)
                {
                    throw new Exception("删除角色菜单权限失败！");
                }
            }
            return true;
        }

        /// <summary>
        /// 按钮是否正常
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<bool> ButtonIsNormal(long[] ID)
        {
            bool bol = false;
            var data = await DB.Queryable<Button>().Where(it => ID.Contains(it.ID)).ToListAsync();
            if (data.Any(it => it.ButtonState == 0))
            {
                return bol;
            }
            return true;
        }

        #endregion 分配按钮

        #region 判断用户是否正常

        /// <summary>
        /// 判断用户是否正常
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<bool> UserIsNormal(long[] ID)
        {
            bool bol = false;
            var data = await DB.Queryable<User>().Where(it => ID.Contains(it.UserID)).ToListAsync();
            if (data.Any(it => it.UserState == 0))
            {
                return bol;
            }
            return true;
        }

        #endregion 判断用户是否正常

        #region 分配权限

        /// <summary>
        /// 获取角色存在的权限
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<List<string>> GetRoleModelData(string ID)
        {
            List<string> strings = new List<string>();
            var data = await DB.Queryable<Menu, RoleMenu>((menu, Rolemenu) => new object[] {
                            JoinType.Inner, menu.MenuID == Rolemenu.MenuID&& menu.MenuState >=1 &&Rolemenu.RoleID==ID.ToLong() })
              .Select((menu, Rolemenu) => new Menu()
              {
                  MenuID = Rolemenu.MenuID,
              }).ToListAsync();
            //获取按钮ID
            var Button = await DB.Queryable<RoleMenuBtn>().Where(it => it.RoleID == ID.ToLong()).ToListAsync();
            string No = string.Empty;
            foreach (var dr2 in data)
            {
                strings.Add(dr2.MenuID.ToString());
            }
            foreach (var item in Button)
            {
                strings.Add(item.MenuID.ToString() + "-" + item.BtnID.ToString());
            }
            return strings;
        }

        /// <summary>
        /// 删除角色和菜单关系
        /// </summary>
        /// <param name="roleID"></param>
        /// <returns></returns>
        public async Task<bool> DeleteRoleModuleByRoleID(long roleID) => await DB.Deleteable<RoleMenu>(it => it.RoleID == roleID).ExecuteCommandAsync() >= 0;

        /// <summary>
        /// 删除 角色 菜单 按钮 关系
        /// </summary>
        /// <param name="roleID"></param>
        /// <returns></returns>
        public async Task<bool> DeleteRoleModButtonByRoleID(long roleID) => await DB.Deleteable<RoleMenuBtn>(it => it.RoleID == roleID).ExecuteCommandAsync() >= 0;

        /// <summary>
        /// 判断用户是否存在角色表,如果存在就删掉
        /// </summary>
        /// <param name="menuID"></param>
        /// <returns></returns>
        public async Task<bool> ExistUserRole(long RoleID)
        {
            if (await DB.Queryable<UserRole>().AnyAsync(it => it.RoleID == RoleID))
            {
                var delresult = await DB.Deleteable<UserRole>().Where(it => it.RoleID == RoleID).ExecuteCommandAsync();
                var delresult2 = await DB.Deleteable<RoleMenuBtn>().Where(it => it.RoleID == RoleID).ExecuteCommandAsync();
                //先删除页面按钮
                if (delresult < 0)
                {
                    throw new Exception("删除角色菜单权限失败！");
                }
            }
            return true;
        }

        #endregion 分配权限

        #region 部门

        /// <summary>
        /// 部门
        /// </summary>
        /// <returns></returns>
        public async Task<List<Dept>> GetDept()
        {
            var data = await DB.Queryable<Dept>().ToListAsync();
            return data;
        }

        #endregion 部门
    }
}