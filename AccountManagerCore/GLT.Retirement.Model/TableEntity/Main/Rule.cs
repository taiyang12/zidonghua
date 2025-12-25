using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Test_Rule")]
    public class Rule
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
        /// 命令ID
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "命令ID")]
        public long? Commands { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "状态")]
        public int? RuleState { get; set; }

        /// <summary>
        /// 计划ID
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "计划ID")]
        public long? TestPlanID { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long? ID { get; set; }
    }
}