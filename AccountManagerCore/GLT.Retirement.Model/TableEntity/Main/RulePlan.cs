using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Test_RulePlan")]
    public class RulePlan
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
        /// 编码
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "编码")]
        public string? Code { get; set; }

        /// <summary>
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "名称")]
        public string? Name { get; set; }

        /// <summary>
        /// 型号
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "型号")]
        public string? SeriesNo { get; set; }

        /// <summary>
        /// 机器
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "机器")]
        public long? MachineID { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "备注")]
        public string? Remark { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "状态")]
        public int? State { get; set; } = 1;
    }
}