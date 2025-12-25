using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Windows;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Test.Retirement.Common
{
    /// <summary>
    /// 这是一个全局工具类
    /// </summary>
    public class SerialPortTool
    {
        private Parity _Parity = 0;

        /// <summary>
        /// 校验位
        /// </summary>
        public Parity Parity
        { set { } get { return _Parity; } }

        private StopBits _StopBits = (StopBits)1;

        /// <summary>
        /// 停止位
        /// </summary>
        public StopBits StopBits
        {
            get { return _StopBits; }
            set { }
        }

        /// <summary>
        /// 串口&&是一个公共字段，用于表示和管理串口对象。通过这个字段，你可以初始化、打开、发送数据和关闭串口连接
        /// </summary>
        public SerialPort _serialPort;

        /// <summary>
        /// 初始化串口工具类
        /// </summary>
        /// <param name="portName">端口</param>
        /// <param name="baudRate">波特率</param>
        /// <param name="parity">校验位</param>
        /// <param name="dataBits">数据位</param>
        /// <param name="stopBits">停止位</param>
        public SerialPortTool(string portName, int baudRate)
        {
            _serialPort = new SerialPort(portName, baudRate, Parity, 8, StopBits);
            _serialPort.ReadTimeout = 3000;   // 读取超时1秒
            _serialPort.WriteTimeout =3000;  // 写入超时1秒
        }

        /// <summary>
        /// 打开串口
        /// </summary>
        public void Open()
        {
            if (!_serialPort.IsOpen)
            {
                _serialPort.Open();
            }
        }

        /// <summary>
        /// 关闭串口
        /// </summary>
        public void Close()
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
            }
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="data"></param>
        public void Write(byte[] buffer)
        {
            _serialPort.Write(buffer, 0, buffer.Length);
        }

        /// <summary>
        /// 字符串格式
        /// </summary>
        /// <param name="serial"></param>
        /// <param name="Head"></param>
        /// <param name="Askword"></param>
        public void CommandWord(SerialPort serial, string Head, string Askword) //带地址版，默认地址02
        {
            if (serial.IsOpen)
            {
                StringBuilder hexString = new StringBuilder();
                foreach (char c in Askword)
                {
                    int asciiValue = (int)c;
                    string HexValue = asciiValue.ToString("X2");
                    hexString.Append(HexValue);
                }
                SetData_AddressHex(Head, hexString.ToString() + "0D0A", serial);
            }
        }

        public void SetData_AddressHex(string head, string DataText, SerialPort serial)//直接发送数据，字符串转为16进制数组
        {
            string Buffer = head + DataText;
            byte[] Data = new byte[Buffer.Length / 2];
            int j = 0;
            for (int i = 0; i < Buffer.Length / 2; i++)

            {
                Data[j] = Convert.ToByte(Buffer.Substring(i * 2, 2), 16);
                j++;
            }
            serial.Write(Data, 0, Buffer.Length / 2);
        }

        /// <summary>
        /// 接收并验证数据
        /// </summary>
        /// <param name="buffer">要发送的数据缓冲区</param>
        /// <param name="data">期望接收到的数据，默认为空字符串。</param>
        /// <param name="timeout">等待接收数据的超时时间，默认为300毫秒。</param>
        /// <returns></returns>
        public (bool, string) WriteAndVerify(byte[] buffer, string data = "", int timeout = 300)
        {
            //使用_serialPort.Write方法将buffer中的数据发送到串口
            _serialPort.Write(buffer, 0, buffer.Length);
            //使用Thread.Sleep方法使当前线程暂停timeout毫秒，以便等待接收数据。
            Thread.Sleep(timeout);
            //使用_serialPort.ReadExisting方法读取串口中所有可用的数据，并将其存储在字符串str中。
            string str = _serialPort.ReadExisting();
            /*检查读取到的数据str是否与期望的数据data相等，或者data为空字符串。
                如果条件满足，返回元组(true, str)，表示数据验证成功。
                否则，返回元组(false, str)，表示数据验证失败。*/
            if (str == data || data == "")
            {
                return (true, str);
            }
            else
            {
                return (false, str);
            }
        }

        /// <summary>
        /// 发送数据，带地址和CRC
        /// </summary>
        /// <param name="head"></param>
        /// <param name="data"></param>
        /// <param name="serial"></param>
        /// <param name="HorL"></param>
        public void SetData_AddressCRC(string head, string data, SerialPort serial, string HorL)
        {
            byte[] Head = new byte[1];//帧头地址长度
            byte[] Data = new byte[data.Length / 2];//转换成16进制后的数据长度+地址长度
            byte[] CrcHex = new byte[2];//CRC16长度
            byte[] TotData = new byte[data.Length / 2 + 3];//数据总长度
            Head[0] = Convert.ToByte(head, 16); //地址字节数
            //将所有数据转换成16进制字节
            int j = 0;
            for (int i = 0; i < data.Length / 2; i++)
            {
                Data[j] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                j++;
            }
            ushort result = CRC.getCrc16ExcludeTail(Data, Data.Length);//CRC16进制校验
            string localCrc = result.ToString("x04");
            if (HorL != "H")
            {
                localCrc = localCrc.Substring(2, 2) + localCrc.Substring(0, 2);
            }
            CrcHex = StrToHexByte(localCrc.ToString());
            Array.Copy(Data, 0, TotData, 1, data.Length / 2);
            TotData[data.Length / 2 + 1] = CrcHex[0];
            TotData[data.Length / 2 + 2] = CrcHex[1];

            TotData[0] = Head[0];
            serial.Write(TotData, 0, data.Length / 2 + 3);
        }

        public string SetPercent(int p, int Imax)
        {
            if (p > 100 || p < 0)
            {
                return "";
            }
            else
            {
                string Current = "";
                double seed = (double)Imax / 100;
                try
                {
                    Current = Convert.ToString(Convert.ToInt32(seed * Convert.ToInt32(p)), 16);
                }
                catch { }
                string PCurrent = Current.PadLeft(4, '0');//四位数自动补O
                return PCurrent;
            }
        }

        /// <summary>
        ///2024/8/29 这是一个公共方法，名为 SetData_CRC，接受三个参数：
        /// </summary>
        /// <param name="data">要发送的数据，以字符串形式表示。</param>
        /// <param name="Serp">串口对象，用于发送数据。</param>
        /// <param name="HorL">一个字符串，表示CRC校验码的高低位顺序。</param>
        public void SetData_CRC(string data, SerialPort Serp, string HorL)//发送数据带CRC
        {
            //变量声明
            byte[] Data = new byte[data.Length / 2];//用于存储从字符串转换过来的字节数组。
            byte[] CrcHex = new byte[2];//用于存储CRC校验码的字节数组。
            byte[] TotData = new byte[data.Length / 2 + 2];//用于存储最终要发送的字节数组，包括数据和CRC校验码。
            //将字符串转换为字节数组
            string Buffer = data;
            int j = 0;
            for (int i = 0; i < data.Length / 2; i++)
            {
                /*将输入的字符串 data 转换为字节数组 Data。
                  使用 Substring 方法每次提取两个字符，并将其转换为字节。*/
                Data[j] = Convert.ToByte(Buffer.Substring(i * 2, 2), 16);
                j++;
            }
            //计算CRC校验码
            ushort result = CRC.getCrc16ExcludeTail(Data, Data.Length);//调用 CRC.getCrc16ExcludeTail 方法计算CRC校验码。
            string localCrc = result.ToString("x04");//将计算结果转换为4位的十六进制字符串。
            CrcHex = StrToHexByte(localCrc.ToString());//将十六进制字符串转换为字节数组 CrcHex。
            if (HorL == "H")
            {
                //如果 HorL 为 "H"，则将CRC校验码的高位放在前面。
                Array.Copy(Data, TotData, data.Length / 2);
                TotData[data.Length / 2] = CrcHex[0];
                TotData[data.Length / 2 + 1] = CrcHex[1];
                Serp.Write(TotData, 0, data.Length / 2 + 2);
            }
            else
            {
                //否则，将CRC校验码的低位放在前面。
                //将数据和CRC校验码合并到 TotData 数组中。
                //通过串口对象 Serp 发送最终的字节数组 TotData。
                Array.Copy(Data, TotData, data.Length / 2);
                TotData[data.Length / 2] = CrcHex[1];
                TotData[data.Length / 2 + 1] = CrcHex[0];
                Serp.Write(TotData, 0, data.Length / 2 + 2);
            }
        }

        /// <summary>
        /// 将十六进制字符串转换为字节数组 CrcHex。 接受一个字符串参数 hexString，并返回一个字节数组
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        private static byte[] StrToHexByte(string hexString)
        {
            //检查输入的十六进制字符串的长度是否为偶数。如果不是偶数，则在字符串末尾添加一个字符 "0"，
            //使其长度变为偶数。这是因为每个字节需要两个十六进制字符来表示
            if ((hexString.Length % 2) != 0)
            {
                hexString += "0";
            }
            //根据十六进制字符串的长度，初始化一个字节数组 returnBytes，其长度为 hexString.Length / 2。
            byte[] returnBytes = new byte[hexString.Length / 2];
            //使用一个 for 循环遍历 returnBytes 数组。
            // 在每次循环中，使用 Substring 方法从 hexString 中提取两个字符（表示一个字节），
            // 然后使用 Convert.ToByte 方法将这两个字符转换为字节，并存储在 returnBytes 数组中。
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            //返回转换后的字节数组 returnBytes
            return returnBytes;
        }

        /// <summary>
        /// 2024/8/30
        /// 注：说明其功能是将16进制字节转换为16进制字符串
        /// 读取串口返回的数据并转换为字符串
        /// </summary>
        /// <param name="serial"></param>
        /// <returns></returns>
        public string GetHexDataToString(SerialPort serial)  //16进制字节转换成为16进制字符串
        {
            try
            {
                //使当前线程暂停50毫秒，可能是为了等待串口数据完全到达。
                Thread.Sleep(50);
                //获取串口缓冲区中可读的字节数，并将其存储在 ByteLength 变量中。
                int ByteLength = serial.BytesToRead;
                //根据可读字节数创建一个字节数组 buffer
                byte[] buffer = new byte[ByteLength];
                //串口读取数据到 buffer 数组中，从索引0开始，读取 buffer.Length 个字节
                serial.Read(buffer, 0, buffer.Length);
                //使用 BitConverter.ToString 方法将字节数组转换为16进制字符串，每个字节之间用 "-" 分隔。
                //使用 Replace 方法去掉 "-"，使字符串成为连续的16进制字符串。
                string HexString = BitConverter.ToString(buffer).Replace("-", "");
                //返回转换后的16进制字符串。
                return HexString;
            }
            catch { return ""; }
        }

        /// <summary>
        /// 只发送 不校验
        /// </summary>
        /// <param name="s">不需要前面地址</param>
        /// <param name="DataText"></param>
        /// <param name="serial"></param>
        public void SetData_Hex(string s, string DataText, SerialPort serial)//直接发送数据，字符串转为16进制数组
        {
            byte[] Data = new byte[(s.Length + DataText.Length) / 2];
            string Buffer = s + DataText;
            int j = 0;
            for (int i = 0; i < (s.Length + DataText.Length) / 2; i++)
            {
                Data[j] = Convert.ToByte(Buffer.Substring(i * 2, 2), 16);
                j++;
            }
            serial.Write(Data, 0, (s.Length + DataText.Length) / 2);
        }

        public static string HexHorL(string data, string HorL)
        {
            byte[] Data = new byte[data.Length / 2];//用于存储从字符串转换过来的字节数组。
            byte[] TotData = new byte[data.Length / 2 + 2];//用于存储最终要发送的字节数组，包括数据和CRC校验码。
            byte[] CrcHex = new byte[2];//用于存储CRC校验码的字节数组。
            string str = string.Empty;
            //计算CRC校验码
            ushort result = CRC.getCrc16ExcludeTail(Data, Data.Length);//调用 CRC.getCrc16ExcludeTail 方法计算CRC校验码。
            string localCrc = result.ToString("x04");//将计算结果转换为4位的十六进制字符串。
            CrcHex = StrToHexByte(localCrc.ToString());//将十六进制字符串转换为字节数组 CrcHex。
            if (HorL == "H")
            {
                //如果 HorL 为 "H"，则将CRC校验码的高位放在前面。
                Array.Copy(Data, TotData, data.Length / 2);
                TotData[data.Length / 2] = CrcHex[0];
                TotData[data.Length / 2 + 1] = CrcHex[1];
                //Serp.Write(TotData, 0, data.Length / 2 + 2);
                str = BitConverter.ToString(TotData);
            }
            else
            {
                //否则，将CRC校验码的低位放在前面。
                //将数据和CRC校验码合并到 TotData 数组中。
                //通过串口对象 Serp 发送最终的字节数组 TotData。
                Array.Copy(Data, TotData, data.Length / 2);
                TotData[data.Length / 2] = CrcHex[1];
                TotData[data.Length / 2 + 1] = CrcHex[0];
                //Serp.Write(TotData, 0, data.Length / 2 + 2);
                str = System.Text.Encoding.UTF8.GetString(TotData);
            }
            return str;
        }

        #region 添加校验位

        // CRC-16/MODBUS 查表（完整表）
        private static readonly ushort[] CrcTable =
        {
        0x0000, 0xC0C1, 0xC181, 0x0140, 0xC301, 0x03C0, 0x0280, 0xC241,
        0xC601, 0x06C0, 0x0780, 0xC741, 0x0500, 0xC5C1, 0xC481, 0x0440,
        0xCC01, 0x0CC0, 0x0D80, 0xCD41, 0x0F00, 0xCFC1, 0xCE81, 0x0E40,
        0x0A00, 0xCAC1, 0xCB81, 0x0B40, 0xC901, 0x09C0, 0x0880, 0xC841,
        0xD801, 0x18C0, 0x1980, 0xD941, 0x1B00, 0xDBC1, 0xDA81, 0x1A40,
        0x1E00, 0xDEC1, 0xDF81, 0x1F40, 0xDD01, 0x1DC0, 0x1C80, 0xDC41,
        0x1400, 0xD4C1, 0xD581, 0x1540, 0xD701, 0x17C0, 0x1680, 0xD641,
        0xD201, 0x12C0, 0x1380, 0xD341, 0x1100, 0xD1C1, 0xD081, 0x1040,
        0xF001, 0x30C0, 0x3180, 0xF141, 0x3300, 0xF3C1, 0xF281, 0x3240,
        0x3600, 0xF6C1, 0xF781, 0x3740, 0xF501, 0x35C0, 0x3480, 0xF441,
        0x3C00, 0xFCC1, 0xFD81, 0x3D40, 0xFF01, 0x3FC0, 0x3E80, 0xFE41,
        0xFA01, 0x3AC0, 0x3B80, 0xFB41, 0x3900, 0xF9C1, 0xF881, 0x3840,
        0x2800, 0xE8C1, 0xE981, 0x2940, 0xEB01, 0x2BC0, 0x2A80, 0xEA41,
        0xEE01, 0x2EC0, 0x2F80, 0xEF41, 0x2D00, 0xEDC1, 0xEC81, 0x2C40,
        0xE401, 0x24C0, 0x2580, 0xE541, 0x2700, 0xE7C1, 0xE681, 0x2640,
        0x2200, 0xE2C1, 0xE381, 0x2340, 0xE101, 0x21C0, 0x2080, 0xE041,
        0xA001, 0x60C0, 0x6180, 0xA141, 0x6300, 0xA3C1, 0xA281, 0x6240,
        0x6600, 0xA6C1, 0xA781, 0x6740, 0xA501, 0x65C0, 0x6480, 0xA441,
        0x6C00, 0xACC1, 0xAD81, 0x6D40, 0xAF01, 0x6FC0, 0x6E80, 0xAE41,
        0xAA01, 0x6AC0, 0x6B80, 0xAB41, 0x6900, 0xA9C1, 0xA881, 0x6840,
        0x7800, 0xB8C1, 0xB981, 0x7940, 0xBB01, 0x7BC0, 0x7A80, 0xBA41,
        0xBE01, 0x7EC0, 0x7F80, 0xBF41, 0x7D00, 0xBDC1, 0xBC81, 0x7C40,
        0xB401, 0x74C0, 0x7580, 0xB541, 0x7700, 0xB7C1, 0xB681, 0x7640,
        0x7200, 0xB2C1, 0xB381, 0x7340, 0xB101, 0x71C0, 0x7080, 0xB041,
        0x5000, 0x90C1, 0x9181, 0x5140, 0x9301, 0x53C0, 0x5280, 0x9241,
        0x9601, 0x56C0, 0x5780, 0x9741, 0x5500, 0x95C1, 0x9481, 0x5440,
        0x9C01, 0x5CC0, 0x5D80, 0x9D41, 0x5F00, 0x9FC1, 0x9E81, 0x5E40,
        0x5A00, 0x9AC1, 0x9B81, 0x5B40, 0x9901, 0x59C0, 0x5880, 0x9841,
        0x8801, 0x48C0, 0x4980, 0x8941, 0x4B00, 0x8BC1, 0x8A81, 0x4A40,
        0x4E00, 0x8EC1, 0x8F81, 0x4F40, 0x8D01, 0x4DC0, 0x4C80, 0x8C41,
        0x4400, 0x84C1, 0x8581, 0x4540, 0x8701, 0x47C0, 0x4680, 0x8641,
        0x8201, 0x42C0, 0x4380, 0x8341, 0x4100, 0x81C1, 0x8081, 0x4040
    };

        /// <summary>
        /// 计算Modbus CRC16校验码
        /// </summary>
        /// <param name="hexCode">十六进制命令字符串（如"5AA50B"或"5A A5 0B"）</param>
        /// <param name="byteOrder">
        /// 字节序选项："H"=高位在前（如84 AA），"L"=低位在前（如AA 84）
        /// </param>
        /// <returns>包含两个字节的数组</returns>
        /// <summary>
        /// 计算并返回原始数据与CRC合并的连续十六进制字符串
        /// </summary>
        /// <param name="hexCode">输入命令（如"5AA50B"）</param>
        /// <param name="byteOrder">字节序："H"=高位在前，"L"=低位在前</param>
        /// <returns>合并后的连续十六进制字符串（如"5AA50B446B"）</returns>
        public static string GetCombinedHex(string hexCode, string byteOrder)
        {
            // 解析输入数据
            byte[] data = ParseHexString(hexCode);

            // 计算CRC
            ushort crc = ComputeCrc(data);
            byte[] crcBytes = (byteOrder == "H") ?
                ToHighFirst(crc) :
                ToLowFirst(crc);

            // 合并原始数据与CRC
            byte[] combined = data.Concat(crcBytes).ToArray();

            // 转换为连续十六进制字符串
            return BitConverter.ToString(combined).Replace("-", "").ToUpper();
        }

        /// <summary>
        /// 解析十六进制字符串为字节数组（自动处理空格）
        /// </summary>
        private static byte[] ParseHexString(string hexString)
        {
            string cleanHex = hexString.Replace(" ", "");
            if (cleanHex.Length % 2 != 0)
                throw new ArgumentException("无效的十六进制字符串长度");

            return Enumerable.Range(0, cleanHex.Length / 2)
                .Select(i => Convert.ToByte(cleanHex.Substring(i * 2, 2), 16))
                .ToArray();
        }

        /// <summary>
        /// 计算CRC16/MODBUS值
        /// </summary>
        private static ushort ComputeCrc(byte[] data)
        {
            ushort crc = 0xFFFF;
            foreach (byte b in data)
            {
                byte index = (byte)(crc ^ b);
                crc = (ushort)((crc >> 8) ^ CrcTable[index]);
            }
            return crc;
        }

        /// <summary>
        /// 高位在前格式
        /// </summary>
        private static byte[] ToHighFirst(ushort crc) => new byte[]
        {
        (byte)(crc >> 8),   // 高字节
        (byte)(crc & 0xFF)  // 低字节
        };

        /// <summary>
        /// 低位在前格式
        /// </summary>
        private static byte[] ToLowFirst(ushort crc) => new byte[]
        {
        (byte)(crc & 0xFF), // 低字节
        (byte)(crc >> 8)    // 高字节
        };

        #endregion 添加校验位
    }
}