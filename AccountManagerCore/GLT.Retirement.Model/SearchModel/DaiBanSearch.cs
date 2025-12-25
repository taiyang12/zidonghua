using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    /// <summary>
    /// 入住管理查询类
    /// </summary>
    public class DaiBanSearch : PageModel
    {
        /// <summary>
        /// 业务类型
        /// </summary>
        public string? DataName { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }



        /// <summary>
        /// 审批状态
        /// </summary>
        public int? State { get; set; }

    }
}
