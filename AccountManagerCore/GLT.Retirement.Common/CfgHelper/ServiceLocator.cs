using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Common.CfgHelper
{
    /// <summary>
    /// 手动获取已经注入的服务
    /// </summary>
    public class ServiceLocator
    {
        /// <summary>
        /// 手工获取
        /// </summary>
        public static IServiceProvider Instance { get; set; }
    }
}
