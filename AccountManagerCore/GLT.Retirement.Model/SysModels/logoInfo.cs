using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class logoInfo
    {
        public logoInfo()
        {
            title = "自动化测试平台";
            href = "";

            //image = "../icon/favicon.ico";
        }

        public string title { get; set; }
        public string href { get; set; }
        public string image { get; set; }
    }
}