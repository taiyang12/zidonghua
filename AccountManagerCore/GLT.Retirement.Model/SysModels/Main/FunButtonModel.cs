using SqlSugar;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels.Main
{
    public class FunButtonModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }
        public string? FunButtonCode { get; set; }
        public string? FunButtonName { get; set; }
        public string? FunButtonEvent { get; set; }
        public string? FunButtonIcon { get; set; }
        public int FunButtonType { get; set; }
        public string? FunButtonNotes { get; set; }
        public int FunButtonState { get; set; }
        public string? FunPageRoute { get; set; }
        public string? FunButtonRoute { get; set; }
    }
}
