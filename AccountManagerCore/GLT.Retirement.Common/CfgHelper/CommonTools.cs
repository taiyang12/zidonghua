using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Test.Retirement.Common;

namespace Test.Retirement.Common.CfgHelper
{
    public class CommonTools
    {
        /// <summary>
        /// 测试是否可以转成IP地址
        /// </summary>
        /// <param name="ipAddress"> </param>
        /// <returns> </returns>
        public static bool IsValidIPv4(string ipAddress)
        {
            // 检查输入是否为空
            if (string.IsNullOrWhiteSpace(ipAddress))
                return false;

            // 按点分割字符串
            string[] parts = ipAddress.Split('.');

            // 必须恰好有4个部分
            if (parts.Length != 4)
                return false;

            foreach (string part in parts)
            {
                // 检查每个部分是否为空或包含非数字字符
                if (string.IsNullOrWhiteSpace(part) || !IsNumeric(part))
                    return false;

                // 检查是否有前导零（长度大于1且以0开头）
                if (part.Length > 1 && part[0] == '0')
                    return false;

                // 检查数值是否在0-255范围内
                if (!int.TryParse(part, out int num) || num < 0 || num > 255)
                    return false;
            }

            return true;
        }

        // 处理字符串：去除所有前导零，保留有效数字（全零则返回"0"）
        public static string TrimLeadingZeros(string input)
        {
            // 处理 null 或空字符串（按实际需求调整）
            if (string.IsNullOrEmpty(input))
                return input;

            // 去除所有前导零
            int firstNonZeroIndex = 0;
            while (firstNonZeroIndex < input.Length && input[firstNonZeroIndex] == '0')
            {
                firstNonZeroIndex++;
            }

            // 如果全是零（如"000"），返回"0"
            if (firstNonZeroIndex == input.Length)
                return "0";

            // 截取从第一个非零字符开始的子串
            return input.Substring(firstNonZeroIndex);
        }

        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                return false;
            }

            // 中国大陆手机号正则表达式
            string pattern = @"^(?:(?:\+|00)86)?1[3-9]\d{9}$";
            return Regex.IsMatch(phoneNumber, pattern);
        }

        /// <summary>
        /// 生成流水码
        /// </summary>
        /// <returns> </returns>
        public static string GenerateTransactionID()
        {
            StringBuilder transactionID = new StringBuilder();

            // 前8位随机数（包括字母和数字）
            AppendRandomChars(transactionID, 4);

            // 中间13位时间到毫秒
            transactionID.AppendFormat("{0:yyMMddHHmmssffff}", DateTime.Now);

            // 后4位随机数（包括字母和数字）
            AppendRandomChars(transactionID, 4);

            return transactionID.ToString();
        }

        /// <summary>
        /// 移除字符串末尾指定数量的字符
        /// </summary>
        /// <param name="input"> 原始字符串 </param>
        /// <param name="length"> 要移除的字符数量 </param>
        /// <returns> 处理后的字符串，如果原始字符串长度小于要移除的长度，则返回空字符串 </returns>
        public static string RemoveLastCharacters(string input, int length)
        {
            // 检查输入字符串是否为null
            if (input == null)
                return string.Empty;

            // 检查要移除的长度是否小于等于0，直接返回原字符串
            if (length <= 0)
                return input;

            // 如果字符串长度小于要移除的长度，返回空字符串
            if (input.Length <= length)
                return string.Empty;

            // 截取从开始到长度为(input.Length - length)的子字符串
            return input.Substring(0, input.Length - length);
        }

        /// <summary>
        /// 检查字符串是否只包含数字
        /// </summary>
        private static bool IsNumeric(string str)
        {
            foreach (char c in str)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        private static void AppendRandomChars(StringBuilder sb, int count)
        {
            Random random = new Random();
            for (int i = 0; i < count; i++)
            {
                int randomNumber = random.Next(0, 36);
                char randomChar = randomNumber < 10 ? (char)(randomNumber + '0') : (char)(randomNumber - 10 + 'A');
                sb.Append(randomChar);
            }
        }

        #region 等待事件

        /// <summary>
        /// 等待
        /// </summary>
        /// <param name="milliseconds"> </param>
        public static void Delay(int milliseconds)
        {
            Task.Delay(milliseconds).Wait();
        }

        #endregion 等待事件

        #region Cookie操作

        public static long Id
        {
            get
            {
                var id = GlobalContext.HttpContext?.User?.FindFirst(ClaimTypes.Sid);
                if (id != null && id.Value.NotNull())
                {
                    return id.Value.ToLong();
                }
                return 0;
            }
        }

        /// <summary>
        /// 删除Cookie对象
        /// </summary>
        /// <param name="CookiesName"> Cookie对象名称 </param>
        public static void RemoveCookie(string CookiesName)
        {
            GlobalContext.HttpContext?.Response.Cookies.Delete(CookiesName);
        }

        #endregion Cookie操作
    }
}