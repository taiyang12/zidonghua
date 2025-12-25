using JC.Manager.Model.SysModels;
using SqlSugar;
using System.Data;
using System.Text;
using Test.Retirement.Common;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.IRepository.AccountManager.Auth;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.AccountManager.Auth;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Services.Basic;

namespace Test.Retirement.Services.AccountManager.Auth
{
    public class AuthServices : BasicServices, IAuthServices
    {
        private string CaCheName { get => GlobalContext.SystemConfig.CacheName; }

        #region 注入

        //这里需要注入一下仓储层的接口,如果不需要自定义方法 一定要把基类注入进去 不然取不到的
        /// <summary>
        /// 仓储基类
        /// </summary>
        private IBasicRepository _dal;

        private IUserInfo _userInfo;

        private IAuthRepository _authRepository;

        /// <summary>
        /// 构造函数(使用构造函数注入方式)
        /// </summary>
        /// <param name="dal"> </param>
        public AuthServices(IBasicRepository dal, IAuthRepository authRepository, IUserInfo userInfo)
        {
            _dal = dal;
            BaseDal = dal;
            _authRepository = authRepository;
            _userInfo = userInfo;
        }

        #endregion 注入

        #region 登录

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="username"> </param>
        /// <param name="pwd"> </param>
        /// <returns> </returns>
        /// <exception cref="NotImplementedException"> </exception>
        public async Task<UserModel> ChecKLogin(string username, string pwd)
        {
            //to do
            //根据用户姓名和密码查询用户信息
            return await _authRepository.ChecKLogin(username, pwd);
        }

        #endregion 登录

        #region 登录之后获取首页菜单缓存

        /// <summary>
        /// 获取主页菜单缓存
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        public async Task<string> GetMenu(long ID)
        {
            string MenuList = string.Empty;
            MenuList = GetMenuByDataTable(await _authRepository.GetMenu(ID));
            return MenuList;
        }

        public string GetMenuByDataTable(DataTable TopDT)
        {
            DataRow[] drs = TopDT.Select("MenuParentID='-1'", "MenuSort");
            string strJSON = "[";
            foreach (DataRow dr in drs)
            {
                string row = "";
                row += "{\"title\":\"" + Convert.ToString(dr["MenuName"]) + "\",";
                row += "\"icon\":\"" + Convert.ToString(dr["MenuIcon"]) + "\",";
                row += "\"href\":\"" + Convert.ToString(dr["MenuLink"]) + "\",";
                row += "\"target\":\"_self\"";
                DataRow[] drss = TopDT.Select("MenuParentID = '" + Convert.ToString(dr["MenuID"]) + "'");
                if (drss.Length > 0)
                {
                    row += ",";
                    row += "\"child\":[" + Child(Convert.ToString(dr["MenuID"]), TopDT) + "]},";
                }
                else
                {
                    row += ",";
                    row += "\"child\":[]},";
                }
                strJSON += row;
            }
            strJSON = strJSON.TrimEnd(',');
            strJSON = strJSON + "]";
            return strJSON;
        }

        public string Child(string ID, DataTable dataTable)
        {
            string strJSON = string.Empty;
            DataRow[] drs = dataTable.Select("MenuParentID='" + ID + "'", "MenuSort");
            foreach (DataRow dr in drs)
            {
                string row = "";
                row += "{\"title\":\"" + Convert.ToString(dr["MenuName"]) + "\",";
                row += "\"icon\":\"" + Convert.ToString(dr["MenuIcon"]) + "\",";
                row += "\"href\":\"" + Convert.ToString(dr["MenuLink"]) + "\",";
                row += "\"target\":\"_self\"";
                DataRow[] drss = dataTable.Select("MenuParentID = '" + Convert.ToString(dr["MenuID"]) + "'");
                if (drss.Length > 0)
                {
                    row += ",";
                    row += "\"child\":[" + Child(Convert.ToString(dr["MenuID"]), dataTable) + "]},";
                }
                else
                {
                    row += "},";
                }
                strJSON += row;
            }
            strJSON = strJSON.TrimEnd(',');
            return strJSON;
        }

        #endregion 登录之后获取首页菜单缓存

        #region 获取权限菜单

        /// <summary>
        /// 获取权限菜单
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        public async Task<string> GetPermissionsMenuID(long ID, long[] RoleID, string URL)
        {
            var MenuList = new List<MenuModel>();

            //判断一下是否存在对象
            MenuList = await GetPermissionsMenu(ID, RoleID);

            var data = MenuList.Where(it => it.UserID == ID && RoleID.Contains(it.RoleID) && it.MenuURL == URL);
            return data.FirstOrDefault()?.MenuID.ToString();
        }

        #endregion 获取权限菜单

        #region 根据权限获取菜单按钮(加入缓存)

        /// <summary>
        /// 根据权限获取按钮(缓存)
        /// </summary>
        /// <param name="ID"> </param>
        /// <param name="RoleID"> </param>
        /// <returns> </returns>
        public async Task<List<ButtonModel>> GetPermissionsButton(long ID, long[] RoleID)
        {
            List<ButtonModel> buttonModels = new List<ButtonModel>();
            buttonModels = await _authRepository.GetPermissionsButton(ID, RoleID);
            return buttonModels;
        }

