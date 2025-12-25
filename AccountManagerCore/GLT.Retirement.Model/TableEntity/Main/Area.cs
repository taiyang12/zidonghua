using System;
using SqlSugar;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Fun_Area")]
    public class Area
    {
        /// <summary> 
        /// 主键 
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long ID { get; set; }
        /// <summary> 
        ///  地区名称
        /// </summary> 
        public string AreaName { get; set; }
        /// <summary> 
        ///  区域描述
        /// </summary> 
        public string AreaDesc { get; set; }
        /// <summary> 
        ///  
        /// </summary> 
        public string ParentId { get; set; }
        /// <summary> 
        ///  下级地区
        /// </summary> 
        public string AreaPath { get; set; }
        /// <summary> 
        ///  地位
        /// </summary> 
        public int? status { get; set; }
        /// <summary> 
        ///  Delete
        /// </summary> 
        public int? IsDelete { get; set; }
        /// <summary> 
        ///  黑色
        /// </summary> 
        public int? Sort { get; set; }
      
    
    }
}
