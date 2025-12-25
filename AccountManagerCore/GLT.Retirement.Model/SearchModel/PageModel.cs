using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    /// <summary>
    /// layui表格传递分页参数
    /// </summary>
    public class PageModel
    {
        /// <summary>
        /// 页
        /// </summary>
        public int page { get; set; } = 1;
        /// <summary>
        /// 每页数量
        /// </summary>
        public int limit { get; set; } = 20;
        /// <summary>
        /// 总数
        /// </summary>
        public int CountNo { get; set; } = 0;
    }
}
