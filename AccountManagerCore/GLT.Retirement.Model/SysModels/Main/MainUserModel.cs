using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels.Main
{
    public class MainUserModel
    {
        // u.UserID,
        //            u.UserCode,
        //            u.UserMobile,
        //            u.UserName,
        //            u.UserGender,
        //            u.UserState,
        //            u.UserIDCard,
        //            u.UserAddress,
        //            u.UserMail,
        //            RoleNames = r.RoleName,
        //            u.UserDeptID
        public long UserID { get; set; }
        public string UserCode { get; set; }
        public string UserName { get; set; }
        public string UserGender { get; set; }
        public string UserMobile { get; set; }
        public int UserState { get; set; }
        public string UserIDCard { get; set; }
        public string UserAddress { get; set; }
        public string UserMail { get; set; }
        public string RoleName { get; set; }
        public string UserDeptID { get; set; }
    }
}
