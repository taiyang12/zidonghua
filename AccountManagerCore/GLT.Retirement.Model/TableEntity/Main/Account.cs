using System;
using SqlSugar;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_Account")]
    public class Account
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public const string FieldKey = "AccountID";

        /// <summary>
        /// 排序字段
        /// </summary>
        public const string OrdeName = "AccountID DESC";

        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long AccountID { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "版本号")]
        public string? Version { get; set; }

        /// <summary>
        /// 升级包MD5校验值
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "升级包MD5校验值")]
        public string? MD5 { get; set; }

        /// <summary>
        /// 升级说明
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "升级说明")]
        public string? Description { get; set; }

        /// <summary>
        /// 发布日期
        /// </summary>
        [SugarColumn(IsNullable = true, ColumnDescription = "发布日期")]
        public DateTime? PublishDate { get; set; }
    }
}