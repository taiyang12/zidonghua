using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class MenuModel
    {
        public long UserID { get; set; }
        public long RoleID { get; set; }
        public long MenuID { get; set; }
        public string MenuURL { get; set; }
        public string FunPageRoute { get; set; }
    }
}
