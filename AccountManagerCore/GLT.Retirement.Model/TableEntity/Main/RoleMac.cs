using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_RoleMac")]
    public class RoleMac
    {
        /// <summary>
        ///
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long RoleID { get; set; }

        /// <summary>
        ///
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long MacID { get; set; }

        /// <summary>
        /// 主鍵
        /// </summary>
        public const string FieldKey = "MacID";

        /// <summary>
        /// 排序字段
        /// </summary>
        public const string OrdeName = "MacID DESC";
    }
}