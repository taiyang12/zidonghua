using Seagull.BarTender.Print;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestProPrint.Common;

namespace TestProPrint
{
    public partial class Form1 : Form
    {
        public static string path = Application.StartupPath + @"\Model";

        public static DirectoryInfo direct = new DirectoryInfo(path);

        public FileInfo[] fileInfo = direct.GetFiles();

        public List<string> filesList = new List<string>();

        public Engine engine = new Engine();

        public LabelFormatDocument format = null;

        private HttpTools httpTools;

        private string MOCODE = String.Empty;

        private string SNCODE = String.Empty;

        public Form1()
        {
            InitializeComponent();
            CWriteLog.Write("Form1", $"Form1启动");
            PrintBtn.Enabled = true;
            httpTools = new HttpTools();
            CWriteLog.Write("Form1", $"构造函数执行完毕");
        }
    }
}