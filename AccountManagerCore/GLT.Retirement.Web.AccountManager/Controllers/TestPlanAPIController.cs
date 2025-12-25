using Microsoft.AspNetCore.Mvc;
using Test.Retirement.IServices.AccountManager.SysManager;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    /// <summary>
    /// AuthController
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TestPlanAPIController : APIController
    {
        #region 注入

        private readonly ITestPlanServices _testPlanServices;

        private readonly ILogger<TestPlanController> _logger;

        public TestPlanAPIController(ITestPlanServices testPlanServices, ILogger<TestPlanController> logger)
        {
            _testPlanServices = testPlanServices;
            _logger = logger;
        }

        #endregion 注入

        public async Task<IActionResult> GetPrintData([FromQuery] string key)
        {
            var res = await _testPlanServices.GetPrintInfo(key);
            return Success(res);
        }
    }
}