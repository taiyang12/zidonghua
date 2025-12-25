using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    /// <summary>
    /// 计划用户对应表
    /// </summary>
    [SugarTable("Sys_UserPlan")]
    public class UserPlan
    {
        /// <summary> 
        ///  
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long PlanID { get; set; }
        /// <summary> 
        ///  
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long UserID { get; set; }
        /// <summary> 
        /// 主鍵 
        /// </summary> 
        public const string FieldKey = "UserID";
        /// <summary> 
        /// 排序字段 
        /// </summary> 
        public const string OrdeName = "UserID DESC";
    }
}
