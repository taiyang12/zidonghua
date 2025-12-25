using JC.Manager.Model.SysModels;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class BaseController : Controller
    {
        /// <summary>
        /// 统一返回成功消息
        /// </summary>
        /// <param name="code"> 成功编码 </param>
        /// <param name="data"> 返回的数据 </param>
        /// <param name="count"> 数量 </param>
        /// <returns> </returns>
        [NonAction]
        public IActionResult Success()
        {
            return new JsonResult(new MessageResult
            {
                Succeed = true,
                msg = "操作成功",
            });
        }

        /// <summary>
        /// 统一返回成功消息
        /// </summary>
        /// <param name="code"> 成功编码 </param>
        /// <param name="data"> 返回的数据 </param>
        /// <param name="count"> 数量 </param>
        /// <returns> </returns>
        [NonAction]
        public IActionResult Success(object data)
        {
            return new JsonResult(new MessageResult
            {
                Succeed = true,
                code = 0,
                data = data,
                msg = "操作成功",
            });
        }

        /// <summary>
        /// 统一返回成功消息
        /// </summary>
        /// <param name="code"> 成功编码 </param>
        /// <param name="data"> 返回的数据 </param>
        /// <param name="count"> 数量 </param>
        /// <returns> </returns>
        [NonAction]
        public IActionResult Success(int code, object data)
        {
            return new JsonResult(new MessageResult
            {
                Succeed = true,
                code = code,
                data = data,
                msg = "操作成功",
            });
        }

        /// <summary>
        /// 统一返回成功消息
        /// </summary>
        /// <param name="code"> 成功编码 </param>
        /// <param name="data"> 返回的数据 </param>
        /// <param name="count"> 数量 </param>
        /// <returns> </returns>
        [NonAction]
        public IActionResult Success(int code, object data, int count)
        {
            return new JsonResult(new MessageResult
            {
                Succeed = true,
                code = code,
                data = data,
                msg = "操作成功",
                count = count
            });
        }

        /// <summary>
        /// 统一返回成功消息
        /// </summary>
        /// <param name="code"> 成功编码 </param>
        /// <param name="data"> 返回的数据 </param>
        /// <param name="count"> 数量 </param>
        /// <returns> </returns>
        [NonAction]
        public IActionResult Success(object data, string msg)
        {
            return new JsonResult(new MessageResult
            {
                Succeed = true,
                code = 0,
                data = data,
                msg = msg,
                count = 0
            });
        }

        /// <summary>
        /// 统一返回失败消息
        /// </summary>
        /// <param name="code"> 失败编码 </param>
        /// <param name="msg"> 消息内容 </param>
        /// <returns> </returns>
        [NonAction]
        public IActionResult BadResult(string msg = "")
        {
            return new JsonResult(new MessageResult
            {
                Succeed = false,
                msg = "操作失败, " + msg,
            });
        }

        [NonAction]
        public IActionResult BadResult(int code, string msg = "")
        {
            return new JsonResult(new MessageResult
            {
                Succeed = false,
                code = code,
                msg = "操作失败, " + msg,
            });
        }

        /// <summary>
        /// 自定义返回
        /// </summary>
        /// <returns> </returns>
        [NonAction]
        public IActionResult MessageResult(object data)
        {
            return new JsonResult(data);
        }

        [NonAction]
        public IActionResult Result(bool IsSucceed, object data = null)
        {
            return new JsonResult(new MessageResult
            {
                Succeed = IsSucceed,
                data = data,
                msg = IsSucceed ? "操作成功" : "失败",
            });
        }

        /// <summary>
        /// 成功返回重载
        /// </summary>
        /// <param name="Data"> </param>
        /// <returns> </returns>
        [NonAction]
        public IActionResult SuccessTree(object Data)
        {
            return new JsonResult(Data);
        }

        /// <summary>
        /// 获取当前登陆人
        /// </summary>
        /// <returns> </returns>
        public long GetUserId()
        {
            if (string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.Sid)))
            {
                return 0;
            }
            else
            {
                return long.Parse(User.FindFirstValue(ClaimTypes.Sid));
            }
        }

        /// <summary>
        /// 获取当前登陆人
        /// </summary>
        /// <returns> </returns>
        public long[] GetRoleId()
        {
            if (string.IsNullOrEmpty(User.FindFirstValue(ClaimTypes.Role)))
            {
                return new long[] { };
            }
            else
            {
                var roles = User.FindFirstValue(ClaimTypes.Role);
                return roles.Split(',').Select(long.Parse).ToArray();
            }
        }

        /// <summary>
        /// 根据键获取对应的cookie
        /// </summary>
        /// <param name="key"> </param>
        /// <returns> </returns>
        public string GetValue()
        {
            if (string.IsNullOrWhiteSpace(User.FindFirstValue(ClaimTypes.Name)))
            {
                return string.Empty;
            }
            return User.FindFirstValue(ClaimTypes.Name);
        }

        /// <summary>
        /// layui的DataGrid
        /// </summary>
        public class LayuiGridPager
        {
            public int page { get; set; }//当前页是第几页
            public int limit { get; set; }//总行数
            public int CountNo { get; set; } = 0;//总行数
        }
    }
}