using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels.Main
{
    public class SyncAuthModel
    {
        public long MenuID { get; set; }
        public long BtnID { get; set; }
        public long RoleID { get; set; }
        public string FunPageRoute { get; set; }
        public string FunButtonRoute { get; set; }
    }
}
