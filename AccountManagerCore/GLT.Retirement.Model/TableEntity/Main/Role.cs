using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_Role")]
    public class Role
    {
        /// <summary>
        ///  主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long ID { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        [Required(ErrorMessage = "角色名称不能为空")]
        [StringLength(50, ErrorMessage = "角色名称不能超过50位")]
        public string RoleName { get; set; }

        /// <summary>
        /// 角色编码
        /// </summary>
        [Required(ErrorMessage = "角色编码不能为空")]
        [StringLength(50, ErrorMessage = "角色编码不能超过50位")]
        public string? RoleCode { get; set; }

        /// <summary>
        /// 角色类型
        /// </summary>
        public string? RoleType { get; set; }

        /// <summary>
        /// 权限范围
        /// </summary>
        public string? RoleScope { get; set; }

        /// <summary>
        /// 角色状态
        /// </summary>
        public int? RoleState { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [StringLength(200, ErrorMessage = "角色备注不能超过200位")]
        public string? RoleRemark { get; set; }

        /// <summary>
        /// 主鍵
        /// </summary>
        public const string FieldKey = "ID";

        /// <summary>
        /// 排序字段
        /// </summary>
        public const string OrdeName = "ID DESC";
    }
}