using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    public class LogSearch : PageModel
    {
        public string? PlanSNCode { get; set; }
        public string? WorkNo { get; set; }
        public string? UserName { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? PlanName { get; set; }
        public string? PlanID { get; set; }
        public string? IsOK { get; set; }
    }
}