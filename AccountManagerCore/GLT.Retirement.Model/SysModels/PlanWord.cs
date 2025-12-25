using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class PlanWord
    {
        /// <summary>
        /// 串口号
        /// </summary>
        public string? ComStr { get; set; }

        /// <summary>
        /// 波特率
        /// </summary>
        public string? Bote { get; set; }

        /// <summary>
        /// 单据编号
        /// </summary>
        public string? WorkNo { get; set; }

        /// <summary>
        /// SNCode
        /// </summary>
        public string? PlanSNCode { get; set; }

        /// <summary>
        /// 测试方案
        /// </summary>
        public string? PlanName { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string? Version { get; set; }

        /// <summary>
        /// 测试账号
        /// </summary>
        public string? UserCode { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 结果
        /// </summary>
        public string? Result { get; set; }

        public bool? IsSuccess { get; set; }

        /// <summary>
        /// 测试时间
        /// </summary>
        public string? NowTime { get; set; }

        /// <summary>
        /// 命令内容
        /// </summary>
        public List<Lstcmd> lstcmds { get; set; }
    }

    public class Lstcmd
    {
        /// <summary>
        /// 发送时间
        /// </summary>
        public string? Times { get; set; }

        /// <summary>
        /// 发送命令
        /// </summary>
        public string? Cmd { get; set; }

        /// <summary>
        /// 返回内容
        /// </summary>
        public string? Content { get; set; }

        /// <summary>
        /// 校验值
        /// </summary>
        public string? CKValue { get; set; }

        /// <summary>
        /// 返回值
        /// </summary>
        public string? BackValue { get; set; }

        /// <summary>
        /// 校验位
        /// </summary>
        public string? CKBit { get; set; }

        /// <summary>
        /// 结果
        /// </summary>
        public string? Res { get; set; }
    }
}