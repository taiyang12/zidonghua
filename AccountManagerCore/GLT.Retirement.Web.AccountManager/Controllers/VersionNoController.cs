using Microsoft.AspNetCore.Mvc;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Web.AccountManager.Filter;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class VersionNoController : BaseController
    {
        #region 注入

        public readonly IVersionServices _versionServices;

        private readonly ILogger<VersionNoController> _logger;

        public VersionNoController(IVersionServices versionServices, ILogger<VersionNoController> logger)
        {
            _versionServices = versionServices;
            _logger = logger;
        }

        #endregion 注入

        [AuthCheck(true, "menu", "")]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<UIDataGrid> GetVersionData([FromBody] VersionSearch versionSearch)
        {
            return await _versionServices.GetVersionData(versionSearch);
        }

        public async Task<IActionResult> SaveVersion([FromBody] Account account)
        {
            if (string.IsNullOrWhiteSpace(account.Version))
            {
                return BadResult("版本号不能为空!");
            }

            account.AccountID = YitIdHelper.NextId();
            var i = await _versionServices.Add(account);
            return i > 0 ? Success() : BadResult("操作失败!");
        }
    }
}