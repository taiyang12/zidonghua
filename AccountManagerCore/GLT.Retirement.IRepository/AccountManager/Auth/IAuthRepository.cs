using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.Model.SysModels;

namespace Test.Retirement.IRepository.AccountManager.Auth
{
    public interface IAuthRepository : IBasicRepository
    {
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="name"></param>
        /// <param name="pwd"></param>
        /// <returns></returns>
        Task<UserModel> ChecKLogin(string name, string pwd);

        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        Task<DataTable> GetMenu(long ID);

        /// <summary>
        /// 获取当前菜单的缓存
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="RoleID"></param>
        /// <returns></returns>
        Task<List<MenuModel>> GetPermissionsMenu(long ID, long[] RoleID);

        /// <summary>
        /// 获取权限按钮
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="RoleID"></param>
        /// <returns></returns>
        Task<List<ButtonModel>> GetPermissionsButton(long ID, long[] RoleID);
    }
}
