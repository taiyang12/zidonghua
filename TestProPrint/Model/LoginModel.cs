using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProPrint.Model
{
    public class LoginModel
    {
        public string Token { get; set; }
        public UserModel userModel { get; set; }
    }

    public class UserModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string UserCode { get; set; }
        public long[] RoleID { get; set; }
        public string RoleName { get; set; }
        public string UserMobile { get; set; }
        public long? DBID { get; set; }
        public long? RoleScope { get; set; }
        public string PWD { get; set; }
    }
}