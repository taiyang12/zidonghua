using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels.Main
{
    public class MachineCommandModel
    {
        public long MacID { get; set; }
        public long ActID { get; set; }
        public string? MachineName { get; set; }
        public string? MachinePort { get; set; }
        public string? MachineCode { get; set; }
        public string? MachineVersion { get; set; }
        public string? ActName { get; set; }
        public string? CommandName { get; set; }
        public string? BaseAct { get; set; }
        public int? Sort { get; set; }
        public int? CheckBit { get; set; }
        public string? CheckValue { get; set; }
    }

    public class UserMachine
    {
        /// <summary>
        /// 用户所有的机器和命令
        /// </summary>
        public List<MachineCommandModel>? machineCommandModels { get; set; }
    }
}