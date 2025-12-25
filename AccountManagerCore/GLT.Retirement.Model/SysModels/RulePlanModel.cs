using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.Model.SysModels.Main;

namespace Test.Retirement.Model.SysModels
{
    public class RulePlanModel
    {
        /// <summary>
        /// 机器名称
        /// </summary>
        public string? MachineName { get; set; }
        public string? Name { get; set; }
        public string? SeriesNo { get; set; }
        public string? Code { get; set; }
        /// <summary>
        /// 计划ID
        /// </summary>
        public string? ID { get; set; }
        /// <summary>
        /// 机器ID
        /// </summary>
        public string? MachineID { get; set; }
        /// <summary>
        /// 当前机器版本
        /// </summary>
        public string? MachineVersion { get; set; }
        public List<CommandsModel>? commandsModels { get; set; }
        public List<MainUserModel>? mainUserModels { get; set; }
    }
}