using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;

namespace TestPro.Common
{
    public class TcpClientService
    {
        private Socket? socket = null;

        private Thread thread = null;

        public async Task<string> SendCommand(string targetIP, int port, string command)
        {
            if (string.IsNullOrWhiteSpace(targetIP))
                throw new ArgumentException("目标IP地址不能为空");

            if (port < 1 || port > 65535)
                throw new ArgumentException("端口号必须在1-65535范围内");

            if (string.IsNullOrWhiteSpace(command))
                throw new ArgumentException("命令不能为空");

            TcpClient? client = null;
            NetworkStream? stream = null;
            CWriteLog.Write("TCP监听", $"目标服务器 {targetIP}:{port}");
            try
            {
                // 创建TCP客户端并设置超时
                client = new TcpClient();
                client.SendTimeout = 5000; // 5秒发送超时
                client.ReceiveTimeout = 10000; // 10秒接收超时

                // 连接到目标服务器
                await client.ConnectAsync(targetIP, port);

                if (!client.Connected)
                {
                    // 2. 发送命令到目标IP
                    CWriteLog.Write("TCP监听", $"无法连接到目标服务器 {targetIP}:{port}");
                    throw new Exception($"无法连接到目标服务器 {targetIP}:{port}");
                }
                CWriteLog.Write("TCP监听", $"已连接到服务{targetIP}");
                stream = client.GetStream();

                // 将命令字符串转换为字节数组 注意：AA550F061EB4 是十六进制字符串，需要转换为字节数组
                byte[] commandBytes = HexStringToByteArray(command);

                // 发送命令
                await stream.WriteAsync(commandBytes, 0, commandBytes.Length);
                CWriteLog.Write("TCP监听", $"发送命令");

                // 接收响应
                byte[] buffer = new byte[1024];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                if (bytesRead == 0)
                {
                    CWriteLog.Write("TCP监听", $"服务器未返回任何数据");
                    throw new Exception("服务器未返回任何数据");
                }

                // 将响应转换为字符串
                string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                CWriteLog.Write("TCP监听", $"服务器返回{response}");
                return response;
            }
            catch (SocketException ex)
            {
                CWriteLog.Write("TCP监听", $"网络连接错误: {ex.Message}");
                throw new Exception($"网络连接错误: {ex.Message}");
            }
            catch (Exception ex)
            {
                CWriteLog.Write("TCP监听", $"发送命令失败: {ex.Message}");
                throw new Exception($"发送命令失败: {ex.Message}");
            }
            finally
            {
                stream?.Close();
                client?.Close();
            }
        }

        /// <summary>
        /// 发送文本命令（备用方法）
        /// </summary>
        public string SendTextCommand(string targetIP, int port, string textCommand)
        {
            if (string.IsNullOrWhiteSpace(textCommand))
                throw new ArgumentException("文本命令不能为空");

            CWriteLog.Write("TCP监听", $"目标地址: {targetIP}:{port}");
            TcpClient? client = null;
            NetworkStream? stream = null;

            try
            {
                client = new TcpClient();
                client.SendTimeout = 5000;
                client.ReceiveTimeout = 10000;

                client.Connect(targetIP, port);

                if (!client.Connected)
                {
                    CWriteLog.Write("TCP监听", $"无法连接到目标服务器 {targetIP}:{port}");
                    throw new Exception($"无法连接到目标服务器 {targetIP}:{port}");
                }
                CWriteLog.Write("TCP监听", $"已经连接到目标服务器 {targetIP}:{port}");
                stream = client.GetStream();
                CWriteLog.Write("TCP监听", $"待发送命令 {textCommand}");

                // 将文本命令转换为UTF-8字节数组
                byte[] commandBytes = Encoding.UTF8.GetBytes(textCommand);
                stream.Write(commandBytes, 0, commandBytes.Length);

                // 接收响应
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                CWriteLog.Write("TCP监听", $"已经发送了");
                if (bytesRead == 0)
                {
                    CWriteLog.Write("TCP监听", $"服务器未返回任何数据 ");
                    throw new Exception("服务器未返回任何数据");
                }

                string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                return response;
            }
            catch (Exception ex)
            {
                CWriteLog.Write("TCP监听", $"发送文本命令失败: {ex.Message}");
                throw new Exception($"发送文本命令失败: {ex.Message}");
            }
            finally
            {
                stream?.Close();
                client?.Close();
            }
        }

        public void SendData(Socket clientSocket, string message)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(message);
            try
            {
                clientSocket.Send(buffer); // 发送数据

                //GlobalTools.LogMessage($"发送成功: {message}");
            }
            catch (Exception ex)
            {
                //MessageBoxR.SuccessGlobal($"发送失败{ex.Message}", "提示", MessageBoxButton.OK, MessageBoxType.Error);
                //GlobalTools.LogMessage($"发送失败{ex.Message}");
            }
        }

