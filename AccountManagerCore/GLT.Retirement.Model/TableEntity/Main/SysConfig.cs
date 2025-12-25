using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_SysConfig")]
    public class SysConfig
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
        public string? ConfigName { get; set; }

        /// <summary>
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "")]
        public int? ConfigStatus { get; set; }

        /// <summary>
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "")]
        public string? ConfigType { get; set; }

        /// <summary>
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "")]
        public string? ConfigValue { get; set; }

        /// <summary>
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long ID { get; set; }

        /// <summary>
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "")]
        public string? Remark { get; set; }
    }
}