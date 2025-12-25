using SqlSugar;

namespace Test.Retirement.Model.TableEntity
{
    public class BasicTableModel
    {
        /// <summary>
        /// 操作人
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "分类")]
        public long? OperationBy { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "分类")]
        public string? OperationName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "分类")]
        public DateTime? OperationTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 机构
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "分类")]
        public long Store { get; set; }
    }
}