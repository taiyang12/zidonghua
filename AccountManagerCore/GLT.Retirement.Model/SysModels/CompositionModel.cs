using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    /// <summary>
    /// 复合命令
    /// </summary>
    public class CompositionModel
    {
        /// <summary>
        /// 执行的命令
        /// </summary>
        public string? ActName { get; set; }

        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 图片路径
        /// </summary>
        public string? ImgUrl { get; set; }

        /// <summary>
        /// 命令名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 1 提示型 2 指令型 3 网络型 4 复合型
        /// </summary>
        public int? CommandType { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int? Sort { get; set; }
    }
}