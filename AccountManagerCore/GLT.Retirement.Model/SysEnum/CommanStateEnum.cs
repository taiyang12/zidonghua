using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysEnum
{
    /// <summary>
    /// 通用状态枚举
    /// </summary>
    public enum CommandStateEnum
    {
        /// <summary>
        /// 正常或者启用
        /// </summary>
        正常 = 1,

        /// <summary>
        /// 不可用
        /// </summary>
        无效 = 0
    }

    public enum HorLEnum
    {
        /// <summary>
        /// 正常或者启用
        /// </summary>
        高位 = 1,

        /// <summary>
        /// 不可用
        /// </summary>
        低位 = 0
    }

    public enum CommandType
    {
        /// <summary>
        /// 提示型
        /// </summary>
        提示型 = 1,

        /// <summary>
        /// 指令型
        /// </summary>
        指令型 = 2
    }

    public enum CommandTime
    {
        /// <summary>
        /// 指令型
        /// </summary>
        命令 = 0,

        /// <summary>
        /// 时间
        /// </summary>
        时间 = 1,
    }
}