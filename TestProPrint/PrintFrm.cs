using Newtonsoft.Json;
using Seagull.BarTender.Print;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using TestProPrint.Common;
using TestProPrint.Model;

namespace TestProPrint
{
    public partial class PrintFrm : Form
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

        public PrintFrm()
        {
            CWriteLog.Write("PrintFrm", $"PrintFrm启动");
            InitializeComponent();
            PrintBtn.Enabled = true;
            httpTools = new HttpTools();
            CWriteLog.Write("PrintFrm", $"构造函数执行完毕");
        }

        /// <summary>
        /// 根据文件加载模板列表
        /// </summary>
        public void loadList_Model()
        {
            //遍历所有文件
            foreach (var item in fileInfo)
            {
                if (item.Extension.ToUpper() == ".BTW")//筛选出指定格式的文件
                {
                    filesList.Add(item.Name);//填充
                }
            }
            ModelLst.DataSource = filesList; //数据绑定
        }

        /// <summary>
        /// 执行打印
        /// </summary>
        /// <param name="printmodel"> 模板名 </param>
        /// <param name="printnum"> 打印数量 </param>
        /// <param name="Sname"> 姓名 </param>
        /// <param name="Sex"> 性别 </param>
        /// <param name="Sclass"> 班级 </param>
        public void Pint_model(string printmodel, string MOCODE, string SNCODE, string Time)
        {
            engine.Start();

            PrintBtn.Enabled = false;

            format = engine.Documents.Open(path + $"\\{printmodel}");

            format.SubStrings["Date"].Value = Time;

            format.SubStrings["MO"].Value = MOCODE;

            format.SubStrings["SNCODE"].Value = SNCODE;
            format.PrintSetup.IdenticalCopiesOfLabel = 1;
            format.PrintSetup.NumberOfSerializedLabels = 1;

            Result rel = format.Print();//获取打印状态

            if (rel == Result.Success)

            {
                MessageBox.Show("打印成功!");
            }
            else

            {
                MessageBox.Show("打印失败!");
            }

            PrintBtn.Enabled = true;

            engine.Stop();
        }

        private void CodeText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (string.IsNullOrWhiteSpace(CodeText.Text))
                {
                    MessageBox.Show("请输入SN码！");
                    return;
                }

                //开始查询

                var plan = Task.Run(async () => await httpTools.PostAsync("api/TestPlanAPI/GetPrintData?Key=" + CodeText.Text, "")).Result;
                var printdata = JsonConvert.DeserializeObject<ApiResponse<PlanWord>>(plan);
                if (printdata.data.IsNotNull())
                {
                    if (printdata.data.IsSuccess)
                    {
                        //开始打印
                        PrintBtn.Enabled = true;
                        MoText.Text = printdata.data.WorkNo;
                        SNText.Text = printdata.data.PlanSNCode;
                        TimeText.Text = DateTime.Now.ToString("MM/yyyy");
                    }
                    else
                    {
                        MessageBox.Show("产品测试失败,不允许打印！");
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("未查询到相关数据，请确认SN码是否正确！");
                    return;
                }
            }
        }

        private void PrintFrm_Load(object sender, EventArgs e)
        {
            //加载模板列表
            loadList_Model();
        }

        private void PrintBtn_Click(object sender, EventArgs e)
        {
            string modelname;
            if (ModelLst.SelectedIndex >= 0)
            {
                modelname = ModelLst.SelectedItem.ToString();// 获取ListBox中选中的模板
                Pint_model(modelname, MoText.Text, SNText.Text, TimeText.Text);
            }
            else
            {
                MessageBox.Show("请选择模板");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}