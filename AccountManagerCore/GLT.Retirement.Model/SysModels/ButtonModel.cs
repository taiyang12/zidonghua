using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class ButtonModel
    {
        public long ButtonID { get; set; }
        public long UserID { get; set; }
        public long RoleID { get; set; }
        public long MenuID { get; set; }
        public string ButtonCode { get; set; }
        public string ButtonName { get; set; }
        public string ButtonEvent { get; set; }
        public string ButtonIcon { get; set; }
        public int ButtonState { get; set; }
        public int ButtonType { get; set; }
        public string MenuLink { get; set; }
        public string FunPageRoute { get; set; }
        public string FunButtonRoute { get; set; }
    }
}