        /// <summary>
        /// 根据权限获取菜单(缓存)
        /// </summary>
        /// <param name="ID"> </param>
        /// <param name="RoleID"> </param>
        /// <returns> </returns>
        public async Task<List<MenuModel>> GetPermissionsMenu(long ID, long[] RoleID)
        {
            return await _authRepository.GetPermissionsMenu(ID, RoleID);
        }

        #endregion 根据权限获取菜单按钮(加入缓存)

        #region 动态回去当前页面按钮

        /// <summary>
        /// 获取到用户按钮之后开始组合返回HTML
        /// </summary>
        /// <param name="UserButton"> </param>
        /// <returns> </returns>
        public async Task<Tuple<string, string>> GetButtonHtml(long userID, long menuID, long[] RoleID)
        {
            var UserButton = await GetPermissionsButton(userID, RoleID);
            UserButton = UserButton.Where(it => it.UserID == userID && it.MenuID == menuID).GroupBy(x => new { x.ButtonCode, x.ButtonName, x.ButtonEvent, x.ButtonIcon, x.ButtonType }).Select(s => (new ButtonModel { ButtonIcon = s.Key.ButtonIcon, ButtonEvent = s.Key.ButtonEvent, ButtonName = s.Key.ButtonName, ButtonCode = s.Key.ButtonCode, ButtonType = s.Key.ButtonType })).ToList();
            StringBuilder Tools = new StringBuilder();
            StringBuilder ToolBar = new StringBuilder();
            foreach (var item in UserButton)
            {
                switch (item.ButtonType)
                {
                    case 1:
                        ToolBar.Append("<button id='" + item.ButtonCode + "'");
                        ToolBar.Append(" title='" + item.ButtonName + "'");
                        ToolBar.Append(" href='#' class='layui-btn layui-btn-sm  " + GetKeyBtn(item.ButtonEvent.ToString()) + "'");
                        ToolBar.Append(" lay-event='" + item.ButtonEvent + "'>");
                        ToolBar.Append("<i class='layui-icon " + item.ButtonIcon + "'></i>");
                        ToolBar.Append(item.ButtonName + "</button>");
                        break;

                    case 2:
                        Tools.Append("<button id='" + item.ButtonCode + "'");
                        Tools.Append(" title='" + item.ButtonName + "'");
                        Tools.Append(" href='#' class='layui-btn layui-btn-sm  " + GetKeyBtn(item.ButtonEvent.ToString()) + "'");
                        Tools.Append(" lay-event='" + item.ButtonEvent + "'>");
                        Tools.Append("<i class='layui-icon " + item.ButtonIcon + "'></i>");
                        Tools.Append(item.ButtonName + "</button>");
                        break;

                    default:
                        ToolBar.Append("<button id='" + item.ButtonCode + "'");
                        ToolBar.Append(" title='" + item.ButtonName + "'");
                        ToolBar.Append(" href='#' class='layui-btn layui-btn-sm  " + GetKeyBtn(item.ButtonEvent.ToString()) + "'");
                        ToolBar.Append(" lay-event='" + item.ButtonEvent + "'>");
                        ToolBar.Append("<i class='layui-icon " + item.ButtonIcon + "'></i>");
                        ToolBar.Append(item.ButtonName + "</button>");
                        break;
                }
            }
            return new Tuple<string, string>(ToolBar.ToString(), Tools.ToString());
        }

        /// <summary>
        /// 获取按钮颜色
        /// </summary>
        /// <param name="keycode"> </param>
        /// <returns> </returns>
        private static string GetKeyBtn(string keycode)
        {
            string btn = keycode switch
            {
                "add" => "layui-btn-radius",
                "del" => "layui-btn-danger layui-btn-radius",
                "Auth" => "layui-btn-danger layui-btn-radius",
                "edit" => "layui-btn-warm layui-btn-radius",
                "Cancel" => "layui-btn-danger layui-btn-radius",
                "save" => "layui-btn-warm layui-btn-radius",
                "Logout" => "layui-btn-warm layui-btn-radius",
                "UnLogout" => "layui-btn-warm layui-btn-radius",
                _ => "layui-btn-radius",
            };
            return btn;
        }

        #endregion 动态回去当前页面按钮

        #region API 根据用户Code获取密钥

        /// <summary>
        /// 根据用户Code获取密钥
        /// </summary>
        /// <param name="UserCode"> </param>
        /// <returns> </returns>
        /// <exception cref="NotImplementedException"> </exception>
        public Task<string> GetUserSecret(string UserCode)
        {
            throw new NotImplementedException();
        }

        #endregion API 根据用户Code获取密钥

        public async Task<MessageResult<Account>> GetVersion()
        {
            var version = await _dal.Query<Account>();
            var ver = version.OrderByDescending(x => x.AccountID).First();
            MessageResult messageResult = new MessageResult();
            messageResult.data = ver;
            return MessageResult<Account>.Success(ver);
        }
    }
}