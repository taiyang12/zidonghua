using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.IServices.AccountManager.Log;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Web.AccountManager.Filter;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class LoggerController : BaseController
    {
        #region 注入

        /// <summary>
        /// 注入日志组件
        /// </summary>
        private readonly ILogger<LoggerController> _logger;

        /// <summary>
        /// 注入接口
        /// </summary>
        private readonly ILogServices _logServices;

        /// <summary>
        /// 获取用户
        /// </summary>
        private readonly IUserInfo _userInfo;

        public LoggerController(ILogger<LoggerController> logger, ILogServices logServices, IUserInfo userInfo)
        {
            _logger = logger;
            _logServices = logServices;
            _userInfo = userInfo;
        }

        #endregion 注入

        [AuthCheck(true, "menu", "")]
        public IActionResult Index()
        {
            return View();
        }

        #region 获取日志数据

        public async Task<UIDataGrid> GetLogDataGrid([FromBody] LogSearch log)
        {
            return await _logServices.GetLogDataGrid(log);
        }

        public async Task<UIDataGrid> LogDetail(LayuiGridPager layuiGridPager, string? WorkNo, string? PlanSNCode)
        {
            return await _logServices.LogDetail(layuiGridPager.page, layuiGridPager.limit, layuiGridPager.CountNo, WorkNo, PlanSNCode);
        }

        #endregion 获取日志数据

        #region 异步写日志 但是不等待

        //改用TASK.RUN实现了

        #endregion 异步写日志 但是不等待
    }
}