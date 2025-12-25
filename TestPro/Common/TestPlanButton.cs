using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPro.Common
{
    public class TestPlanButton : Button
    {
        /// <summary>
        /// 提示/指令
        /// </summary>
        public int? CommandType { get; set; }

        public int? CommandDesc { get; set; }
        public long? CommandKey { get; set; }
        public string? CommandImg { get; set; }
        public string? commandtext { get; set; }
        public int? CommandTime { get; set; }
    }
}