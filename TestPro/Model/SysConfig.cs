using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPro.Model
{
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

        public string? ConfigName { get; set; }

        /// <summary>
        /// </summary>

        public int? ConfigStatus { get; set; }

        /// <summary>
        /// </summary>

        public string? ConfigType { get; set; }

        /// <summary>
        /// </summary>

        public string? ConfigValue { get; set; }

        /// <summary>
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// </summary>

        public string? Remark { get; set; }
    }
}