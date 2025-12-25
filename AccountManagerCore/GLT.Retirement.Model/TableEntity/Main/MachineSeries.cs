using System;
using SqlSugar;

namespace JC.Manager.Model.TableEntity
{
    /// <summary>
    /// 系列表
    /// </summary>
    [SugarTable("Test_MachineSeries")]
    public class MachineSeries
    {
        /// <summary> 
        /// 主键 
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long ID { get; set; }
        /// <summary> 
        /// 机器ID 
        /// </summary> 
        [SugarColumn(IsNullable = true, ColumnDescription = "机器ID")]
        public long? MachineID { get; set; }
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
        /// 排序 
        /// </summary> 
        [SugarColumn(IsNullable = true, ColumnDescription = "排序")]
        public string? SeriesNo { get; set; }
        /// <summary> 
        /// 状态 
        /// </summary> 
        [SugarColumn(IsNullable = true, ColumnDescription = "状态")]
        public int? State { get; set; }
        /// <summary> 
        /// 主鍵 
        /// </summary> 
        public const string FieldKey = "ID";
        /// <summary> 
        /// 排序字段 
        /// </summary> 
        public const string OrdeName = "ID DESC";
    }
}
