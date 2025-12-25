using System.Net;
using System.Net.Sockets;
using System.Text;
using static NPOI.HSSF.Util.HSSFColor;

namespace TestPro.Common
{
    public class TcpServerService
    {
        private readonly object lockObject = new object();

        private TcpListener? _listener;//这个应该是废弃了

        private TcpListener? tcpListener;

        private CancellationTokenSource? _cancellationTokenSource;

        private bool _isRunning = false;

        private TcpClient? _currentClient;

        private bool isListening = false;

        private Thread? serverThread;

        private string? _currentClientInfo;

        private string lastClientResponse = string.Empty;

        public event Action<string>? ClientConnected;

        public event Action<string>? MessageReceived;

        public event Action<string>? ErrorOccurred;

        public bool IsRunning => _isRunning;

        public void StartServer(string ipAddress, int port)
        {
            if (_isRunning)
            {
                throw new InvalidOperationException("TCP服务器已经在运行");
            }

            try
            {
                _cancellationTokenSource = new CancellationTokenSource();
                _isRunning = true;

                IPAddress localAddr = IPAddress.Parse(ipAddress);
                _listener = new TcpListener(localAddr, port);
                _listener.Start();
                CWriteLog.Write("TCP监听返回", $"TCP服务器已启动，监听 {ipAddress}:{port}");

                // 开始接受客户端连接
                Thread acceptThread = new Thread(() => AcceptClients(_cancellationTokenSource!.Token));
                acceptThread.IsBackground = true;
                acceptThread.Start();
            }
            catch (Exception ex)
            {
                _isRunning = false;
                OnErrorOccurred($"启动TCP服务器失败: {ex.Message}");
                throw;
            }
        }

        public void StopServer()
        {
            if (!_isRunning)
                return;

            try
            {
                _cancellationTokenSource?.Cancel();
                _listener?.Stop();
                _isRunning = false;
                OnMessageReceived("TCP服务器已停止");
            }
            catch (Exception ex)
            {
                OnErrorOccurred($"停止TCP服务器时出错: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取当前连接的客户端信息
        /// </summary>
        /// <returns> 客户端信息字符串，如果没有连接则返回null </returns>
        public string? CurrentClientInfo()
        {
            return _currentClientInfo;
        }

        /// <summary>
        /// 获取当前客户端的IP地址
        /// </summary>
        /// <returns> IP地址字符串，如果没有连接则返回null </returns>
        public string? GetClientIPAddress()
        {
            if (_currentClientInfo == null)
                return null;

            var parts = _currentClientInfo.Split(':');
            return parts.Length > 0 ? parts[0] : null;
        }

        /// <summary>
        /// 获取当前客户端的端口号
        /// </summary>
        /// <returns> 端口号字符串，如果没有连接则返回null </returns>
        public string? GetClientPort()
        {
            if (_currentClientInfo == null)
                return null;

            var parts = _currentClientInfo.Split(':');
            return parts.Length > 1 ? parts[1] : null;
        }

        /// <summary>
        /// 获取当前客户端的IP地址和端口号
        /// </summary>
        /// <returns> 包含IP地址和端口号的元组，如果没有连接则返回null </returns>
        public (string ip, string port)? GetClientIPAndPort()
        {
            if (_currentClientInfo == null)
                return null;

            var parts = _currentClientInfo.Split(':');
            if (parts.Length >= 2)
                return (parts[0], parts[1]);

            return null;
        }

        /// <summary>
        /// 发送文本命令到目标服务器
        /// </summary>
        /// <param name="targetIP"> 目标服务器IP地址 </param>
        /// <param name="port"> 目标服务器端口 </param>
        /// <param name="textCommand"> 要发送的文本命令 </param>
        /// <returns> 服务器响应 </returns>
        public string SendTextCommand(string targetIP, int port, string textCommand)
        {
            // 参数验证
            if (string.IsNullOrWhiteSpace(targetIP))
                throw new ArgumentException("目标IP地址不能为空", nameof(targetIP));

            if (port <= 0 || port > 65535)
                throw new ArgumentException("端口号必须在1-65535范围内", nameof(port));

            if (string.IsNullOrWhiteSpace(textCommand))
                throw new ArgumentException("文本命令不能为空", nameof(textCommand));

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
                    throw new Exception($"无法连接到目标服务器 {targetIP}:{port}");
                }

                stream = client.GetStream();

                // 将文本命令转换为UTF-8字节数组
                byte[] commandBytes = Encoding.UTF8.GetBytes(textCommand);
                stream.Write(commandBytes, 0, commandBytes.Length);

                // 接收响应
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);

                if (bytesRead == 0)
                {
                    throw new Exception("服务器未返回任何数据");
                }

                string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"发送文本命令失败: {ex.Message}");
            }
            finally
            {
                stream?.Close();
                client?.Close();
            }
        }

        public bool StartTcpServer(string ipAddress, int port, string hexCommand)
        {
            try
            {
                // 创建TCP监听器
                IPAddress ipAddr = IPAddress.Parse(ipAddress);
                tcpListener = new TcpListener(ipAddr, port);
                tcpListener.Start();

                isListening = true;

                CWriteLog.Write("TCP监听", $"TCP服务器已启动，正在监听 {ipAddress}:{port}");

                // 启动服务器线程
                serverThread = new Thread(ListenForClients)
                {
                    IsBackground = true
                };
                serverThread.Start(hexCommand);
                return true;
            }
            catch (Exception ex)
            {
                CWriteLog.Write("TCP监听", $"启动服务器失败: {ex.Message}");
                return false;
            }
        }

