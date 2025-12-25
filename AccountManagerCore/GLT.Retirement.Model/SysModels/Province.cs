using System;
using SqlSugar;

namespace Test.Retirement.Model.SysModels
{
    [SugarTable("Sys_Province")]
    public class Province
    {
        /// <summary> 
        ///  
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public string id { get; set; }
        /// <summary> 
        /// 省份名称 
        /// </summary> 
        public string name { get; set; }
        /// <summary> 
        /// 主鍵 
        /// </summary> 
        public const string FieldKey = "id";
        /// <summary> 
        /// 排序字段 
        /// </summary> 
        public const string OrdeName = "id DESC";
    }
}
