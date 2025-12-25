using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class ApiRequest
    {
        public bool Succeed { get; set; }
        public string msg { get; set; }
        public int code { get; set; }
        public object data { get; set; }
        public int count { get; set; }
    }
}