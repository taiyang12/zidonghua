using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IServices.Basic;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.TableEntity.Main;

namespace Test.Retirement.IServices.AccountManager.SysManager
{
    public interface ISysManagerServices : IBasicServices
    {
        #region 数据获取

        /// <summary>
        /// 获取按钮
        /// </summary>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetButton(int Page, int rows, int CountNO, string ButtonName, string? ButtonState);

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetUser(int Page, int rows, int CountNO, string UserCode, string UserMobile, string UserName, int? UserState);

        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetMenu(long[] RoleID, long UserID);

        /// <summary>
        /// 获取部门
        /// </summary>
        /// <param name=""> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetDept();

        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        Task<List<Menu>> GetMenuList(long[] RoleID, long UserID);

        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        Task<List<Dept>> GetDeptList();

        Task<List<Dept>> GetDeptList2();

        /// <summary>
        /// 获取树形下拉框
        /// </summary>
        /// <param name="menus"> </param>
        /// <returns> </returns>
        Task<List<SelectViewData>> GetTreeMenuList(List<Menu> menus);

        /// <summary>
        /// 获取角儿
        /// </summary>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetRoleDataGrid(int Page, int rows, int CountNO, string RoleName, string RoleState);

        /// <summary>
        /// 获取树形下拉框
        /// </summary>
        /// <param name="menus"> </param>
        /// <returns> </returns>
        Task<List<SelectViewData>> GetTreeDeptList(List<Dept> Depts);

        Task<List<SelectViewData>> GetTreeDeptList2(List<Dept> Depts);

        /// <summary>
        /// 判断button按钮是否被分配过
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        Task<bool> ButtonIsUsing(long ID);

        /// <summary>
        /// 获取已分配角色的用户
        /// </summary>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetRoleUserDataGrid(int Page, int rows, int CountNO, string RoleID);

        #endregion 数据获取

        #region 菜单分配按钮

        /// <summary>
        /// 菜单分配按钮 先删除后插入
        /// </summary>
        /// <param name="MenuID"> </param>
        /// <param name="BtnID"> </param>
        /// <returns> </returns>
        Task<string> AllotMenuBtn(long MenuID, long[] BtnID);

        /// <summary>
        /// 根据菜单ID获取按钮
        /// </summary>
        /// <param name="MenuID"> </param>
        /// <returns> </returns>
        Task<long[]> GetMenuBtn(long MenuID);

        /// <summary>
        /// 判断菜单是否被分配了
        /// </summary>
        /// <param name="MenuID"> </param>
        /// <returns> </returns>
        Task<bool> IsAllotMenu(long MenuID);

        #endregion 菜单分配按钮

        #region 分配按钮

        Task<List<TreeGridModel>> GetMenuTreeData();

        /// <summary>
        /// 获取已经存在的权限
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        Task<List<string>> GetRoleModelData(string ID);

        Task<bool> AllotMenubutton(List<DTreeResult> dTreeResults, long RoleID);

        #endregion 分配按钮

        #region 分配用户

        /// <summary>
        /// 根据角色ID 获取已分配的用户
        /// </summary>
        /// <param name="RoleID"> </param>
        /// <returns> </returns>
        Task<long[]> GetRoleUser(long RoleID);

        /// <summary>
        /// 分配角色到用户
        /// </summary>
        /// <param name="RoleID"> </param>
        /// <param name="UserID"> </param>
        /// <returns> </returns>
        Task<string> AllotRoleUser(long RoleID, long[] UserID);

        #endregion 分配用户

        #region 删除用户

        Task<string> DelUser(long UserID);

        #endregion 删除用户

        #region 参数配置

        /// <summary>
        /// 分页
        /// </summary>
        /// <param name="Page"> </param>
        /// <param name="rows"> </param>
        /// <param name="CountNO"> </param>
        /// <param name="jObject"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetConfigGridData(int Page, int rows, int CountNO, string jObject);

        #endregion 参数配置
    }
}