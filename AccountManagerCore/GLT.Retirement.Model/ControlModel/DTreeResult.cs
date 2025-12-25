using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.ControlModel
{
    /// <summary>
    /// DTree返回结果
    /// </summary>
    public class DTreeResult
    {
        /// <summary>
        /// 操作结果类型
        /// </summary>
        public string nodeId { get; set; }
        /// 此页要显示的记录列表
        /// </summary>
        public string parentId { get; set; }
        public string context { get; set; }
    }
    public class StatusInfo
    {
        /// <summary>
        /// 操作结果类型
        /// </summary>
        public object code { get; set; }
        /// 此页要显示的记录列表
        /// </summary>
        public object message { get; set; }
    }
}
