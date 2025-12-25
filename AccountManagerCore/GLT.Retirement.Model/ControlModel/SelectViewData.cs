using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.ControlModel
{
    /// <summary>
    /// xm-select下拉框的实体类
    /// </summary>
    public class SelectViewData
    {
        public string name { set; get; }
        public string value { set; get; }
        public string showname { set; get; }
        public string orther { set; get; }
        public string ortherSec { set; get; }
        public bool selected { set; get; }
        public bool disabled { set; get; }
        public List<SelectViewData> children { set; get; }
    }
}
