using Microsoft.AspNetCore.Mvc;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class SelectControlController : BaseController
    {
        private readonly IControlServices _controlServices;

        public SelectControlController(IControlServices controlServices)
        {
            _controlServices = controlServices;
        }

        #region 视图

        public IActionResult SelectUser()
        {
            return View();
        }

        public IActionResult SelectCmd()
        {
            return View();
        }

        #endregion 视图

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="custSearch"> </param>
        /// <returns> </returns>
        [HttpPost]
        public async Task<UIDataGrid> GetUser([FromBody] UserSearch userSearch)
        {
            return await _controlServices.GetUser(userSearch);
        }

        public async Task<UIDataGrid> GetOtherCmd([FromBody] CommandsSearch userSearch)
        {
            return await _controlServices.GetOtherCmd(userSearch);
        }
    }
}