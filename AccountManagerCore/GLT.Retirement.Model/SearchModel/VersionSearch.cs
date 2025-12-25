using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    /// <summary>
    /// 版本查询类
    /// </summary>
    public class VersionSearch : PageModel
    {
        /// <summary>
        /// 版本号
        /// </summary>
        public string? Version { get; set; }

        /// <summary>
        /// 版本说明
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// 发布日期范围
        /// </summary>
        public string? StartTime { get; set; }

        /// <summary>
        /// 发布日期范围
        /// </summary>
        public string? EndTime { get; set; }
    }
}