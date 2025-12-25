using JC.Manager.Model.SysModels;
using Test.Retirement.IServices.Basic;
using Test.Retirement.Model.SysModels;

namespace Test.Retirement.IServices.AccountManager.Auth
{
    public interface IAuthServices : IBasicServices
    {
        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="username"> 姓名 </param>
        /// <param name="pwd"> 密码 </param>
        /// <returns> </returns>
        Task<UserModel> ChecKLogin(string username, string pwd);

        /// <summary>
        /// 根据用户Code获取密钥
        /// </summary>
        /// <param name="Code"> </param>
        /// <returns> </returns>
        Task<string> GetUserSecret(string UserCode);

        /// <summary>
        /// 获取菜单列表
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        Task<string> GetMenu(long ID);

        /// <summary>
        /// 获取权限菜单
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        Task<string> GetPermissionsMenuID(long ID, long[] RoleID, string URL);

        /// <summary>
        /// 获取当前菜单的缓存
        /// </summary>
        /// <param name="ID"> </param>
        /// <param name="RoleID"> </param>
        /// <returns> </returns>
        Task<List<MenuModel>> GetPermissionsMenu(long ID, long[] RoleID);

        /// <summary>
        /// 获取权限按钮
        /// </summary>
        /// <param name="userID"> </param>
        /// <param name="menuID"> </param>
        /// <param name="RoleID"> </param>
        /// <returns> </returns>
        Task<Tuple<string, string>> GetButtonHtml(long userID, long menuID, long[] RoleID);

        /// <summary>
        /// 获取版本号
        /// </summary>
        /// <returns> </returns>
        Task<MessageResult<Model.TableEntity.Main.Account>> GetVersion();
    }
}