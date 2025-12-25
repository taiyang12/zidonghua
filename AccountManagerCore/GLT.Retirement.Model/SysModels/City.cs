using System;
using SqlSugar;

namespace Test.Retirement.Model.SysModels
{
    [SugarTable("Sys_City")]
    public class City
    {
        /// <summary> 
        ///  
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public string id { get; set; }
        /// <summary> 
        /// 城市名称 
        /// </summary> 
        public string name { get; set; }
        /// <summary> 
        /// 省份id 
        /// </summary> 
        public string pid { get; set; }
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
