using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Test_PlanLog")]
    public class PlanLog
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public const string FieldKey = "ID";

        /// <summary>
        /// 排序字段
        /// </summary>
        public const string OrdeName = "ID DESC";

        /// <summary>
        /// 结果
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "结果")]
        public string? BackResult { get; set; }

        /// <summary>
        /// 指令
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "指令")]
        public string? Command { get; set; }

        /// <summary>
        /// 指令名称
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "指令名称")]
        public string? CommandName { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long ID { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "日志类型")]
        public int? IsOk { get; set; }

        /// <summary>
        /// 机器ID
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "机器ID")]
        public long? MachineID { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "计划ID")]
        public long? Plan { get; set; }

        /// <summary>
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "")]
        public string? PlanSNCode { get; set; }

        /// <summary>
        /// 型号
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "型号")]
        public string? SeriesNo { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "用户姓名")]
        public string? UserName { get; set; }

        /// <summary>
        /// 用户账号
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "用户账号")]
        public string? UserCode { get; set; }

        /// <summary>
        /// 工单号
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "工单号")]
        public string? WorkNo { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "日志类型")]
        public DateTime? Time { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "用户ID")]
        public long? UserID { get; set; }

        /// <summary>
        /// 命令排序
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "命令排序")]
        public int? CommandSort { get; set; }

        /// <summary>
        /// 串口号
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "串口号")]
        public string? Comstr { get; set; }

        /// <summary>
        /// 波特率
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "波特率")]
        public string? Botestr { get; set; }

        /// <summary>
        /// 机器版本
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "命令排序")]
        public string? MacVersion { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "发送时间")]
        public string? SendTime { get; set; }

        /// <summary>
        /// 校验值
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "校验值")]
        public string? CheckValue { get; set; }

        /// <summary>
        /// 返回值
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "返回值")]
        public string? BackValue { get; set; }

        /// <summary>
        /// 校验位
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "校验位")]
        public string? CheckBit { get; set; }

        /// <summary>
        /// 测试方案名称
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "测试方案名称")]
        public string? PlanName { get; set; }
    }
}