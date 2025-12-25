using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_RoleMenu")]
    public class RoleMenu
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
        public long MenuID { get; set; }
        /// <summary> 
        /// 主鍵 
        /// </summary> 
        public const string FieldKey = "MenuID";
        /// <summary> 
        /// 排序字段 
        /// </summary> 
        public const string OrdeName = "MenuID DESC";
    }
}
