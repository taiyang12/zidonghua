using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_Button")]    //当表名和实体名称不一致的时候需要用到这个特性 让sqlsugar知道这个实体对应数据库里表的名字
    public class Button
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long ID { get; set; }
        [Required(ErrorMessage = "按钮编号不能为空")]
        [StringLength(50, ErrorMessage = "按钮编码不能超过50位")]
        public string ButtonCode { get; set; }

        [Required(ErrorMessage = "按钮名称不能为空")]
        [StringLength(50, ErrorMessage = "按钮名称不能超过50位")]
        public string ButtonName { get; set; }
        [StringLength(50, ErrorMessage = "按钮事件不能超过50位")]
        public string ButtonEvent { get; set; }
        public string ButtonIcon { get; set; }
        [StringLength(50, ErrorMessage = "按钮备注不能超过50位")]
        public string ButtonNotes { get; set; }
        /// <summary>
        /// 按钮类型
        /// </summary>
        public int ButtonType { get; set; }
        public int ButtonState { get; set; }
    }
}
