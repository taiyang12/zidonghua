using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Test.Retirement.Common;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.Extensions.Cache;
using Test.Retirement.IServices.AccountManager.Auth;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.SysModels;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class HomeController : BaseController
    {
        /// <summary>
        /// 注入日志组件
        /// </summary>
        private readonly ILogger<HomeController> _logger;

        /// <summary>
        /// 注入获取用户上下文组件
        /// </summary>
        private readonly IUserInfo _userInfo;

        /// <summary>
        /// 获取
        /// </summary>
        private readonly IAuthServices _authServices;

        /// <summary>
        /// 缓存接口
        /// </summary>
        private readonly ICache _cache;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logger"> </param>
        /// <param name="userInfo"> </param>
        public HomeController(ILogger<HomeController> logger, IUserInfo userInfo, IAuthServices authServices, ICache cache)
        {
            _logger = logger;
            _userInfo = userInfo;
            _authServices = authServices;
            _cache = cache;
        }

        /// <summary>
        /// 主页
        /// </summary>
        /// <returns> </returns>
        public IActionResult Index()
        {
            if (_userInfo.Id == 0)
            {
                return RedirectToAction("Index", "login");
            }
            else
            {
                ViewBag.UserName = _userInfo.Name;
                return View();
            }
        }

        /// <summary>
        /// 获取菜单与表体
        /// </summary>
        /// <returns> </returns>
        public async Task<IActionResult> InfoDataJson()
        {
            InitInfo init = new InitInfo
            {
                logoInfo = new logoInfo(),
                systemInfo = new SystemInfo(),
                menuInfo = JsonConvert.DeserializeObject(await GetMenu(_userInfo.Id))
            };
            return new JsonResult(init);
        }

        /// <summary>
        /// 获取菜单(缓存)
        /// </summary>
        /// <param name="sid"> </param>
        /// <returns> </returns>
        public async Task<string> GetMenu(long sid)
        {
            return await _authServices.GetMenu(sid);
        }

        #region 清理缓存接口

        public IActionResult ClearAll()
        {
            string Per = GlobalContext.SystemConfig.CacheName;

            //清理缓存
            _cache.Remove(Per + _userInfo.Id.ToString() + CacheTypeEnum._MenuCache.ToString());
            _cache.Remove(Per + _userInfo.Id.ToString() + CacheTypeEnum._ButtonAuthCache.ToString());
            _cache.Remove(Per + _userInfo.Id.ToString() + CacheTypeEnum._MenuAuthCache.ToString());
            _cache.Remove(Per + _userInfo.Id.ToString() + CacheTypeEnum._MenuListCache.ToString());
            _cache.Remove("CommandTreeData");
            return Success(new { code = "1" });
        }

        #endregion 清理缓存接口

        #region 退出登录

        /// <summary>
        /// 退出
        /// </summary>
        [HttpPost]
        public async void LoginOut()
        {
            ClearAll();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        #endregion 退出登录
    }
}