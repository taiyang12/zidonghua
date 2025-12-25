using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.IServices.AccountManager.Auth;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.TableEntity.Main;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CommandController : APIController
    {
        //注入接口
        private readonly ICommandServices _commandServices;

        private readonly ITestPlanServices _testPlanServices;

        /// <summary>
        /// 注入获取用户上下文组件
        /// </summary>
        private IUserInfo _userInfo;

        private ILogger<CommandController> _logger;

        public CommandController(ICommandServices commandServices, ITestPlanServices testPlanServices, ILogger<CommandController> logger)
        {
            _commandServices = commandServices;
            _logger = logger;
            _testPlanServices = testPlanServices;
        }

        [HttpPost]
        public async Task<IActionResult> GetConfigInfo()
        {
            var data = await _commandServices.GetSysConfigs();
            return Success(data);
        }

        [HttpPost]
        public async Task<IActionResult> GetPlan([FromQuery] long PlanId)
        {
            var data = await _testPlanServices.GetPlan(PlanId);
            return Success(data);
        }

        [HttpPost]
        public async Task<IActionResult> GetPlanList([FromQuery] long Id)
        {
            var data = await _testPlanServices.GetPlanList(Id);
            return Success(data);
        }

        [HttpPost]
        public async Task<IActionResult> GetMachineVersion([FromQuery] long MacID)
        {
            var data = await _testPlanServices.GetMachineVersion(MacID);
            return Success(data);
        }

        [HttpPost]
        public IActionResult WriteLog([FromBody] PlanLog log)
        {
            _commandServices.WriteLog(log);
            return Success("");
        }
    }
}