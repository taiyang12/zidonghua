using System;
using System.Configuration;
using System.IO;
using System.Text;

namespace TestProPrint.Common
{
    public class CWriteLog
    {
        public static async void Write(string sType, string sLog)
        {
            try
            {
                using (FileStream fs = new FileStream(CreateLogFile(), FileMode.Append, FileAccess.Write, FileShare.None))
                {
                    byte[] bytLog = Encoding.Default.GetBytes(DateTime.Now.ToString() + "：\r\n" + sType + "\r\n" + sLog + "\r\n");
                    await fs.WriteAsync(bytLog, 0, bytLog.Length);
                    fs.Close();
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// 生成文件名称和路径，在当前目录下的log
        /// </summary>
        /// <returns> </returns>
        private static string CreateLogFile()
        {
            //string sPath = AppDomain.CurrentDomain.BaseDirectory;
            string sPath = ConfigurationManager.AppSettings["LogFilePath"].ToString();
            string sFile = DateTime.Now.ToString("yyyyMMddHH") + ".txt";
            if (!Directory.Exists(sPath))
            {
                Directory.CreateDirectory(sPath);
            }

            //删除30天以前的日志
            string sOldFile = DateTime.Now.AddDays(-30).ToString("yyyyMMddHH") + ".txt";
            if (File.Exists(sPath + "\\" + sOldFile))
            {
                File.Delete(sPath + "\\" + sOldFile);
            }
            return sPath + "\\" + sFile;
        }
    }
}