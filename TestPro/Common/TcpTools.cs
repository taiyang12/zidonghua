using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.Common.CfgHelper;

namespace TestPro.Common
{
    public class TcpTools
    {
        public string lastClientResponse = string.Empty;

        public TcpListener? tcpListener;

        private readonly Dictionary<string, TcpClient> activeClients = new Dictionary<string, TcpClient>();

        private readonly object clientsLock = new object();

        private Thread? serverThread;

        private bool isListening = false;

        public void StartServer(string ip, string hexCommand)
        {
            try
            {
                // 创建TCP监听器
                IPAddress ipAddress = IPAddress.Parse(ip);
                tcpListener = new TcpListener(ipAddress, 40001);
                tcpListener.Start();
                CWriteLog.Write("TCP监听", $"监听客户端开始");
                isListening = true;
                CommonTools.Delay(3000);

                // 更新UI状态

                // 启动服务器线程，传递hex命令参数

                serverThread = new Thread(new ParameterizedThreadStart(ListenForClients))
                {
                    IsBackground = true
                };
                serverThread.Start(hexCommand);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动服务器失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void StopServer()
        {
            try
            {
                isListening = false;
                tcpListener?.Stop();

                // 等待服务器线程结束
                if (serverThread != null && serverThread.IsAlive)
                {
                    serverThread.Join(2000); // 等待最多2秒
                }

                CWriteLog.Write("TCP监听", "TCP服务器已停止");
            }
            catch (Exception ex)
            {
                CWriteLog.Write("TCP监听", $"停止服务器时发生错误: {ex.Message}");
            }
        }

        public string HandleClientMessage(TcpClient tcpClient, string clientInfo, string hexCommand)
        {
            string clientResponse = string.Empty;

            try
            {
                NetworkStream stream = tcpClient.GetStream();
                byte[] buffer = new byte[4096];

                // 获取客户端的详细IP和端口信息
                var clientEndPoint = tcpClient.Client.RemoteEndPoint as IPEndPoint;
                string clientIP = clientEndPoint?.Address.ToString() ?? "未知";
                int clientPort = clientEndPoint?.Port ?? 0;

                //LogMessage($"客户端详细信息 - IP: {clientIP}, 端口: {clientPort}");

                // 主动向客户端发送指定的hex消息（使用传递的参数）
                byte[] hexMessage = ParseHexString(hexCommand);
                stream.Write(hexMessage, 0, hexMessage.Length);

                CWriteLog.Write("TCP监听", $"向客户端 {clientInfo} 发送hex消息: {hexCommand}");

                // 等待客户端响应
                DateTime startTime = DateTime.Now;
                bool responseReceived = false;

                while (tcpClient.Connected && isListening && !responseReceived)
                {
                    // 设置超时时间为10秒
                    if ((DateTime.Now - startTime).TotalSeconds > 10)
                    {
                        CWriteLog.Write("TCP监听", $"等待客户端 {clientInfo} 响应超时");
                        clientResponse = "TIMEOUT"; // 超时标识
                        break;
                    }

                    if (stream.DataAvailable)
                    {
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            // 客户端返回的是字符串，不是hex
                            clientResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            lastClientResponse = clientResponse;

                            CWriteLog.Write("TCP监听", $"收到客户端 {clientInfo} 的字符串响应: {clientResponse}");
                            responseReceived = true;

                            // 触发响应接收事件，供其他方法使用
                            //OnClientResponseReceived(clientInfo, hexCommand, clientResponse);
                        }
                    }
                    else
                    {
                        Thread.Sleep(50);
                    }
                }

                //// 继续处理其他可能的消息
                //while (tcpClient.Connected && isListening)
                //{
                //    if (stream.DataAvailable)
                //    {
                //        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                //        if (bytesRead > 0)
                //        {
                //            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                // //LogMessage($"收到来自 {clientInfo} 的额外消息: {message}");

                //            // 发送确认回复
                //            string confirmResponse = $"服务器已收到消息: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                //            byte[] responseData = Encoding.UTF8.GetBytes(confirmResponse);
                //            stream.Write(responseData, 0, responseData.Length);
                //        }
                //    }
                //    else
                //    {
                //        Thread.Sleep(50);
                //    }
                //}
            }
            catch (Exception ex)
            {
                CWriteLog.Write("TCP监听", $"处理客户端 {clientInfo} 消息时发生错误: {ex.Message}");
                clientResponse = "ERROR: " + ex.Message;
            }
            finally
            {
                CWriteLog.Write("TCP监听", $"客户端 {clientInfo} 断开连接");
            }

            return clientResponse;
        }

        private void ListenForClients(object? parameter)
        {
            string hexCommand = parameter as string ?? "AA550F061EB4"; // 默认命令

            while (isListening)
            {
                try
                {
                    if (tcpListener!.Pending())
                    {
                        // 接受客户端连接
                        using (TcpClient tcpClient = tcpListener.AcceptTcpClient())
                        {
                            // 获取客户端信息
                            var clientEndPoint = tcpClient.Client.RemoteEndPoint as IPEndPoint;
                            string clientInfo = $"{clientEndPoint?.Address}:{clientEndPoint?.Port}";
                            CWriteLog.Write("TCP监听", $"客户端连接 {clientInfo}");

                            //LogMessage($"客户端连接: {clientInfo}");

                            // 处理客户端消息，传递hex命令参数，并获取响应
                            lastClientResponse = HandleClientMessage(tcpClient, clientInfo, hexCommand);
                            lock (clientsLock)
                            {
                                activeClients[clientInfo] = tcpClient;
                            }
                        }
                    }
                    else
                    {
                        // 避免CPU占用过高
                        Thread.Sleep(100);
                    }
                }
                catch (ObjectDisposedException)
                {
                    // 服务器已停止，正常退出
                }
                catch (Exception ex)
                {
                    if (isListening) // 只有在仍在监听时才记录错误
                    {
                        //LogMessage($"监听客户端时发生错误: {ex.Message}");
                    }
                }
            }
        }

        private byte[] ParseHexString(string hexString)
        {
            try
            {
                // 移除空格并转换为大写
                string cleanHex = hexString.Replace(" ", "").ToUpper();

                // 确保字符串长度为偶数
                if (cleanHex.Length % 2 != 0)
                {
                    throw new ArgumentException("Hex字符串长度必须为偶数");
                }

                byte[] bytes = new byte[cleanHex.Length / 2];
                for (int i = 0; i < cleanHex.Length; i += 2)
                {
                    bytes[i / 2] = Convert.ToByte(cleanHex.Substring(i, 2), 16);
                }

                return bytes;
            }
            catch (Exception ex)
            {
                //LogMessage($"解析hex字符串失败: {ex.Message}");
                return new byte[0]; // 返回空字节数组
            }
        }
    }
}