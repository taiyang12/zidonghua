using Dm;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_User")]
    public class User
    {
        /// <summary> 
        ///  
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long UserID { get; set; }
        /// <summary> 
        /// 用户编号 
        /// </summary> 
        [Required(ErrorMessage = "用户名不能为空")]
        [StringLength(50,ErrorMessage = "用户编码不能超过50位")]
        public string UserCode { get; set; }
        /// <summary> 
        /// 姓名 
        /// </summary> 
        [Required(ErrorMessage = "姓名不能为空")]
        [StringLength(50, ErrorMessage = "用户姓名不能超过50位")]
        public string UserName { get; set; }
        /// <summary> 
        /// 性别 
        /// </summary> 
        public int? UserGender { get; set; }
        /// <summary> 
        /// 手机号 
        /// </summary> 
        [Required(ErrorMessage = "手机号不能为空")]
        [StringLength(11, ErrorMessage="手机号长度不能超过11位")]
        public string UserMobile { get; set; }
        /// <summary> 
        /// 身份证号 
        /// </summary> 
        [StringLength(18, ErrorMessage = "身份证不能超过18位")]
        public string? UserIDCard { get; set; }
        /// <summary> 
        /// 地址 
        /// </summary> 
        [StringLength(200, ErrorMessage = "地址不能超过200位")]
        public string? UserAddress { get; set; }
        /// <summary> 
        /// 创建时间 
        /// </summary> 
        public DateTime UserCreateDate { get; set; } = DateTime.Now;
        /// <summary> 
        /// 密码 
        /// </summary> 
        //[Required(ErrorMessage = "密码不能为空")]
        //[SugarColumn(IsOnlyIgnoreUpdate = true)]
        public string? UserPwd { get; set; }

        /// <summary> 
        /// 电子邮箱 
        /// </summary> 
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "邮箱格式不正确")]
        public string? UserMail { get; set; }
        /// <summary> 
        /// 状态 
        /// </summary> 
        [Required(ErrorMessage = "状态不能为空")]
        public int UserState { get; set; }
        /// <summary> 
        /// 部门 
        /// </summary> 
        [Required(ErrorMessage = "部门不能为空")]
        public long UserDeptID { get; set; }
        /// <summary> 
        /// 省 
        /// </summary> 
        public long UserSheng { get; set; }
        /// <summary> 
        /// 市 
        /// </summary> 
        public long UserShi { get; set; }
        /// <summary> 
        /// 区 
        /// </summary> 
        public long UserQu { get; set; }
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
