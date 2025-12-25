using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Common.CfgHelper
{
    public class MD5Encrypt
    {
        #region MD5

        public static string MD5Hash(string s)
        {
            try
            {
                StringBuilder sb = new StringBuilder(32);
                MD5 md5 = MD5.Create();
                byte[] t = md5.ComputeHash(Encoding.GetEncoding("utf-8").GetBytes(s));
                for (int i = 0; i < t.Length; i++)
                {
                    sb.Append(t[i].ToString("X2").PadLeft(2, '0'));
                }
                return sb.ToString();
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e.StackTrace);
                return null;
            }
        }

        #endregion MD5

        /// <summary>
        /// 计算文件的 MD5 值
        /// </summary>
        /// <param name="filePath"> 文件路径 </param>
        /// <returns> 32 位小写十六进制 MD5 字符串；若失败则返回 null </returns>
        public static string CalculateFileMd5(string filePath)
        {
            // 验证文件是否存在
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"错误：文件不存在 - {filePath}");
                return null;
            }

            MD5 md5 = null;
            FileStream stream = null;

            try
            {
                // 创建 MD5 实例
                md5 = MD5.Create();

                // 打开文件流（只读、共享读取，避免锁定文件）
                stream = new FileStream(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read);

                // 计算文件流的哈希值（返回字节数组）
                byte[] hashBytes = md5.ComputeHash(stream);

                // 将字节数组转换为 32 位小写十六进制字符串
                return BitConverter.ToString(hashBytes)
                    .Replace("-", "")  // 移除分隔符
                    .ToLowerInvariant();  // 转换为小写
            }
            catch (IOException ex)
            {
                Console.WriteLine($"文件读取错误：{ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"计算 MD5 失败：{ex.Message}");
                return null;
            }
            finally
            {
                // 释放资源
                stream?.Dispose();
                md5?.Dispose();
            }
        }
    }
}