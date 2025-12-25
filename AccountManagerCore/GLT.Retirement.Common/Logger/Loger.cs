using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.Common.CfgHelper;

namespace Test.Retirement.Common.Logger
{
    /// <summary>
    /// 本地日志文件
    /// </summary>
    public class Loger
    {
        private static string LogFilePath = AppSettings.Configuration["LogSetting:LogFilePath"];
        private static string LogIsWrite = AppSettings.Configuration["LogSetting:LogIsWrite"];

        public Loger(string LogFilePath)
        {
            mLogs = new List<string>();
        }

        private static Loger mLog = null;
        private List<string> mLogs;

        /// <summary>
        /// 获取日志等级
        /// </summary>
        /// <param name="LogLevel"></param>
        /// <returns></returns>
        public static Loger GetCurent()
        {
            if (mLog != null)
            {
                return mLog;
            }
            mLog = new Loger(LogFilePath);
            return mLog;
        }
        /// <summary>
        /// 记录本地日志
        /// </summary>
        /// <param name="type">日志类型</param>
        /// <param name="msg">日志内容</param>
        private void Log(string LogLevel, string type, string msg)
        {
            if (string.IsNullOrWhiteSpace(LogFilePath))
            {
                LogFilePath = AppContext.BaseDirectory;
            }
            if (!Directory.Exists(LogFilePath))
                Directory.CreateDirectory(LogFilePath);
            if (string.IsNullOrWhiteSpace(LogIsWrite))
            {
                return;
            }
            if (LogIsWrite.ToLower() == "true")
            {
                mLogs.Insert(0, string.Format("{0}\t{1}", type, msg));
                try
                {
                    string time = DateTime.Now.ToString("yyyyMMddHH");
                    string name = "Log-" + time + ".txt";
                    string filename = Path.Combine(LogFilePath, name);
                    if (File.Exists(filename))
                    {
                        FileStream fs = new FileStream(filename, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                        using (StreamWriter sr = new StreamWriter(fs))
                        {
                            lock (mLogs)
                            {
                                for (int i = mLogs.Count - 1; i >= 0; i--)
                                {
                                    sr.WriteLine($" [{LogLevel}] [{DateTime.Now.ToString("HH:mm:ss")}]  " + mLogs[i]);
                                    mLogs.RemoveAt(i);
                                }
                            }
                        }
                    }
                    else
                    {
                        using (FileStream fs = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                        {
                            using (StreamWriter sr = new StreamWriter(fs))
                            {
                                lock (mLogs)
                                {
                                    for (int i = mLogs.Count - 1; i >= 0; i--)
                                    {
                                        sr.WriteLine($" [{LogLevel}] [{DateTime.Now.ToString("HH:mm:ss")}]  " + mLogs[i]);
                                        mLogs.RemoveAt(i);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception) { }
                finally
                {
                    mLog = null;
                }
            }
        }
        /// <summary>
        /// 记录错误日志
        /// </summary>
        /// <param name="throwMsg"></param>
        /// <param name="exception"></param>
        public void ErrorInfo(string throwMsg, Exception exception)
        {
            Log(LogLevel.Error.ToString(), throwMsg, WriteLog("", exception));
        }
        /// <summary>
        /// 记录普通信息
        /// </summary>
        /// <param name="type"></param>
        /// <param name="msg"></param>
        public void Information(string type, string msg)
        {
            Log(LogLevel.Information.ToString(),type, msg);
        }

        /// <summary>
        /// 自定义返回格式
        /// </summary>
        /// <param name="throwMsg"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        private string WriteLog(string throwMsg, Exception ex)
        {
            return string.Format("\r\n【自定义错误】：{0} \r\n【异常类型】：{1} \r\n【异常信息】：{2} \r\n【堆栈调用】：{3}", new object[] { throwMsg,
                ex.GetType().Name, ex.Message, ex.StackTrace });
        }
        /// <summary>
        /// 日志记录到数据库
        /// </summary>
        /// <param name="type"></param>
        /// <param name="MSg"></param>
        private void WriteLogBySQL(string type, string MSg)
        {
            //首先判断是否可以写日志
            //然后直接写入数据库
            
        }
        private enum LogLevel
        {
            Trace = 0,
            Debug = 1,
            Information = 2,
            Warning = 3,
            Error = 4,
            Critical = 5,
            SQLInfo = 6,
            SQLError = 7,
        }
    }
}
