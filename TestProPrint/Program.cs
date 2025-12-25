using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestProPrint.Common;

namespace TestProPrint
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        private static void Main()
        {
            CWriteLog.Write("进入系统", $"进入系统");
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);

            //获取当前进程
            Process current = Process.GetCurrentProcess();
            CWriteLog.Write("进入系统", $"{current.ProcessName}");

            //获取所有与当前进程名称相同的进程
            Process[] processArr = Process.GetProcessesByName(current.ProcessName);
            foreach (Process process in processArr)
            {
                //和当前进程路径相同但ID不同
                if (process.MainModule.FileName == current.MainModule.FileName && process.Id != current.Id)
                {
                    //显示已打开的程序窗口，可搜索ShowWindowAsync的更多参数
                    ShowWindowAsync(process.MainWindowHandle, 1);

                    //将窗口放置最前端
                    SetForegroundWindow(process.MainWindowHandle);
                    CWriteLog.Write("退出系统", $"{current.ProcessName}");

                    //退出当前程序/进程
                    return;
                }
            }
            CWriteLog.Write("进入系统", $"{current.ProcessName}");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            CWriteLog.Write("进入系统", $"准备启动了");
            Application.Run(new Form1());
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs ex)
        {
            var result = MessageBox.Show($"系统发生错误,您需要退出系统吗？", "异常", MessageBoxButtons.YesNo);
            CWriteLog.Write("错误消息", $"系统发生错误:{ex.Exception.Message}" + "\r\n");
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        [DllImport("User32.dll")]
        private static extern bool ShowWindowAsync(IntPtr hWnd, int cmdShow);

        [DllImport("User32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
    }
}