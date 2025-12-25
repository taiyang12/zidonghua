using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    /// <summary>
    /// 其他命令
    /// </summary>
    [SugarTable("Test_OtherCommand")]
    public class OtherCommand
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
        /// 执行的命令
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "执行的命令")]
        public string? ActName { get; set; }

        /// <summary>
        /// 校验位
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "校验位")]
        public int? CheckBit { get; set; }

        public long? MachineID { get; set; }

        /// <summary>
        /// 校验值
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "校验值")]
        public string? CheckValue { get; set; }

        /// <summary>
        /// 1 提示型 2 指令型
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "1 提示型 2 指令型")]
        public int? CommandType { get; set; }

        /// <summary>
        /// 1 是高位在前 2 低位在前
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "1 是高位在前 2 低位在前")]
        public int? HorL { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long? ID { get; set; }

        /// <summary>
        /// 图片路径
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "图片路径")]
        public string? ImgUrl { get; set; }

        /// <summary>
        /// 机器名称
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "机器名称")]
        public string? MachineName { get; set; }

        /// <summary>
        /// 命令名称
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "命令名称")]
        public string? Name { get; set; }

        /// <summary>
        /// 操作人员
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "操作人员")]
        public long? OperationBy { get; set; }

        /// <summary>
        /// 操作人员名称
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "操作人员名称")]
        public string? OperationName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "操作时间")]
        public DateTime? OperationTime { get; set; }

        /// <summary>
        /// 提示语言
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "提示语言")]
        public string? PromptMsg { get; set; }

        /// <summary>
        /// 系列号
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "系列号")]
        public string? SeriesNo { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "状态")]
        public int? State { get; set; }
    }
}