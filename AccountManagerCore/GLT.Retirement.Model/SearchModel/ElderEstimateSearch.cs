using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    /// <summary>
    /// 长者能力评估&档案信息搜索条件查询
    /// 2023.12.06
    /// 施贵阳
    /// </summary>
    public class ElderEstimateSearch:PageModel
    {
        /// <summary>
        /// 长者姓名
        /// </summary>
        public string? name { get; set; }
        /// <summary>
        /// 评估性质类型
        /// </summary>
        public string? type { get; set; }
        /// <summary>
        /// 评估性质状态
        /// </summary>
        public string? state { get; set; }
        /// <summary>
        /// 评估日期-开始时间
        /// </summary>
        public string? startTime { get; set; }
        /// <summary>
        /// 评估日期-结束时间
        /// </summary>
        public string? endTime { get; set; }
        /// <summary>
        /// 评估结果
        /// </summary>
        public string? result { get; set; }
        public string? ElderID { get; set; }
        /// <summary>
        /// 证件号码
        /// </summary>
        public string? IDCard { get; set; }

        /// <summary>
        /// 入住开始日期
        /// </summary>
        public string? CheckInStartTime { get; set; }

        /// <summary>
        /// 入住结束日期
        /// </summary>
        public string? CheckInEndTime { get; set; }

        /// <summary>
        /// 退住开始日期
        /// </summary>
        public string? RetreatStartTime { get; set; }

        /// <summary>
        /// 退住结束日期
        /// </summary>
        public string? RetreatEndTime { get; set; }

        /// <summary>
        /// 护理等级
        /// </summary>
        public long? CareLevel { get; set; }

        /// <summary>
        /// 床位号
        /// </summary>
        public string? BedNumber { get; set; }
    }
}
