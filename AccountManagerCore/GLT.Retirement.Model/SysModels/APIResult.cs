using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    /// <summary>
    /// API返回类型
    /// </summary>
    public class APIResult
    {
        public bool Succeed { get; set; }
        public string msg { get; set; }
        public int code { get; set; }
        public object data { get; set; }
        public int count { get; set; }

    }
}
