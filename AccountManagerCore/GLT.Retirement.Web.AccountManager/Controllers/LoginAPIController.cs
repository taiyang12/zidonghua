using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Test.Retirement.Common.Auth;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.IServices.AccountManager.Auth;
using Test.Retirement.Model.SysModels.API;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    /// <summary>
    /// AuthController
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class LoginAPIController : APIController
    {
        //注入接口
        private readonly IAuthServices _authServices;

        /// <summary>
        /// 注入获取用户上下文组件
        /// </summary>
        private IUserInfo _userInfo;

        private ILogger<LoginController> _logger;

        public LoginAPIController(IAuthServices authServices, ILogger<LoginController> logger)
        {
            _authServices = authServices;
            _logger = logger;
        }

        /// <summary>
        /// 登录接口
        /// </summary>
        /// <param name="loginRequest"> </param>
        /// <returns> </returns>
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            if (string.IsNullOrWhiteSpace(loginRequest.UserName) || string.IsNullOrWhiteSpace(loginRequest.Password))
            {
                return Fail("账号/密码不能为空");
            }

            //todo 开始正确的逻辑
            // 2023-08-18 支持多角色的权限混合登录 如果一个用户 分了两个角色 那么这个就获取到所有角色的权限
            var userinfo = await _authServices.ChecKLogin(loginRequest.UserName, loginRequest.Password);
            if (userinfo == null)
            {
                return Fail($"帐号或密码不匹配!");
            }

            //开始办法TOKEN
            var token = AuthHelper.GenerateToken(userinfo.Id.ToString(), userinfo.UserMobile, userinfo.Name);
            return Success(new { Token = token, userModel = userinfo });
        }
    }
}