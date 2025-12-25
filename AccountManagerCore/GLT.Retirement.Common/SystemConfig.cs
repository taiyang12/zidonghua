using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Common
{
    public class SystemConfig
    {
        /// <summary>
        /// 允许跨域的站点
        /// </summary>
        public string AllowCorsSite { get; set; }
        public string CacheProvider { get; set; }
        public string RedisConnectionString { get; set; }
        public string TokenName { get; set; }

        //缓存过期时间
        public int LoginExpire { get; set; }

        public string HomePage { get; set; }

        /// <summary>
        /// 数据库模式
        /// </summary>
        public string SqlMode { get; set; }

        /// <summary>
        /// 项目前缀
        /// </summary>
        public string ProjectPrefix { get; set; }
        /// <summary>
        /// 主程序数据库编号
        /// </summary>
        public string MainDbNumber { get; set; }
        public string CacheName { get; set; }
        public string Defaultpwd { get; set; }
        /// <summary>
        /// 默认地址
        /// </summary>
        public string DBURL { get; set; }
        /// <summary>
        /// 默认账号
        /// </summary>
        public string DBUser { get; set; }
        /// <summary>
        /// 默认密码
        /// </summary>
        public string DBpwd { get; set; }
        /// <summary>
        /// 默认端口
        /// </summary>
        public string DBport { get; set; }
        /// <summary>
        /// 数据库类型
        /// </summary>
        public string DBType { get; set; }
    }
}