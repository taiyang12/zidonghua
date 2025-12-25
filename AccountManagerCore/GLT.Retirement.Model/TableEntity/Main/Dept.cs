using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_dept")]
    public class Dept
    {
        /// <summary>
        /// 主鍵
        /// </summary>
        public const string FieldKey = "DeptID";

        /// <summary>
        /// 排序字段
        /// </summary>
        public const string OrdeName = "DeptID DESC";

        /// <summary>
        /// 主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long DeptID { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        [Required(ErrorMessage = "部门名称不能为空")]
        [StringLength(50, ErrorMessage = "部门名称不能超过50位")]
        public string DeptName { get; set; }

        /// <summary>
        /// 部门编号
        /// </summary>
        [Required(ErrorMessage = "部门编号不能为空")]
        [StringLength(50, ErrorMessage = "部门编号不能超过50位")]
        public string DeptCode { get; set; }

        /// <summary>
        /// 部门说明
        /// </summary>
        [StringLength(200, ErrorMessage = "部门说明不能超过200位")]
        public string? DeptRemark { get; set; }

        /// <summary>
        /// 上级部门
        /// </summary>
        public long DeptParentID { get; set; }

        /// <summary>
        /// 部门位置
        /// </summary>
        [StringLength(200, ErrorMessage = "部门说明不能超过200位")]
        public string? DeptHost { get; set; }

        /// <summary>
        /// 部门排序
        /// </summary>
        //public int DeptSort { get; set; }
        /// <summary>
        /// 部门状态
        /// </summary>
        //public int DeptState { get; set; }
        /// <summary>
        /// 上级部门名称
        /// </summary>
        public string? DeptTitle { get; set; }
    }
}