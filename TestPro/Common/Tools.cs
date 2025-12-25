using AntdUI;
using Microsoft.Extensions.FileSystemGlobbing.Internal;
using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TestPro.Common
{
    public class Tools
    {
        // 匹配IPv4地址的正则表达式
        private const string IpPattern =
            @"(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}" +
            @"(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)";

        //TCP监听
        private TcpListener server;

        public static string ExtractIpBySplit(string input)
        {
            // 定义分隔符：所有非数字和非.的字符
            char[] separators = new char[input.Length];
            int sepIndex = 0;
            foreach (char c in input)
            {
                if (!char.IsDigit(c) && c != '.')
                {
                    separators[sepIndex++] = c;
                }
            }
            CWriteLog.Write("拆解IP地址", $"输入内容{input}");

            // 去重分隔符（避免重复分割）
            char[] uniqueSeparators = new HashSet<char>(separators).ToArray();

            // 按分隔符分割字符串，得到候选子串
            string[] candidates = input.Split(uniqueSeparators, StringSplitOptions.RemoveEmptyEntries);

            // 验证候选子串是否为有效IP
            foreach (string candidate in candidates)
            {
                CWriteLog.Write("拆解IP地址", $"每次判断内容{candidate}");
                if (IPAddress.TryParse(candidate, out _))
                {
                    return candidate;
                }
            }

            return null;
        }

        public static string ExtractFirstValidIP(string text)
        {
            if (string.IsNullOrEmpty(text))
                return null;

            // 严格匹配IP地址的正则表达式
            string ipPattern = @"\b(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\b";

            // 执行匹配
            Match match = Regex.Match(text, ipPattern);

            // 提取结果
            if (match.Success)
            {
                string extractedIp = match.Value;
                if (IPAddress.TryParse(extractedIp, out _))
                {
                    return extractedIp;
                }
            }
            return text;
        }

        /// <summary>
        /// 比较两个IP地址字符串是否表示同一个IP地址
        /// </summary>
        /// <param name="ip1"> 第一个IP地址字符串 </param>
        /// <param name="ip2"> 第二个IP地址字符串 </param>
        /// <returns> 是否相同（解析失败时返回false） </returns>
        public static bool AreIPsEqual(string ip1, string ip2)
        {
            // 尝试解析两个IP地址字符串
            bool isIp1Valid = IPAddress.TryParse(ip1, out IPAddress address1);
            bool isIp2Valid = IPAddress.TryParse(ip2, out IPAddress address2);

            // 若有任一解析失败，视为不相等
            if (!isIp1Valid || !isIp2Valid)
                return false;

            // 比较两个IPAddress对象（处理各种格式差异）
            return address1.Equals(address2);
        }

        /// <summary>
        /// 判断是否可以转成Ip地址
        /// </summary>
        /// <param name="ipString"> </param>
        /// <returns> </returns>
        public static bool IsValidIPAddress(string ipString)
        {
            // 使用IPAddress.TryParse进行验证 该方法支持IPv4和IPv6，且会自动处理格式问题（如前导零、无效数值等）
            return IPAddress.TryParse(ipString, out _);
        }

        /// <summary>
        /// 字典序去掉空值的字典序
        /// </summary>
        /// <param name="ParaDict"> </param>
        /// <returns> </returns>
        public static string GetParamSrc(Dictionary<string, string> ParaDict)
        {
            string result = string.Empty;
            var Dict = (from objDic in ParaDict orderby objDic.Key ascending select objDic);
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> kvp in Dict)
            {
                string key = kvp.Key;
                string val = kvp.Value;
                if (!string.IsNullOrWhiteSpace(val))
                {
                    sb.Append(key + "=" + val + "&");
                }
            }

            result = sb.ToString().Substring(0, sb.ToString().Length - 1);
            return result;
        }

        // 修改IP地址的方法
        public bool SetIPAddress(string adapterName, string ipAddress, string subnetMask, string gateway)
        {
            try
            {
                ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
                ManagementObjectCollection moc = mc.GetInstances();

                foreach (ManagementObject mo in moc)
                {
                    // 找到指定名称的网络适配器
                    if (mo["Caption"].ToString().Contains(adapterName))
                    {
                        // 设置IP地址和子网掩码
                        ManagementBaseObject newIP = mo.GetMethodParameters("EnableStatic");
                        newIP["IPAddress"] = new string[] { ipAddress };
                        newIP["SubnetMask"] = new string[] { subnetMask };

                        ManagementBaseObject setIP = mo.InvokeMethod("EnableStatic", newIP, null);

                        // 设置网关
                        ManagementBaseObject newGateway = mo.GetMethodParameters("SetGateways");
                        newGateway["DefaultIPGateway"] = new string[] { gateway };
                        newGateway["GatewayCostMetric"] = new int[] { 1 };

                        ManagementBaseObject setGateway = mo.InvokeMethod("SetGateways", newGateway, null);

                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #region TCP

        public void AcceptClientsAsync(bool isServerRunning)
        {
            while (isServerRunning)
            {
                try
                {
                    TcpClient client = server.AcceptTcpClient();

                    // 处理客户端通信
                    HandleClientAsync(client);
                }
                catch (Exception ex)
                {
                    if (isServerRunning) // 如果服务器不是被故意停止的，才记录错误
                    {
                    }
                    break;
                }
            }
        }

        // 处理客户端连接并发送命令
        public string HandleClient(string Cmd)
        {
            TcpClient client = new TcpClient();
            NetworkStream stream = null;
            string resp = string.Empty;
            try
            {
                // 获取网络流
                stream = client.GetStream();

                // 要发送的命令: AA550F061EB4 (十六进制)
                byte[] command = HexStringToByteArray(Cmd);

                // 发送命令
                stream.Write(command, 0, command.Length);

                // 可以在这里添加接收客户端响应的代码
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                resp = Encoding.ASCII.GetString(buffer, 0, bytesRead);
            }
            catch (Exception ex)
            {
            }
            finally
            {
                if (stream != null)
                    stream.Close();

                client.Close();
            }
            return resp;
        }

        private void HandleClientAsync(TcpClient client)
        {
            try
            {
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024];
                    int bytesRead;

                    // 读取客户端发送的数据
                    while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        string dataReceived = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                        // 发送响应 "true"
                        byte[] response = Encoding.UTF8.GetBytes("true");
                        stream.Write(response, 0, response.Length);
                    }
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                client.Close();
            }
        }

        // 将十六进制字符串转换为字节数组
        private byte[] HexStringToByteArray(string hex)
        {
            int length = hex.Length;
            byte[] bytes = new byte[length / 2];

            for (int i = 0; i < length; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            }

            return bytes;
        }

        //private void StartTcpServer(bool isServerRunning, string TargetIp, int TcpPort, string cmd)
        //{
        //    try
        //    {
        //        IPAddress localAddr = IPAddress.Parse(TargetIp);
        //        server = new TcpListener(localAddr, TcpPort);
        //        server.Start();

        // isServerRunning = true;

        // while (isServerRunning) { // 等待客户端连接 TcpClient client = server.AcceptTcpClient();
        //            // 处理客户端连接
        //            Thread clientThread = new Thread(HandleClient(cmd));
        //            clientThread.IsBackground = true;
        //            clientThread.Start(client);
        //        }
        //    }
        //    catch (SocketException ex)
        //    {
        //        if (isServerRunning) // 只有在非预期关闭时才显示错误
        //        {
        //        }
        //    }
        //    finally
        //    {
        //        if (server != null)
        //            server.Stop();
        //    }
        //}

        #endregion TCP

        #region 日期转换hex

        /// <summary>
        /// 获取当前日期时间对应的6个MODBUS时间字节 格式：[年-2000][月][日][时][分][秒]，每个分量占1字节（十六进制）
        /// </summary>
        /// <returns> 6字节时间数据 </returns>
        public static byte[] GetCurrentTimeBytes()
        {
            DateTime now = DateTime.Now; // 若需UTC时间，改用 DateTime.UtcNow

            // 转换并校验时间分量（避免超出字节范围）
            byte yearByte = (byte)(now.Year - 2000);
            byte monthByte = (byte)now.Month;
            byte dayByte = (byte)now.Day;
            byte hourByte = (byte)now.Hour;
            byte minuteByte = (byte)now.Minute;
            byte secondByte = (byte)now.Second;

            return new byte[] { yearByte, monthByte, dayByte, hourByte, minuteByte, secondByte };
        }

        #endregion 日期转换hex

        #region 字节数组→无空格大写十六进制字符串

        /// <summary>
        /// 将字节数组转为无空格、大写的十六进制字符串 示例：{0x5A, 0xA5, 0x0F} → "5A5A0F"
        /// </summary>
        /// <param name="bytes"> 输入字节数组 </param>
        /// <returns> 无空格十六进制字符串 </returns>
        public static string ByteToHexString(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            // 每个字节转成两位大写十六进制，拼接成字符串
            return string.Concat(bytes.Select(b => b.ToString("X2")));
        }

        #endregion 字节数组→无空格大写十六进制字符串
    }
}