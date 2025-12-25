using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Common.CfgHelper
{
    /// <summary>
    /// 扩展
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// 判断字符串是否为Null、空
        /// </summary>
        /// <param name="s"> </param>
        /// <returns> </returns>
        public static bool IsNull(this string s)
        {
            return string.IsNullOrWhiteSpace(s);
        }

        /// <summary>
        /// 判断字符串是否不为Null、空
        /// </summary>
        /// <param name="s"> </param>
        /// <returns> </returns>
        public static bool NotNull(this string s)
        {
            return !string.IsNullOrWhiteSpace(s);
        }

        /// <summary>
        /// 判断是否为Null或者空
        /// </summary>
        /// <param name="obj"> 对象 </param>
        /// <returns> </returns>
        public static bool IsNullOrEmpty(this object obj)
        {
            if (obj == null)
                return true;
            string objStr = obj.ToString();
            return string.IsNullOrEmpty(objStr);
        }

        /// <summary>
        /// 不等于NULL？
        /// </summary>
        /// <param name="obj"> </param>
        /// <returns> </returns>
        public static bool IsNotNull(this object obj)
        {
            return obj != null;
        }

        /// <summary>
        /// 与字符串进行比较，忽略大小写
        /// </summary>
        /// <param name="s"> </param>
        /// <param name="value"> </param>
        /// <returns> </returns>
        public static bool EqualsIgnoreCase(this string s, string value)
        {
            return s.Equals(value, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 首字母转小写
        /// </summary>
        /// <param name="s"> </param>
        /// <returns> </returns>
        public static string FirstCharToLower(this string s)
        {
            if (string.IsNullOrEmpty(s))
                return s;

            string str = s.First().ToString().ToLower() + s.Substring(1);
            return str;
        }

        /// <summary>
        /// 首字母转大写
        /// </summary>
        /// <param name="s"> </param>
        /// <returns> </returns>
        public static string FirstCharToUpper(this string s)
        {
            if (string.IsNullOrEmpty(s))
                return s;

            string str = s.First().ToString().ToUpper() + s.Substring(1);
            return str;
        }

        /// <summary>
        /// 判断Guid是否为空
        /// </summary>
        /// <param name="s"> </param>
        /// <returns> </returns>
        public static bool IsNull(this Guid s)
        {
            return s == Guid.Empty;
        }

        /// <summary>
        /// 判断Guid是否不为空
        /// </summary>
        /// <param name="s"> </param>
        /// <returns> </returns>
        public static bool NotNull(this Guid s)
        {
            return s != Guid.Empty;
        }

        /// <summary>
        /// 转成long类型
        /// </summary>
        /// <param name="s"> </param>
        /// <returns> </returns>
        public static long ToLong(this object s)
        {
            if (s == null || s == DBNull.Value)
                return 0L;

            long.TryParse(s.ToString(), out long result);
            return result;
        }

        public static int ToInt(this object s)
        {
            if (s == null || s == DBNull.Value)
                return 0;

            int.TryParse(s.ToString(), out int result);
            return result;
        }

        /// <summary>
        /// 将object转换为string，若转换失败，则返回""。不抛出异常。
        /// </summary>
        /// <param name="str"> </param>
        /// <returns> </returns>
		public static string ParseToString(this object obj)
        {
            try
            {
                if (obj == null)
                {
                    return string.Empty;
                }
                else
                {
                    return obj.ToString();
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        public static decimal ToDecimal(this object s)
        {
            if (s == null || s == DBNull.Value)
                return 0;

            decimal.TryParse(s.ToString(), out decimal result);
            return result;
        }
    }
}