        public string ForceSendCommand(string targetIP, int port, string command)
        {
            CWriteLog.Write("强制发送", $"尝试强制发送到 {targetIP}:{port}，命令: {command}");
            string response = string.Empty;

            try
            {
                // 1. 创建原始Socket
                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socket.SendTimeout = 3000; // 3秒发送超时
                socket.ReceiveTimeout = 5000; // 5秒接收超时

                IPAddress ip = IPAddress.Parse(targetIP);// 服务器IP地址
                IPEndPoint ipe = new IPEndPoint(ip, port); // 服务器端IP地址和端口号

                //socket.Bind(ipe);
                //SendData(socket, "AA550F061EB4");

                //byte[] buffer = new byte[1024];
                //socket.ReceiveTimeout = 2000; // 2秒接收超时
                //int receivedBytes = socket.Receive(buffer);

                //if (receivedBytes > 0)
                //{
                //    response = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                //    CWriteLog.Write("强制发送", $"✅ 收到响应: {response}");
                //}

                ////thread = new Thread(new ThreadStart(Receive));
                ////thread.IsBackground = true;
                ////thread.Start();

                // 2. 设置Socket选项
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.DontLinger, true);
                socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);

                // 3. 尝试连接（非阻塞）
                var endPoint = new IPEndPoint(IPAddress.Parse(targetIP), port);

                CWriteLog.Write("强制发送", $"尝试连接到 {targetIP}:{port}...");

                // 使用异步连接避免长时间阻塞
                var connectResult = socket.BeginConnect(endPoint, null, null);
                bool connected = connectResult.AsyncWaitHandle.WaitOne(2000); // 2秒连接超时

                if (connected && socket.Connected)
                {
                    socket.EndConnect(connectResult);
                    CWriteLog.Write("强制发送", $"✅ 连接成功");

                    // 4. 发送数据
                    byte[] data = HexStringToByteArray(command);
                    int sentBytes = socket.Send(data);

                    CWriteLog.Write("强制发送", $"✅ 数据发送成功，发送了 {sentBytes} 字节");

                    // 5. 尝试接收响应（可选）
                    try
                    {
                    }
                    catch
                    {
                        CWriteLog.Write("强制发送", "⚠️ 未收到响应（这是正常的）");
                    }

                    return response;
                }
                else
                {
                    CWriteLog.Write("强制发送", $"❌ 连接失败，但这可能是正常的");

                    // 6. 即使连接失败，也尝试发送数据（某些设备可能需要这样）
                    try
                    {
                        byte[] data = HexStringToByteArray(command);

                        // 使用UDP作为备选方案
                        using (var udpClient = new UdpClient())
                        {
                            udpClient.Send(data, data.Length, targetIP, port);
                            CWriteLog.Write("强制发送", $"✅ 改用UDP发送成功");
                            return "";
                        }
                    }
                    catch (Exception udpEx)
                    {
                        CWriteLog.Write("强制发送", $"⚠️ UDP发送也失败: {udpEx.Message}");
                    }

                    return "";
                }
            }
            catch (Exception ex)
            {
                CWriteLog.Write("强制发送", $"❌ 强制发送异常: {ex.Message}");
                return "";
            }
            finally
            {
                try
                {
                    socket?.Shutdown(SocketShutdown.Both);
                    socket?.Close();
                }
                catch { }
            }
        }

        private void Receive()
        {
            while (true)
            {
                try
                {
                    byte[] buffer = new byte[1024];//接受数据缓冲区 大小

                    //接收数据
                    int len = socket.Receive(buffer); //接收数据长度

                    string msg = Encoding.UTF8.GetString(buffer, 0, len);

                    //显示接收到的数据
                    //MessageBoxR.SuccessGlobal(msg, "提示", MessageBoxButton.OK, MessageBoxType.Info);
                    //GlobalTools.LogMessage("接收到数据：" + msg);
                }
                catch (Exception ex)
                {
                    //MessageBoxR.SuccessGlobal($"接收失败{ex.Message}", "提示", MessageBoxButton.OK, MessageBoxType.Error);
                    //GlobalTools.LogMessage($"接收失败{ex.Message}");
                    break;
                }
            }
        }

        /// <summary>
        /// 将十六进制字符串转换为字节数组
        /// </summary>
        /// <param name="hex"> 十六进制字符串（如"AA550F061EB4"） </param>
        /// <returns> 字节数组 </returns>
        private byte[] HexStringToByteArray(string hex)
        {
            try
            {
                // 确保字符串长度为偶数
                if (hex.Length % 2 != 0)
                {
                    throw new ArgumentException("十六进制字符串长度必须为偶数");
                }

                byte[] bytes = new byte[hex.Length / 2];
                for (int i = 0; i < hex.Length; i += 2)
                {
                    string byteString = hex.Substring(i, 2);
                    bytes[i / 2] = Convert.ToByte(byteString, 16);
                }
                return bytes;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"无效的十六进制字符串: {hex} - {ex.Message}");
            }
        }

        /// <summary>
        /// 将字节数组转换为十六进制字符串
        /// </summary>
        /// <param name="bytes"> 字节数组 </param>
        /// <returns> 十六进制字符串 </returns>
        private string ByteArrayToHexString(byte[] bytes)
        {
            StringBuilder hex = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                hex.AppendFormat("{0:X2}", b);
            }
            return hex.ToString();
        }
    }
}