        protected virtual void OnClientConnected(string clientInfo)
        {
            ClientConnected?.Invoke(clientInfo);
        }

        protected virtual void OnMessageReceived(string message)
        {
            MessageReceived?.Invoke(message);
        }

        protected virtual void OnErrorOccurred(string error)
        {
            ErrorOccurred?.Invoke(error);
        }

        private void ListenForClients(object? parameter)
        {
            string hexCommand = parameter as string ?? "AA 55 0F 06 1E B4"; // 默认命令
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

                            // 处理客户端消息
                            HandleClientMessage(tcpClient, clientInfo, hexCommand);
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
                    break;
                }
                catch (Exception ex)
                {
                    if (isListening) // 只有在仍在监听时才记录错误
                    {
                        CWriteLog.Write("TCP监听", $"监听客户端时发生错误: {ex.Message}");
                    }
                    break;
                }
            }
        }

        private void HandleClientMessage(TcpClient tcpClient, string clientInfo, string hexCommand)
        {
            try
            {
                NetworkStream stream = tcpClient.GetStream();
                byte[] buffer = new byte[4096];

                // 获取客户端的详细IP和端口信息
                var clientEndPoint = tcpClient.Client.RemoteEndPoint as IPEndPoint;
                string clientIP = clientEndPoint?.Address.ToString() ?? "未知";
                int clientPort = clientEndPoint?.Port ?? 0;

                CWriteLog.Write("TCP监听", $"客户端详细信息 - IP: {clientIP}, 端口: {clientPort}");

                // 主动向客户端发送指定的hex消息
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
                        break;
                    }

                    if (stream.DataAvailable)
                    {
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            // 客户端返回的是字符串，不是hex
                            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            CWriteLog.Write("TCP监听", $"收到客户端 {clientInfo} 的字符串响应: {response}");
                            responseReceived = true;
                        }
                    }
                    else
                    {
                        Thread.Sleep(50);
                    }
                }

                // 继续处理其他可能的消息
                while (tcpClient.Connected && isListening)
                {
                    if (stream.DataAvailable)
                    {
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            CWriteLog.Write("TCP监听", $"收到来自 {clientInfo} 的额外消息: {message}");

                            // 发送确认回复
                            string confirmResponse = $"服务器已收到消息: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                            byte[] responseData = Encoding.UTF8.GetBytes(confirmResponse);
                            stream.Write(responseData, 0, responseData.Length);
                        }
                    }
                    else
                    {
                        Thread.Sleep(50);
                    }
                }
            }
            catch (Exception ex)
            {
                CWriteLog.Write("TCP监听", $"处理客户端 {clientInfo} 消息时发生错误: {ex.Message}");
            }
            finally
            {
                CWriteLog.Write("TCP监听", $"客户端 {clientInfo} 断开连接");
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
                CWriteLog.Write("TCP监听", $"解析hex字符串失败: {ex.Message}");
                return new byte[0]; // 返回空字节数组
            }
        }

        private void AcceptClients(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested && _isRunning)
            {
                try
                {
                    TcpClient client = _listener!.AcceptTcpClient();
                    Thread clientThread = new Thread(() => HandleClient(client, cancellationToken));
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
                catch (ObjectDisposedException)
                {
                    // 监听器已被释放，正常退出
                    break;
                }
                catch (Exception ex)
                {
                    if (!cancellationToken.IsCancellationRequested)
                    {
                        OnErrorOccurred($"接受客户端连接时出错: {ex.Message}");
                    }
                }

                Thread.Sleep(100);
            }
        }

        private void HandleClient(TcpClient client, CancellationToken cancellationToken)
        {
            string clientInfo = $"{((IPEndPoint)client.Client.RemoteEndPoint).Address}:{((IPEndPoint)client.Client.RemoteEndPoint).Port}";
            CWriteLog.Write("TCP监听", $"监听到{((IPEndPoint)client.Client.RemoteEndPoint).Address}:{((IPEndPoint)client.Client.RemoteEndPoint).Port}");

            // 设置当前客户端信息
            _currentClient = client;
            _currentClientInfo = clientInfo;

            OnClientConnected($"客户端连接: {clientInfo}");

            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] buffer = new byte[1024];

                    while (!cancellationToken.IsCancellationRequested && client.Connected)
                    {
                        if (stream.DataAvailable)
                        {
                            int bytesRead = stream.Read(buffer, 0, buffer.Length);
                            if (bytesRead == 0)
                                break;

                            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            OnMessageReceived($"来自 {clientInfo}: {message}");

                            // 可以在这里添加响应逻辑 string response = "命令已接收"; byte[] responseBytes =
                            // Encoding.UTF8.GetBytes(response); stream.Write(responseBytes, 0, responseBytes.Length);
                        }

                        Thread.Sleep(100);
                    }
                }
            }
            catch (Exception ex)
            {
                if (!cancellationToken.IsCancellationRequested)
                {
                    OnErrorOccurred($"处理客户端 {clientInfo} 时出错: {ex.Message}");
                }
            }
            finally
            {
                // 清除当前客户端信息
                _currentClient = null;
                _currentClientInfo = null;
                OnMessageReceived($"客户端断开连接: {clientInfo}");
            }
        }
    }
}