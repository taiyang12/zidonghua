using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.Common;

namespace TestPro.Common
{
    /// <summary>
    /// 使用封闭类提高性能
    /// </summary>
    public sealed class SerialPortSingleton
    {
        public SerialPort _serialPort;

        // 线程锁
        private static readonly object _lock = new object();

        //静态私有实例（volatile确保多线程下的可见性）
        private static volatile SerialPortSingleton _instance;

        private Parity _Parity = 0;

        private StopBits _StopBits = (StopBits)1;

        private SerialPortSingleton()
        {
            // 必须私有化 阻止外部new
        }

        //获取单例实例
        public static SerialPortSingleton Instance
        {
            get
            {
                // 双重检查锁定（线程安全且高效）
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new SerialPortSingleton();
                        }
                    }
                }
                return _instance;
            }
        }

        public Parity Parity
        { set { } get { return _Parity; } }

        public StopBits StopBits
        {
            get { return _StopBits; }
            set { }
        }

        public static string HexHorL(string data, string HorL)
        {
            byte[] Data = new byte[data.Length / 2];
            byte[] TotData = new byte[data.Length / 2 + 2];
            byte[] CrcHex = new byte[2];
            string str = string.Empty;
            ushort result = CRC.getCrc16ExcludeTail(Data, Data.Length);
            string localCrc = result.ToString("x04");
            CrcHex = StrToHexByte(localCrc.ToString());
            if (HorL == "H")
            {
                Array.Copy(Data, TotData, data.Length / 2);
                TotData[data.Length / 2] = CrcHex[0];
                TotData[data.Length / 2 + 1] = CrcHex[1];
                str = BitConverter.ToString(TotData);
            }
            else
            {
                Array.Copy(Data, TotData, data.Length / 2);
                TotData[data.Length / 2] = CrcHex[1];
                TotData[data.Length / 2 + 1] = CrcHex[0];
                str = System.Text.Encoding.UTF8.GetString(TotData);
            }
            return str;
        }

        // 4. 新增：初始化串口参数（替代原构造函数的参数传递）
        /// <summary>
        /// 初始化串口参数（需在使用前调用）
        /// </summary>
        /// <param name="portName"> 端口 </param>
        /// <param name="baudRate"> 波特率 </param>
        /// <param name="dataBits"> 数据位（默认8） </param>
        public void Init(string portName, int baudRate, int dataBits = 8)
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close(); // 关闭已打开的串口
            }
            _serialPort = new SerialPort(portName, baudRate, Parity, dataBits, StopBits);
            _serialPort.ReadTimeout = 3000;
            _serialPort.WriteTimeout = 3000;
        }

        // 以下为原有方法（保持不变）
        public void Open()
        {
            try
            {
                if (_serialPort != null && !_serialPort.IsOpen)
                {
                    _serialPort.Open();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Close()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
            }
        }

        public void Write(byte[] buffer)
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Write(buffer, 0, buffer.Length);
            }
        }

        public void CommandWord(SerialPort serial, string Head, string Askword)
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

        public void SetData_AddressHex(string head, string DataText, SerialPort serial)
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

        public (bool, string) WriteAndVerify(byte[] buffer, string data = "", int timeout = 300)
        {
            if (_serialPort == null || !_serialPort.IsOpen)
                return (false, "串口未初始化或未打开");

            _serialPort.Write(buffer, 0, buffer.Length);
            Thread.Sleep(timeout);
            string str = _serialPort.ReadExisting();
            return (str == data || data == "", str);
        }

        public void SetData_AddressCRC(string head, string data, SerialPort serial, string HorL)
        {
            byte[] Head = new byte[1];
            byte[] Data = new byte[data.Length / 2];
            byte[] CrcHex = new byte[2];
            byte[] TotData = new byte[data.Length / 2 + 3];
            Head[0] = Convert.ToByte(head, 16);
            int j = 0;
            for (int i = 0; i < data.Length / 2; i++)
            {
                Data[j] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                j++;
            }
            ushort result = CRC.getCrc16ExcludeTail(Data, Data.Length);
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
                string PCurrent = Current.PadLeft(4, '0');
                return PCurrent;
            }
        }

        public void SetData_CRC(string data, SerialPort Serp, string HorL)
        {
            byte[] Data = new byte[data.Length / 2];
            byte[] CrcHex = new byte[2];
            byte[] TotData = new byte[data.Length / 2 + 2];
            string Buffer = data;
            int j = 0;
            for (int i = 0; i < data.Length / 2; i++)
            {
                Data[j] = Convert.ToByte(Buffer.Substring(i * 2, 2), 16);
                j++;
            }
            ushort result = CRC.getCrc16ExcludeTail(Data, Data.Length);
            string localCrc = result.ToString("x04");
            CrcHex = StrToHexByte(localCrc.ToString());
            if (HorL == "H")
            {
                Array.Copy(Data, TotData, data.Length / 2);
                TotData[data.Length / 2] = CrcHex[0];
                TotData[data.Length / 2 + 1] = CrcHex[1];
                Serp.Write(TotData, 0, data.Length / 2 + 2);
            }
            else
            {
                Array.Copy(Data, TotData, data.Length / 2);
                TotData[data.Length / 2] = CrcHex[1];
                TotData[data.Length / 2 + 1] = CrcHex[0];
                Serp.Write(TotData, 0, data.Length / 2 + 2);
            }
        }

        public string GetHexDataToString(SerialPort serial)
        {
            try
            {
                Thread.Sleep(50);
                int ByteLength = serial.BytesToRead;
                byte[] buffer = new byte[ByteLength];
                serial.Read(buffer, 0, buffer.Length);
                string HexString = BitConverter.ToString(buffer).Replace("-", "");
                return HexString;
            }
            catch { return ""; }
        }

        public void SetData_Hex(string s, string DataText, SerialPort serial)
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

        private static byte[] StrToHexByte(string hexString)
        {
            if ((hexString.Length % 2) != 0)
            {
                hexString += "0";
            }
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            return returnBytes;
        }

        #region 添加校验位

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

        public static string GetCombinedHex(string hexCode, string byteOrder)
        {
            byte[] data = ParseHexString(hexCode);
            ushort crc = ComputeCrc(data);
            byte[] crcBytes = (byteOrder == "H") ?
                ToHighFirst(crc) :
                ToLowFirst(crc);
            byte[] combined = data.Concat(crcBytes).ToArray();
            return BitConverter.ToString(combined).Replace("-", "").ToUpper();
        }

        private static byte[] ParseHexString(string hexString)
        {
            string cleanHex = hexString.Replace(" ", "");
            if (cleanHex.Length % 2 != 0)
                throw new ArgumentException("无效的十六进制字符串长度");

            return Enumerable.Range(0, cleanHex.Length / 2)
                .Select(i => Convert.ToByte(cleanHex.Substring(i * 2, 2), 16))
                .ToArray();
        }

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

        private static byte[] ToHighFirst(ushort crc) => new byte[]
        {
            (byte)(crc >> 8),
            (byte)(crc & 0xFF)
        };

        private static byte[] ToLowFirst(ushort crc) => new byte[]
        {
            (byte)(crc & 0xFF),
            (byte)(crc >> 8)
        };

        #endregion 添加校验位
    }
}