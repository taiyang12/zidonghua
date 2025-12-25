using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class PlanLogModel
    {
        /// <summary>
        /// 结果
        /// </summary>

        public string? BackResult { get; set; }

        /// <summary>
        /// 指令
        /// </summary>

        public string? Command { get; set; }
        public string? SendTime { get; set; }

        /// <summary>
        /// 指令名称
        /// </summary>

        public string? CommandName { get; set; }

        /// <summary>
        /// 主键
        /// </summary>

        public long? ID { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>

        public int? IsOk { get; set; }

        /// <summary>
        /// 机器ID
        /// </summary>

        public long? MachineID { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>

        public long? Plan { get; set; }

        /// <summary>
        /// </summary>

        public string? PlanSNCode { get; set; }

        /// <summary>
        /// 型号
        /// </summary>

        public string? SeriesNo { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>

        public DateTime? Time { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public string? UserName { get; set; }

        public string? MachineName { get; set; }
        public string? WorkNo { get; set; }
    }
}