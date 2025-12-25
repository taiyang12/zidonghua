using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    /// <summary>
    /// 其他机型
    /// </summary>
    [SugarTable("Test_OtherMachine")]
    public class OtherMachine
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
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "")]
        public string? BaseAct { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long ID { get; set; }

        /// <summary>
        /// 机器批次
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "机器批次")]
        public string? MachineBatch { get; set; }

        /// <summary>
        /// 机器SN码
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "机器SN码")]
        public string? MachineCode { get; set; }

        /// <summary>
        /// 机器端口
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "机器端口")]
        public long? MachinePort { get; set; }

        /// <summary>
        /// 机器名称
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "机器名称")]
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
        /// 节点ID
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "节点ID")]
        public string? ParentID { get; set; }

        /// <summary>
        /// 拼音码
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "拼音码")]
        public string? PYM { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "排序")]
        public int? Sort { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "状态")]
        public int? State { get; set; }
    }
}