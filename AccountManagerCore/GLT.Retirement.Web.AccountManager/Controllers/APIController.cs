using JC.Manager.Model.SysModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class APIController : ControllerBase
    {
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

        [NonAction]
        public IActionResult Fail(string msg = "")
        {
            return new JsonResult(new MessageResult
            {
                Succeed = false,
                code = -999,
                msg = "操作失败, " + msg,
            });
        }

        [NonAction]
        public IActionResult Fail(int code, string msg = "")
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
    }
}