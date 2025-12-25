using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    /// <summary>
    /// 测试计划
    /// </summary>
    public class TestPlanSearch : PageModel
    {
        public string? Name { get; set; }

        /// <summary>
        /// 主机ID
        /// </summary>
        public string? MachineID { get; set; }

        /// <summary>
        /// 型号
        /// </summary>
        public string? SeriesNo { get; set; }
    }
}