using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class ActivePlan
    {
        /// <summary>
        /// 命令
        /// </summary>
        public List<Command> commands { get; set; }

        /// <summary>
        /// 型号
        /// </summary>
        public string? SeriesNo { get; set; }

        /// <summary>
        /// 机器
        /// </summary>
        public string? MachineID { get; set; }

        /// <summary>
        /// 计划
        /// </summary>
        public string? Plan { get; set; }

        /// <summary>
        /// 计划名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 编码
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int? Sort { get; set; }

        public long? Act { get; set; }
    }

    public class Command
    {
        /// <summary>
        /// </summary>
        public int CommandType { get; set; }
        public int ActSort { get; set; }

        public int CommandState { get; set; }

        /// <summary>
        /// </summary>
        public string? ActName { get; set; }
        public string? CmdName { get; set; }

        /// <summary>
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// </summary>
        public string? CheckBit { get; set; }

        /// <summary>
        /// </summary>
        public string? CheckValue { get; set; }

        /// <summary>
        /// 图片路径
        /// </summary>
        public string? imgPath { get; set; }

        /// <summary>
        /// </summary>
        public long ID { get; set; }
    }
}