using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.IServices.AccountManager.Auth;
using Test.Retirement.Web.AccountManager.Filter;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    [AuthCheck(false, "", "")]
    public class LoginController : BaseController
    {
        //注入接口
        private readonly IAuthServices _authServices;

        /// <summary>
        /// 注入获取用户上下文组件
        /// </summary>
        private IUserInfo _userInfo;

        private ILogger<LoginController> _logger;

        public LoginController(IAuthServices authServices, ILogger<LoginController> logger)
        {
            _authServices = authServices;
            _logger = logger;
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="name"> </param>
        /// <param name="pwd"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> Check([FromForm] string name, string pwd)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(pwd))
            {
                return BadResult("账号/密码不能为空");
            }

            //todo 开始正确的逻辑
            // 2023-08-18 支持多角色的权限混合登录 如果一个用户 分了两个角色 那么这个就获取到所有角色的权限
            var userinfo = await _authServices.ChecKLogin(name, pwd);
            if (userinfo == null)
            {
                return BadResult($"帐号或密码不匹配!");
            }

            //因为ClaimTypes 不支持[] 所以需要转换成字符串数组进行处理
            string[] strNums = Array.ConvertAll(userinfo.RoleID, x => x.ToString());
            string result = string.Join(",", strNums);

            //返回了
            SaveUserCookie(userinfo.Id.ToString(), userinfo.Name, result, userinfo.UserMobile);
            return Success();
        }

        /// <summary>
        /// 返回登录页面
        /// </summary>
        /// <returns> </returns>
        public IActionResult Index()
        {
            if (_userInfo.IsNotNull())
            {
                return RedirectToAction("Home", "Index");
            }
            else
            {
                return View();
            }
        }

        /// <summary>
        /// ASP.NET CORE Cookie 保存身份信息
        /// </summary>
        private void SaveUserCookie(string UID, string Name, string RoleID, string MobilePhone)
        {
            //创建 Claim 对象将用户信息存储在 Claim 类型的字符串键值对中，
            //将 Claim 对象传入 ClaimsIdentity 中，用来构造一个 ClaimsIdentity 对象
            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            identity.AddClaim(new Claim(ClaimTypes.Sid, UID));
            identity.AddClaim(new Claim(ClaimTypes.Name, Name));
            identity.AddClaim(new Claim(ClaimTypes.Role, RoleID));
            identity.AddClaim(new Claim(ClaimTypes.MobilePhone, MobilePhone));

            //调用 HttpContext.SignInAsync 方法，传入上面创建的 ClaimsPrincipal 对象，完成用户登录
            //HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new AuthenticationProperties { ExpiresUtc = DateTime.UtcNow.AddHours(6) });

            //可以使用 HttpContext.SignInAsync 方法的重载来定义持久化 cookie 存储用户认证信息，如下定义了用户登录 60 分钟内cookie 都会保留在客户端计算机硬盘上
            //即使关闭浏览器，60 分钟内再次访问仍然是处于登录状态，除非调用 Logout 方法注销登录
            //注意 AllowRefresh 属性，如果 AllowRefresh 为 true， 表示如果用户登录超过 50% 的 ExpiresUtc 时间间隔内又访问了站点，就延长用户的登录时间（其实就是延长 cookie 客户端计算机硬盘的保留时间）。
            //如下，设置 ExpiresUtc 属性为 60分钟后，那么当用户登录在大于 30 分钟且小于 60 分钟内访问了站点，那么就将用户登录状态再延长到当前时间后的 60 分钟。但用户在登录后 30 分钟内访问站点是不会延长登录时间的。
            //因为 ASP.NET Core 有个硬核要求，就是用户在超过 50% 的 ExpiresUtc 时间间隔内又访问了站点，才延长用户的登录时间。
            //如果 AllowRefresh 为 false，表示用户登陆后 60 分钟内不管有没有访问站点，只要 60 分钟到了，立马就处于非登录状态（不延长 cookie 在客户端计算机硬盘上的保留时间，60 分钟到了，客户端计算机自动删除 cookie）

            //调用 HttpContext.SignInAsync 方法，传入上面创建的 ClaimsPrincipal 对象，完成用户登录
            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new AuthenticationProperties
            {
                //获取或设置身份验证会话是否跨多个持久化要求
                IsPersistent = false,
                ExpiresUtc = null,

                //AllowRefresh = true,
                //跳转页面
                //RedirectUri = "/Home/index"
            });

            //如果当前 Http 请求本来登录了用户 A，现在调用 HttpContext.SignInAsync 方法登录用户 B，那么相当于注销用户 A，登录用户 B
        }
    }
}