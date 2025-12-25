using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysEnum
{
    /// <summary>
    /// 评估状态
    /// </summary>
    public enum CommonEnum
    {
        /// <summary>
        /// 系统
        /// </summary>
        系统 = 0,

        /// <summary>
        /// 指令
        /// </summary>
        指令 = 1,
    }

    public enum EExportExcel
    {
        /// <summary>
        /// 命令导入
        /// </summary>
        命令 = 1,

        /// <summary>
        /// 机器导入
        /// </summary>
        机器 = 2,
    }
}