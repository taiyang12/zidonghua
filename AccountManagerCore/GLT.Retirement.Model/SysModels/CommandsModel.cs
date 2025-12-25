using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class CommandsModel
    {
        public string? CommandName { get; set; }
        public string? SeriesNo { get; set; }
        public string? ActName { get; set; }
        public long? ID { get; set; }
        public string? Name { get; set; }
        public string? ImgUrl { get; set; }
        public int? CommandType { get; set; }
        public string? CheckValue { get; set; }
        public int? CheckBit { get; set; }
        public int? Sort { get; set; }
        public int? State { get; set; }
        public string? CommandTime { get; set; }
        public string? CommandText { get; set; }
    }
}