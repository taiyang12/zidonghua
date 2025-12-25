using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Web.AccountManager.Filter;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class TestPlanController : BaseController
    {
        #region 注入

        private readonly ITestPlanServices _testPlanServices;

        private readonly ILogger<TestPlanController> _logger;

        public TestPlanController(ITestPlanServices testPlanServices, ILogger<TestPlanController> logger)
        {
            _testPlanServices = testPlanServices;
            _logger = logger;
        }

        #endregion 注入

        #region 视图

        [AuthCheck(true, "menu", "")]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AllotPlanUser()
        {
            return View();
        }

        public IActionResult Look()
        {
            return View();
        }

        public IActionResult Form()
        {
            return View();
        }

        #endregion 视图

        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="commandsSearch"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetPlanData([FromBody] TestPlanSearch testPlanSearch)
        {
            return await _testPlanServices.GetPlanData(testPlanSearch);
        }

        public async Task<IActionResult> SavePlan([FromBody] ActivePlan activePlan)
        {
            if (string.IsNullOrWhiteSpace(activePlan.Name))
            {
                return BadResult("请输入计划名称");
            }
            if (activePlan.commands.Count < 0)
            {
                return BadResult("请选择指令");
            }
            var da = await _testPlanServices.SavePlan(activePlan);

            //实体参数
            return da.Succeed ? Success() : BadResult();
        }

        public async Task<IActionResult> EditPlan([FromBody] ActivePlan activePlan)
        {
            if (string.IsNullOrWhiteSpace(activePlan.Name))
            {
                return BadResult("请输入计划名称");
            }
            if (activePlan.commands.Count < 0)
            {
                return BadResult("请选择指令");
            }
            var da = await _testPlanServices.EditPlan(activePlan);

            //实体参数
            return da.Succeed ? Success() : BadResult();
        }

        public async Task<IActionResult> Dels([FromQuery] string Key)
        {
            var data = await _testPlanServices.DelByCond<RulePlan>(x => x.ID == Key.ToLong());
            return data ? Success() : BadResult();
        }

        public async Task<IActionResult> GetUserPlan([FromQuery] string Key)
        {
            var Userplan = await _testPlanServices.Query<UserPlan>(it => it.PlanID == Key.ToLong());
            var arr = (from item in Userplan
                       select item.UserID).ToArray();
            return Success(arr);
        }

        /// <summary>
        /// 分配用户
        /// </summary>
        /// <param name="keyValuePairs"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> AllotPlanRole([FromBody] JObject keyValuePairs)
        {
            //开始解析参数 Role是角色ID RoleUser是角色用户
            if (keyValuePairs == null)
            {
                return BadResult("参数不正确");
            }

            //判断参数
            if (string.IsNullOrWhiteSpace(keyValuePairs["Plan"]?.ToString()))
            {
                return BadResult("请选择菜单进行分配按钮");
            }
            if (string.IsNullOrWhiteSpace(keyValuePairs["PlanUser"]?.ToString()))
            {
                return BadResult("请分配按钮");
            }

            //获取角色ID
            var Role = keyValuePairs["Plan"]?.ToLong();

            //获取用户
            var RoleUser = keyValuePairs["PlanUser"]?.ToString();

            //开始组织参数
            ArrayList ary = new ArrayList();

            //转换传递的字符串long数组
            if (RoleUser != "0")
            {
                JArray JArrayMX = JsonConvert.DeserializeObject<JArray>(RoleUser);//这个是所选按钮明细
                for (int i = 0; i < JArrayMX.Count; i++)
                {
                    ary.Add(JArrayMX[i].ToLong());
                }
            }
            long[] result = (long[])ary.ToArray(typeof(long));
            var res = await _testPlanServices.AllotPlanUser(Role.Value, result);

            return res.Succeed ? Success() : BadResult();
        }

        public async Task<IActionResult> GetPlan([FromQuery] string key)
        {
            var res = await _testPlanServices.GetPlan(key.ToLong());
            return Success(res);
        }
    }
}