using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Test.Retirement.Model.SysModels;

namespace Test.Retirement.Web.AccountManager.Filter
{
    public class ExceptionGlobal : IExceptionFilter
    {
        private readonly IWebHostEnvironment _env;

        private readonly ILogger<ExceptionGlobal> _loggerHelper;

        /// <summary>
        /// 全局错误
        /// </summary>
        /// <param name="env"> </param>
        /// <param name="loggerHelper"> </param>
        public ExceptionGlobal(IWebHostEnvironment env, ILogger<ExceptionGlobal> loggerHelper)
        {
            _env = env;
            _loggerHelper = loggerHelper;
        }

        /// <summary>
        /// 捕捉错误
        /// </summary>
        /// <param name="context"> </param>
        public void OnException(ExceptionContext context)
        {
            var ex = context.Exception;

            // 构建错误信息对象
            var message = new APIResult
            {
                Succeed = false,
                msg = ex.Message
            };

            // 设置结果
            context.Result = new JsonResult(message);

            //进行错误日志记录
            _loggerHelper.LogError(ex.Message + WriteLog(ex.Message, context.Exception));
            context.ExceptionHandled = true;
        }

        public Task OnExceptionAsync(ExceptionContext context)
        {
            OnException(context);
            return Task.CompletedTask;
        }

        /// <summary>
        /// 自定义返回格式
        /// </summary>
        /// <param name="throwMsg"> </param>
        /// <param name="ex"> </param>
        /// <returns> </returns>
        public string WriteLog(string throwMsg, Exception ex)
        {
            return string.Format("\r\n【自定义错误】：{0} \r\n【异常类型】：{1} \r\n【异常信息】：{2} \r\n【堆栈调用】：{3}", new object[] { throwMsg,
                ex.GetType().Name, ex.Message, ex.StackTrace });
        }
    }
}