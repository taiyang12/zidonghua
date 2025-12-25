using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    public class UserSearch : PageModel
    {
        public string? UserCode { get; set; }
        public string? UserMobile { get; set; }
        public string? UserName { get; set; }
    }
}