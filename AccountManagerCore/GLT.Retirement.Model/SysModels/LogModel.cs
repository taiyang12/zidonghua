using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class LogModel
    {
        public string LogContent { get; set; }

        /// <summary>
        /// 路径
        /// </summary>
        public string LogURL { get; set; }

        /// <summary>
        /// 方法名字
        /// </summary>
        public string LogMethod { get; set; }

        public string LogState { get; set; }
        public string MachineName { get; set; }

        /// <summary>
        /// 发生时间
        /// </summary>
        public DateTime LogTime { get; set; }

        public string LogCreateName { get; set; }
        public long LogID { get; set; }
    }
}