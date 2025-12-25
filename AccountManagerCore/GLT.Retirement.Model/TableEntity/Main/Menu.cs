using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_Menu")]
    public class Menu
    {
        /// <summary> 
        /// 主键 
        /// </summary> 
        [SugarColumn(IsPrimaryKey = true)]
        public long MenuID { get; set; }
        /// <summary> 
        /// 菜单名称 
        /// </summary> 
        [Required(ErrorMessage = "菜单名称不能为空")]
        [StringLength(200, ErrorMessage = "菜单名称不能超过50位")]
        public string MenuName { get; set; }
        /// <summary> 
        /// 菜单说明 
        /// </summary> 
        [StringLength(200, ErrorMessage = "菜单说明不能超过200位")]
        public string MenuRemark { get; set; }
        /// <summary> 
        /// 上级菜单 
        /// </summary> 
        public long? MenuParentID { get; set; }
        /// <summary> 
        /// 菜单地址 
        /// </summary> 
        [StringLength(200, ErrorMessage = "菜单地址不能超过200位")]
        public string MenuLink { get; set; }
        /// <summary> 
        /// 菜单图标 
        /// </summary> 
        public string? MenuIcon { get; set; }
        /// <summary> 
        /// 菜单排序 
        /// </summary> 
        public int MenuSort { get; set; }
        /// <summary> 
        /// 菜单状态 
        /// </summary> 
        public int? MenuState { get; set; }
        /// <summary>
        /// 菜单名称
        /// </summary>
        [StringLength(50, ErrorMessage = "菜单地址不能超过50位")]
        public string? MenuTitle { get; set; }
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
