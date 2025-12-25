using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    /// <summary>
    /// 命令模型
    /// </summary>
    public class CommandsSearch : PageModel
    {
        /// <summary>
        /// 命令类型
        /// </summary>
        public string? CommandType { get; set; }

        /// <summary>
        /// 主机ID
        /// </summary>
        public string? MachineID { get; set; }

        /// <summary>
        /// 型号
        /// </summary>
        public string? SeriesNo { get; set; }

        /// <summary>
        /// 命令名称
        /// </summary>
        public string? ActName { get; set; }
        /// <summary>
        /// 节点
        /// </summary>
        public string? level { get; set; }
        /// <summary>
        /// 主键
        /// </summary>
        public string? nodeId { get; set; }
    }
}