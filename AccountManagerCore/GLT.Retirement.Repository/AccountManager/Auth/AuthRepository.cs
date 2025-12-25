using SqlSugar;
using SqlSugar.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IRepository.AccountManager.Auth;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Repository.Basic;

namespace Test.Retirement.Repository.AccountManager.Auth
{
    public class AuthRepository : BasicRepository, IAuthRepository
    {
        #region 注入SQLSUGAR

        public AuthRepository(ISqlSugarClient sqlSugarClient) : base(sqlSugarClient)
        {
        }

        #endregion 注入SQLSUGAR

        #region 登录

        /// <summary>
        /// 登录信息
        /// </summary>
        /// <param name="name"> </param>
        /// <param name="pwd"> </param>
        /// <returns> </returns>
        public async Task<UserModel> ChecKLogin(string name, string pwd)
        {
            var users = await DB.Queryable<User>()
                .Where(user => user.UserCode == name && user.UserPwd == MD5Encrypt.MD5Hash(pwd) && user.UserState == 1)
                .ToListAsync();

            if (!users.Any())
            {
                return null;
            }

            var user = users.First();

            var roles = await DB.Queryable<UserRole, Role>((userrole, role) => new object[] {
        JoinType.Inner, userrole.RoleID == role.ID })
                .Where((userrole, role) => userrole.UserID == user.UserID && role.RoleState == 1)
                .Select((userrole, role) => new
                {
                    role.RoleName,
                    role.ID,
                    role.RoleScope
                })
                .ToListAsync();

            UserModel userModel = new UserModel()
            {
                Id = user.UserID,
                RoleID = roles.Select(e => e.ID).ToArray(),
                Name = user.UserName,
                RoleName = string.Join(",", roles.Select(e => e.RoleName)),
                UserMobile = user.UserMobile,
                UserCode = user.UserCode,
                RoleScope = roles.FirstOrDefault().RoleScope.ToLong()
            };

            return userModel;
        }

        #endregion 登录

        #region 获取主页菜单

        public async Task<DataTable> GetMenu(long ID)
        {
            var TopDT = await DB.Queryable<Menu, RoleMenu, Role, UserRole>((Module, RoleModule, Roles, UsersRole) => new object[] {
            JoinType.Inner, Module.MenuID == RoleModule.MenuID,
            JoinType.Inner, Roles.ID == RoleModule.RoleID,
            JoinType.Inner, Roles.ID == UsersRole.RoleID && UsersRole.UserID==ID})
                .Where(Module => Module.MenuState == 1)
                .GroupBy((Module, RoleModule, Roles, UsersRole) => new
                {
                    Module.MenuID,
                    Module.MenuParentID,
                    Module.MenuName,
                    Module.MenuIcon,
                    Module.MenuSort,
                    Module.MenuLink,
                    Module.MenuTitle,
                }).OrderBy(Module => Module.MenuSort, OrderByType.Desc)
                .Select((Module, RoleModule, Roles, UsersRole) => new
                {
                    Module.MenuID,
                    Module.MenuParentID,
                    Module.MenuName,
                    Module.MenuIcon,
                    Module.MenuSort,
                    Module.MenuLink,
                    Module.MenuTitle,
                }).ToDataTableAsync();

            return TopDT;
        }

        public string Child(string ID, DataTable dataTable)
        {
            string strJSON = string.Empty;
            DataRow[] drs = dataTable.Select("MenuParentID='" + ID + "'", "MenuSort");
            foreach (DataRow dr in drs)
            {
                string _row = "";
                _row += "{\"title\":\"" + Convert.ToString(dr["MenuName"]) + "\",";
                _row += "\"icon\":\"" + Convert.ToString(dr["MenuIcon"]) + "\",";
                _row += "\"href\":\"" + Convert.ToString(dr["MenuLink"]) + "\",";
                _row += "\"target\":\"_self\"";
                DataRow[] drss = dataTable.Select("MenuParentID = '" + Convert.ToString(dr["MenuID"]) + "'");
                if (drss.Length > 0)
                {
                    _row += ",";
                    _row += "\"child\":[" + Child(Convert.ToString(dr["MenuID"]), dataTable) + "]},";
                }
                else
                {
                    _row += "},";
                }
                strJSON += _row;
            }
            strJSON = strJSON.TrimEnd(',');
            return strJSON;
        }

        #endregion 获取主页菜单

        #region 权限验证 判断是否存在菜单权限

        /// <summary>
        /// 获取权限菜单
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        public async Task<List<MenuModel>> GetPermissionsMenu(long ID, long[] RoleID)
        {
            //根据ID 和 URL进行菜单判断
            return await DB.Queryable<Menu, RoleMenu, UserRole>((menu, Rolemenu, userole) => new object[] {
                            JoinType.Inner, menu.MenuID == Rolemenu.MenuID,
                            JoinType.Inner,Rolemenu.RoleID==userole.RoleID})
                .Where((menu, Rolemenu, userole) => RoleID.Contains(userole.RoleID) && userole.UserID == ID)
                                   .Select((menu, Rolemenu, userole) => new MenuModel()
                                   {
                                       MenuID = menu.MenuID,
                                       RoleID = Rolemenu.RoleID,
                                       UserID = userole.UserID,
                                       MenuURL = menu.MenuLink,
                                   }).ToListAsync();
        }

        #endregion 权限验证 判断是否存在菜单权限

        #region 权限验证 根据权限动态分配按钮

        /// <summary>
        /// 获取所有权限按钮
        /// </summary>
        /// <param name="ID"> </param>
        /// <param name="RoleID"> </param>
        /// <returns> </returns>
        public async Task<List<ButtonModel>> GetPermissionsButton(long ID, long[] RoleID)
        {
            return await DB.Queryable<Button, RoleMenuBtn, UserRole, MenuButton>((btn, Rolemenubtn, userole, menubtn) => new object[] {
                            JoinType.Inner, btn.ID == Rolemenubtn.BtnID,
                            JoinType.Inner,userole.RoleID==Rolemenubtn.RoleID,
                            JoinType.Inner,menubtn.ButtonID==Rolemenubtn.BtnID &&menubtn.MenuID==Rolemenubtn.MenuID })
                .Where((btn, Rolemenubtn, userole, menubtn) => RoleID.Contains(Rolemenubtn.RoleID))
                            .Select((btn, Rolemenubtn, userole, menubtn) => new ButtonModel()
                            {
                                RoleID = userole.RoleID,
                                UserID = userole.UserID,
                                ButtonID = Rolemenubtn.BtnID,
                                MenuID = Rolemenubtn.MenuID,
                                ButtonCode = btn.ButtonCode,
                                ButtonName = btn.ButtonName,
                                ButtonEvent = btn.ButtonEvent,
                                ButtonIcon = btn.ButtonIcon,
                                ButtonState = btn.ButtonState,
                                ButtonType = btn.ButtonType,
                            }).ToListAsync();
        }

        #endregion 权限验证 根据权限动态分配按钮
    }
}