using Test.Retirement.Common;
using Test.Retirement.Common.Auth;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Extensions.RedisEx;

/*
 *  用户登录成功之后获取信息,使用此类放入缓存
 */

namespace Test.Retirement.Extensions.Operator
{
    public class OperatorProvider
    {
        /// <summary>
        /// 项目标记
        /// </summary>
        private static string ProjectPrefix = GlobalContext.SystemConfig.ProjectPrefix;

        /// <summary>
        /// 秘钥
        /// </summary>
        private string LoginUserToken = ProjectPrefix + "_ToKen_";

        /// <summary>
        /// 标记登录
        /// </summary>
        private string LoginUserMarkKey = ProjectPrefix + "_Mark_";

        /// <summary>
        /// 缓存
        /// </summary>
        private string cacheKeyOperator = ProjectPrefix + "_operator_";// +登录者信息

        /// <summary>
        /// 返回静态的实例
        /// </summary>
        public static OperatorProvider Provider
        {
            get { return new OperatorProvider(); }
        }

        /// <summary>
        /// 加入缓存,处理用户登录用例
        /// </summary>
        /// <param name="operUserModel"></param>
        /// <returns></returns>
        public async Task<string> AddLoginUser(OperUserModel operUserModel, string LoginMark)
        {
            await Task.Run(() =>
            {
                //创建全局唯一的标记 用于登录
                string token = Guid.NewGuid().ToString();
                //利用LoginMark控制登录方式是
                if (string.IsNullOrWhiteSpace(LoginMark))
                {
                    //说明是PC端登录 使用的MVC模式
                    //加入缓存 采用hash
                    RedisCli.HashSet(LoginUserMarkKey + operUserModel.UserID.ToString(), operUserModel.UserID.ToString() + "_CurrentUser", operUserModel, RedisFolderEnum.YunYingCache, RedisDBEnum.One);
                }
                else
                {
                    //说明是通过API进来的,有TOKEN
                    //有Token的时候 需要把
                    //先查询一次 有没有写入如果多次登录不能写多次
                    var Ishave = RedisCli.KeyExists(LoginUserToken + operUserModel.UserMobile, RedisFolderEnum.SaaSUserToken, RedisDBEnum.Two);
                    if (Ishave)
                    {
                        RedisCli.KeyDelete(LoginUserToken + operUserModel.UserMobile, RedisFolderEnum.SaaSUserToken, RedisDBEnum.Two);
                    }
                    RedisCli.StringSet(LoginUserToken + operUserModel.UserMobile, operUserModel, 600, RedisFolderEnum.SaaSUserToken, RedisDBEnum.Two);
                }
            });
            return "";
        }

        /// <summary>
        /// 获取浏览器设配号
        /// </summary>
        /// <returns></returns>
        public string GetMark()
        {
            string cookieMark = GetProvider(LoginUserMarkKey, out string isweb);
            if (string.IsNullOrEmpty(cookieMark))
            {
                cookieMark = Guid.NewGuid().ToString();
            }
            return cookieMark;
        }

        /// <summary>
        /// 获取当前登录对象
        /// </summary>
        /// <returns></returns>
        public OperUserModel GetCurrent()
        {
            OperUserModel operUserModel = new OperUserModel();
            try
            {
                string Mark = GetProvider(LoginUserMarkKey, out string Isweb);
                if (Isweb == "api")
                {
                    //获取到TOKEN之后开始解密
                    string GLTCode = GlobalContext.HttpContext.Request.Headers["GLT_Code"].ParseToString();
                    var phone = AuthHelper.CheckTOKEN(Mark, GLTCode);
                    operUserModel = RedisCli.StringGet<OperUserModel>("GLT_ToKen_" + phone, RedisFolderEnum.SaaSUserToken, RedisDBEnum.Two);
                }
                if (Isweb == "web")
                {
                    if (!string.IsNullOrWhiteSpace(Mark))
                        operUserModel = RedisCli.HashGet<OperUserModel>(Mark, CommonTools.Id.ToString() + "_CurrentUser", RedisFolderEnum.YunYingCache, RedisDBEnum.One);
                }
            }
            catch
            {
                operUserModel = null;
            }
            return operUserModel;
        }

        /// <summary>
        /// 获取当前登陆人唯一标识
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string GetProvider(string key, out string Isweb)
        {
            string TOKEN = GetToken();
            Isweb = "";
            if (!string.IsNullOrWhiteSpace(TOKEN))
            {
                Isweb = "api";
                return TOKEN;
            }
            //获取当天登陆人唯一标识 获取之后去缓存找这个标识 根据标识获取当前登陆人的配置
            var UserID = CommonTools.Id;
            if (!string.IsNullOrWhiteSpace(UserID.ToString()))
            {
                Isweb = "web";
                return key + UserID.ToString();
            }
            return "";
        }

        /// <summary>
        /// 获取TOKEN
        /// </summary>
        /// <returns></returns>
        public string GetToken()
        {
            try
            {
                if (GlobalContext.HttpContext == null)
                {
                    return null;
                }
                //查请求头
                string token = GlobalContext.HttpContext.Request.Headers[GlobalContext.SystemConfig.TokenName].ParseToString();
                if (!string.IsNullOrEmpty(token)) return token;

                //查参数
                token = GlobalContext.HttpContext.Request.Query[GlobalContext.SystemConfig.TokenName];
                if (!string.IsNullOrEmpty(token)) return token;

                //查cookies
                string cookie = GlobalContext.HttpContext.Request.Cookies[GlobalContext.SystemConfig.TokenName];
                return cookie == null ? string.Empty : cookie;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
		/// 清空当前登录信息
		/// </summary>
		/// <param name="apitoken">apitoken</param>
		/// <param name="facilityMark">设备类型</param>
		public async Task EmptyCurrent()
        {
            try
            {
                ///API登录的时候
                string token = GetProvider(LoginUserToken, out string Isweb);
                //PC端登录的时候
                string loginMark = GetProvider(LoginUserMarkKey, out string IsPC);
                //开始清空
                await EmptyCurrent(token, loginMark);
                RemoveProvider(LoginUserMarkKey.Trim());
                RemoveProvider(LoginUserToken.Trim());
            }
            catch (Exception)
            {
            }
        }

        public void RemoveProvider(string key)
        {
            CommonTools.RemoveCookie(key);
        }

        /// <summary>
        /// 清空当前登录信息
        /// </summary>
        /// <param name="token">登录票据</param>
        /// <param name="facilityMark">登录设备</param>
        /// <param name="loginMark">登录设备标识</param>
        public async Task EmptyCurrent(string token, string loginMark)
        {
            try
            {
                //先获取一下缓存
                //处理缓存
                if (string.IsNullOrWhiteSpace(token))
                {
                    //说明是API登录的
                }
                else
                {
                    OperUserModel operUserModel = RedisCli.HashGet<OperUserModel>(loginMark, CommonTools.Id.ToString() + "_CurrentUser", RedisFolderEnum.PingTaiCache, RedisDBEnum.Two);
                    //说明的PC端登录的删除缓存即可
                    if (operUserModel != null)
                    {
                        RedisCli.HashDelete(loginMark, CommonTools.Id.ToString() + "_CurrentUser", RedisFolderEnum.PingTaiCache, RedisDBEnum.Two);
                    }
                }
            }
            catch (Exception)
            {
            }
        }
    }
}