using System;
using SqlSugar;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_MenuButton")]
    public class MenuButton
    {
        /// <summary> 
        ///  
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long MenuID { get; set; }
        /// <summary> 
        ///  
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long ButtonID { get; set; }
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
