using System;
using SqlSugar;

namespace Test.Retirement.Model.SysModels
{
    [SugarTable("Sys_Street")]
    public class Street
    {
        /// <summary> 
        ///  
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public string id { get; set; }
        /// <summary> 
        /// 街道名称 
        /// </summary> 
        public string name { get; set; }
        /// <summary> 
        /// 区域id 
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
