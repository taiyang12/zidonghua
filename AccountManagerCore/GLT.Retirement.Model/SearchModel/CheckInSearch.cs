using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    /// <summary>
    /// 入住管理查询类
    /// </summary>
    public class CheckInSearch : PageModel
    {
        /// <summary>
        /// 入住类型(入住1,试住2)
        /// </summary>
        public int? CheckInType { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public int? AuditType { get; set; }

        /// <summary>
        /// 长者姓名
        /// </summary>
        public string? OldPersonName { get; set; }

        /// <summary>
        /// 证件号码
        /// </summary>
        public string? CardNo { get; set; }

        /// <summary>
        /// 护理等级
        /// </summary>
        public int? NursingLevel { get; set; }

        /// <summary>
        /// 床位号
        /// </summary>
        public int? BedNo { get; set; }

        /// <summary>
        /// 入住日期开始
        /// </summary>
        public string? ChecKInDateStart { get; set; }
        /// <summary>
        /// 入住日期结束
        /// </summary>
        public string? ChecKInDateEnd { get; set; }

        /// <summary>
        /// 退住开始
        /// </summary>
        public string? LeaveDateStart { get; set; }
        /// <summary>
        /// 退住结束
        /// </summary>
        public string? LeaveDateEnd { get; set; }
        public string? ShenPiZhuangTai { get; set; }
        public string? CheckinType { get; set; }
        public string? ShangChuanID { get; set; }
    }
}
