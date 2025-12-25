using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPro.Common
{
    /// <summary>
    /// 转换十六进制字符串为十进制数值
    /// </summary>
    public class HexConverter​
    {
        public static double ConvertHexToDecimal(string hexString)
        {
            try
            {
                if (string.IsNullOrEmpty(hexString))
                {
                }

                // 将十六进制字符串转换为十进制​
                long decimalValue = Convert.ToInt64(hexString, 16);

                // 确保结果是 5 位数（不足 5 位前面补零）​
                string fiveDigitNumber = decimalValue.ToString("D5");

                // 万位代表小数点位数​
                int decimalPlaces = int.Parse(fiveDigitNumber[0].ToString());

                // 其余 4 位数​
                string remainingDigits = fiveDigitNumber.Substring(1);

                // 计算最终结果​
                double multiplier = Math.Pow(0.1, decimalPlaces);
                double finalValue = int.Parse(remainingDigits) * multiplier;
                return finalValue;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"转换失败: {ex.Message}", ex);
            }
        }

        public static string ConvertHexToDecimalString(string hexString)
        {
            double value = ConvertHexToDecimal(hexString);

            // 获取小数点位数​
            long decimalValue = Convert.ToInt64(hexString, 16);
            string fiveDigitNumber = decimalValue.ToString("D5");
            int decimalPlaces = int.Parse(fiveDigitNumber[0].ToString());

            // 格式化输出​
            return value.ToString($"F {decimalPlaces}");
        }
    }
}