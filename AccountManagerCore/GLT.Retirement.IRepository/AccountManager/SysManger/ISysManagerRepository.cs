using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.TableEntity.Main;

namespace Test.Retirement.IRepository.AccountManager.SysManger
{
    public interface ISysManagerRepository : IBasicRepository
    {
        #region 数据获取
        /// <summary>
        /// 获取按钮
        /// </summary>
        /// <param name="ButtonName"></param>
        /// <returns></returns>
        Task<UIDataGrid> GetButton(int Page, int rows, int CountNO, string ButtonName, string ButtonState);

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="UsernName"></param>
        /// <returns></returns>
        Task<UIDataGrid> GetUser(int Page, int rows, int CountNO, string UserCode, string UserMobile, string UserName, int? UserState);

        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <param name="ButtonName"></param>
        /// <returns></returns>
        Task<List<Menu>> GetMenu(long[] RoleID, long UserID);
        Task<List<Menu>> GetMenu();
        /// <summary>
        /// 获取所有按钮
        /// </summary>
        /// <returns></returns>
        Task<List<Button>> GetButtonList();
        /// <summary>
        /// 获取角儿
        /// </summary>
        /// <param name="ButtonName"></param>
        /// <returns></returns>
        Task<UIDataGrid> GetRoleDataGrid(int Page, int rows, int CountNO, string RoleName, string RoleState);
        /// <summary>
        /// 获取部门
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        Task<List<Dept>> GetDept();

        /// <summary>
        /// 获取已分配角色的用户
        /// </summary>
        /// <param name="ButtonName"></param>
        /// <returns></returns>
        Task<UIDataGrid> GetRoleUserDataGrid(int Page, int rows, int CountNO, string RoleID);
        #endregion

        #region 判断菜单是否存在按钮
        /// <summary>
        /// 判断菜单是否存在按钮,如果存在就删掉
        /// </summary>
        /// <param name="menuID"></param>
        /// <returns></returns>
        Task<bool> ExistMenuBtn(long menuID);
        #endregion

        #region 判断按钮是否正常
        /// <summary>
        /// 判断按钮是否正常
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        Task<bool> ButtonIsNormal(long[] ID);
        #endregion

        #region 分配权限
        /// <summary>
        /// 获取已经存在的权限
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        Task<List<string>> GetRoleModelData(string ID);
        /// <summary>
        /// 删除 角色 菜单对应关系
        /// </summary>
        /// <param name="RoleID"></param>
        /// <returns></returns>
        Task<bool> DeleteRoleModuleByRoleID(long RoleID);
        /// <summary>
        /// 删除 角色 菜单 按钮 对应关系
        /// </summary>
        /// <param name="RoleID"></param>
        /// <returns></returns>
        Task<bool> DeleteRoleModButtonByRoleID(long RoleID);

        /// <summary>
        /// 判断用户是否存在角色表,如果存在就删掉
        /// </summary>
        /// <param name="menuID"></param>
        /// <returns></returns>
        Task<bool> ExistUserRole(long RoleID);
        #endregion

        #region 判断用户是否正常
        /// <summary>
        /// 判断按钮是否正常
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        Task<bool> UserIsNormal(long[] ID);
        #endregion
    }
}
