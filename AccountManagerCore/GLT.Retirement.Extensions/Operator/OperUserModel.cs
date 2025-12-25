using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Extensions.Operator
{
    /*
     * 逻辑是这样的:
     * 当用户登录的时候
     */


    /// <summary>
    /// 统一用户操作类
    /// </summary>
    public class OperUserModel
    {
        /// <summary>
        /// 当前登陆人ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 用户编码
        /// </summary>
        public string UserCode { get; set; }
        /// <summary>
        /// 有效期开始
        /// </summary>
        public DateTime? StartDate { get; set; }
        /// <summary>
        /// 有效期结束
        /// </summary>
        public DateTime? EndDate { get; set; }
        /// <summary>
        /// 切换数据库
        /// </summary>
        public long DbNumber { get; set; }
        /// <summary>
        /// 部门编码
        /// </summary>
        public long DeptId { get; set; }
        /// <summary>
        /// 角色ID
        /// </summary>
        public string RoleID { get; set; }
        /// <summary>
        /// 登录标记
        /// </summary>
        public string LoginMark { get; set; }
        public string CacheName { get; set; }
        public string UserType { get; set; }
        /// <summary>
        /// 租住ID
        /// </summary>
        public long TenantID { get; set; }
    }
}
