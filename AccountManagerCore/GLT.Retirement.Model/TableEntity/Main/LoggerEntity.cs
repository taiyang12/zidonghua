using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_Log")]
    public class LoggerEntity
    {
        /// <summary> 
        ///  主键
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public long LogID { get; set; }
        public long LogMacID { get; set; }
        /// <summary> 
        ///  
        /// </summary> 
        public string LogContent { get; set; }
        /// <summary>
        /// 路径
        /// </summary>
        public string LogURL { get; set; }
        /// <summary>
        /// 方法名字
        /// </summary>
        public string LogMethod { get; set; }
        /// <summary>
        /// 发生时间
        /// </summary>
        public DateTime LogTime { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public long LogCreateBy { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string LogState { get; set; }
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
