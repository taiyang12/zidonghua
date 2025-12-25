using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_AllUser")]
    public class AllUser
    {
        /// <summary> 
        /// 用户主键 
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long UserID { get; set; }
        /// <summary> 
        ///  
        /// </summary> 
        public string UserName { get; set; }
        /// <summary> 
        /// 租户ID 
        /// </summary> 
        public long TenantID { get; set; }
        /// <summary> 
        /// MD5之后的值 
        /// </summary> 
        public string pwd { get; set; }
        public string LtdName { get; set; }
        public string LoginName { get; set; }
        /// <summary> 
        /// 用户角色 
        /// </summary> 
        public string RoleID { get; set; }
        /// <summary> 
        /// 用户手机号 
        /// </summary> 
        public string Mobile { get; set; }
        /// <summary> 
        /// 用户角色名称 
        /// </summary> 
        public string RoleName { get; set; }
        /// <summary> 
        /// 用户部门 
        /// </summary> 
        public string DeptID { get; set; }
        /// <summary> 
        /// 用户数据库字符串ID 
        /// </summary>
        public string DBID { get; set; }
        /// <summary> 
        /// 用户开始有效期 
        /// </summary> 
        [SugarColumn(IsOnlyIgnoreUpdate = true)]
        public string StartTime { get; set; }
        /// <summary> 
        /// 用户有效期结束 
        /// </summary> 

        public string EndTime { get; set; }
        /// <summary> 
        /// 用户编码 
        /// </summary> 
        [SugarColumn(IsOnlyIgnoreUpdate = true)]
        public string Code { get; set; }
        /// <summary> 
        /// 主鍵 
        /// </summary> 
        public const string FieldKey = "";
        /// <summary> 
        /// 排序字段 
        /// </summary> 
        public const string OrdeName = "";
    }
}
