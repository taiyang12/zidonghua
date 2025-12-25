using Newtonsoft.Json;
using PosStationCommon.HttpEx;
using Sunny.UI;
using System.Configuration;
using System.Data;
using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.RegularExpressions;
using Test.Retirement.Common;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Extensions;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.SysModels.Main;
using Test.Retirement.Model.TableEntity.Main;
using TestPro.Common;
using TestPro.Dialog;
using Label = System.Windows.Forms.Label;

namespace TestPro
{
    public partial class FrmAction : Form
    {
        #region 变量

        //目的阻止验证
        private static bool IsVer = false;

        //定义正则表达式：必须以MO开头，后面跟6位数字
        private readonly Regex _validationRegex = new Regex(@"^MO\d{6}$");

        //TCP监听
        private TcpListener server;

        //端口
        private int listenPort = 40001;

        //持续监听
        private bool isServerRunning = false;

        //默认查询版本的命令
        private string BseAct;

        //传递参数
        private FormModel formModel;

        //单例串口工具类
        private SerialPortSingleton serialPortSingleton;

        //测试方案相关接口
        private ITestPlanServices _testPlanServices;

        //命令相关接口
        private ICommandServices _commandServices;

        //状态控制变量 是否正在运行
        private bool _isRunning = false;

        //是否处于暂停状态
        private bool _isPaused = false;

        //用于取消异步操作的令牌源
        private CancellationTokenSource _cts;

        //当前待执行的命令列表
        private List<CommandsModel> _currentCommands;

        //当前执行的命令索引
        private int _currentCommandIndex = 0;

        // 最大重试次数
        private int _maxRetryCount = 3;  // 可根据需要调整重试次数

        // 重试间隔时间(毫秒)
        private int _retryInterval = 2000;  // 每次重试前的等待时间

        // 重试基础数字
        private int retryCount = 0;

        // 标记用户是否取消
        private bool userCancelled = false;

        // 标记是否已显示过提示框
        private bool hasPrompted = false;

        // 存储所有动态生成的测试按钮（用于顺序访问）
        private List<TestPlanButton> _allTestButtons = new List<TestPlanButton>();

        // 当前执行的按钮索引
        private int _currentExecuteIndex = 0;

        // 当前执行命令的下标
        private int _lastScrolledIndex = -1;

        // 滚动定时器
        private System.Windows.Forms.Timer _scrollTimer;

        /// <summary>
        /// TCP的服务端
        /// </summary>
        private TcpServerService? tcpServer;

        // TCP的客户端
        private TcpClientService? tcpClient;

        // HTTP工具类
        private HttpTools httpTools;

        #endregion 变量

        #region 构造函数注入

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="testPlanServices"> </param>
        /// <param name="commandServices"> </param>
        public FrmAction(ITestPlanServices testPlanServices, ICommandServices commandServices)
        {
            InitializeComponent();
            _commandServices = commandServices;
            _testPlanServices = testPlanServices;
            httpTools = new HttpTools();
        }

        #endregion 构造函数注入

        #region 获取串口

        /// <summary>
        /// 获取当前可用的串口
        /// </summary>
        public void GetPortName()
        {
            string[] Port = SerialPort.GetPortNames();
            if (Port.Length == 0)
            {
                CWriteLog.Write(CommonEnum.系统.ToString(), "当前没有串口可以使用");
                MessageBox.Show("当前没有串口可以使用!");
            }
            else
            {
                List<Ports> ports = new List<Ports>();
                foreach (string str in Port)
                {
                    ports.Add(new Ports { Port = str, PortName = str });
                }
                CombPorts.DataSource = Port;
            }
            accountstr.Text = AppInfo.User.UserCode;
            UserNamestr.Text = AppInfo.User.Name;
        }

        #endregion 获取串口

        #region 窗体加载事件

        /// <summary>
        /// 窗体加载事件
        /// </summary>
        /// <param name="sender"> </param>
        /// <param name="e"> </param>
        private void FrmAction_Load(object sender, EventArgs e)
        {
            ///获取串口
            GetPortName();

            //获取测试方案下拉框
            GetPlanComboBox();

            //默认选择波特率为38400
            ComBote.SelectedIndex = 2;

            //默认有工单
            radiobtnHave.Checked = true;

            //默认当前不可测试
            AppInfo.IsCan = false;

            //开启双缓冲 减少图形闪烁
            BoxPanel.DoubleBuffered(true);

            // 或者通过反射设置（某些容器默认不公开DoubleBuffered属性）
            typeof(System.Windows.Forms.Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, BoxPanel, new object[] { true });
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.AllowUserToAddRows = false;
            btnStop.Text = "开始";
            btnStop.Enabled = true;
            formModel = new FormModel();
            var RetryCount = AppInfo.sysConfigs.Where(x => x.ConfigName == "重试次数" && x.ConfigType == "系统参数");
            if (!int.TryParse(RetryCount.FirstOrDefault().ConfigValue, out _maxRetryCount))
            {
                _maxRetryCount = 3;
            }

            tcpServer = new TcpServerService();
            tcpClient = new TcpClientService();
        }

        #endregion 窗体加载事件

        #region 下拉框选择事件

        /// <summary>
        /// 下拉框事件 当选择不是0的时候进行重新加载
        /// </summary>
        /// <param name="sender"> </param>
        /// <param name="e"> </param>

        private void PlanLst_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PlanLst.SelectedValue.ToLong() != 0)
            {
                //获取默认值
                var PlanID = PlanLst.SelectedValue.ToLong();
                GetPlan(PlanID);
            }
        }

        #endregion 下拉框选择事件

        #region 获取测试方案内容

        /// <summary>
        /// 获取测试方案内容
        /// </summary>
        public void GetPlan(long PlanID)
        {
            var co = Task.Run(async () => await _testPlanServices.GetPlan(PlanID)).Result;
            if (co.commandsModels.Count <= 0)
            {
                AppInfo.IsCan = false;
                MessageBox.Show("不存在任何测试指令!,请联系管理员!!");
                return;
            }
            AppInfo.commandsModels = co.commandsModels.Where(x => x.State == (int)CommandStateEnum.正常).ToList();
            AppInfo.SeriesNo = co.SeriesNo;
            AppInfo.MacID = co.MachineID.ToLong();
            AppInfo.MachineVersion = co.MachineVersion;
            AppInfo.MachineName = co.MachineName;
            Versionstr.Text = AppInfo.MachineVersion;
            GetMacInfo();
        }

        #endregion 获取测试方案内容

        #region 获取测试方案

        /// <summary>
        /// 测试方案下拉框
        /// </summary>
        public void GetPlanComboBox()
        {
            var lst = Task.Run(async () => await _testPlanServices.GetPlanList(AppInfo.User.Id)).Result;
            if (lst.Count < 0)
            {
                AppInfo.IsCan = false;
                MessageBox.Show("不存在任何测试计划!,请联系管理员!!");
                return;
            }
            List<Combox> comboxes = new List<Combox>();
            foreach (var item in lst)
            {
                comboxes.Add(new Combox { ID = item.ID, Name = item.Name });
            }
            PlanLst.DataSource = comboxes;
            PlanLst.DisplayMember = "Name";
            PlanLst.ValueMember = "ID";
            PlanLst.SelectedIndex = -1;
        }

        #endregion 获取测试方案

        #region 获取测试机器信息

        /// <summary>
        /// 获取测试机器信息
        /// </summary>
        /// <param name="code"> </param>
        public void GetMacInfo()
        {
            //根据当前登录人 获取到应有的测试项目
            var MacID = AppInfo.MacID;
            var command = Task.Run(async () => await _testPlanServices.GetMachineVersion(MacID)).Result;
            if (command != null)
            {
                //ComBote.Text = command?.MachinePort;
                BseAct = command?.BaseAct ?? "";
            }
            else
            {
                MessageBox.Show($"请先维护机器");
            }
        }

        #endregion 获取测试机器信息

        #region 判断是否可以继续测试(通过机器版本号)

        public bool IsCanTest(FormModel formModel)
        {
            string ver = string.Empty;
            string Versionstr = string.Empty;
            var serialPortTool = btnOpenSerialPort();
            if (serialPortTool)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(BseAct))
                    {
                        serialPortSingleton.SetData_Hex("", BseAct, serialPortSingleton._serialPort);
                        CommonTools.Delay(300);
                        Versionstr = serialPortSingleton._serialPort.ReadExisting();
                        if (Versionstr.Contains("//"))
                        {
                            string[] da = Versionstr.Split(new string[1] { "//" }, StringSplitOptions.RemoveEmptyEntries);
                            Versionstr = da[1];
                        }
                        CWriteLog.Write("首次连接设备", $"发送时间-->{DateTime.Now},发送命令-->{BseAct},返回信息是{Versionstr}");
                        if (!Versionstr.Equals(AppInfo.MachineVersion))
                        {
                            AppInfo.IsCan = false;
                            return false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    WriteLog(BseAct, "查询版本", ex.Message, 0, AppInfo.MachineVersion, Versionstr, "0", 0);
                    CWriteLog.Write("错误", $"发送时间-->{DateTime.Now},命令名称--->查询版本信息,发送命令-->{BseAct},返回内容-->串口连接错误-->{ex.Message}");
                    return false;
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion 判断是否可以继续测试(通过机器版本号)

        #region 初始化SerialPort

        /// <summary>
        /// 初始化
        /// </summary>
        /// <returns> </returns>
        private bool btnOpenSerialPort()
        {
            // 初始化串口参数
            serialPortSingleton = SerialPortSingleton.Instance;
            serialPortSingleton.Init(AppInfo.formModel.Comstr, AppInfo.formModel.BoTe.ToInt());
            serialPortSingleton.Open();
            if (serialPortSingleton._serialPort.IsOpen)
            {
                // 打开串口
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion 初始化SerialPort

        #region 写日志

        /// <summary>
        /// 主要记录扫描SNcode的时间
        /// </summary>
        public void WriteLog()
        {
            _commandServices.WriteLog(new PlanLog
            {
                Command = BseAct,
                MachineID = AppInfo.MacID,
                CommandName = "",
                BackResult = "",
                IsOk = 1,
                Plan = AppInfo.formModel.PlanID,
                PlanSNCode = AppInfo.formModel.SNCode ?? "",
                SeriesNo = AppInfo.SeriesNo,
                UserID = AppInfo.User.Id,
                WorkNo = AppInfo.formModel.WorkNo,
                UserCode = AppInfo.User.UserCode,
                UserName = AppInfo.User.Name,
                CommandSort = 0,
                Comstr = AppInfo.formModel.Comstr,
                Botestr = AppInfo.formModel.BoTe.ToString(),
                MacVersion = AppInfo.MachineVersion,
                PlanName = AppInfo.formModel.PlanName,

                SendTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                CheckValue = "0",
                BackValue = "0",
                CheckBit = "0",
            });
        }

        /// <summary>
        /// 写日志
        /// </summary>
        /// <param name="planLog"> </param>
        public void WriteLog(string BseAct, string CommandName, string BackResult, int CommandDesc, string CheckValue, string jiaoyanValue, string CheckBit, int IsOk = 1)
        {
            _commandServices.WriteLog(new PlanLog
            {
                Command = BseAct,
                MachineID = AppInfo.MacID,
                CommandName = CommandName,
                BackResult = BackResult,
                IsOk = IsOk,
                Plan = AppInfo.formModel.PlanID,
                PlanSNCode = AppInfo.formModel.SNCode ?? "",
                SeriesNo = AppInfo.SeriesNo,
                UserID = AppInfo.User.Id,
                WorkNo = AppInfo.formModel.WorkNo,
                UserCode = AppInfo.User.UserCode,
                UserName = AppInfo.User.Name,
                CommandSort = CommandDesc,
                Comstr = AppInfo.formModel.Comstr,
                Botestr = AppInfo.formModel.BoTe.ToString(),
                MacVersion = AppInfo.MachineVersion,
                PlanName = AppInfo.formModel.PlanName,
                CheckValue = CheckValue,
                BackValue = jiaoyanValue,
                CheckBit = CheckBit,
            });
        }

        #endregion 写日志

        #region 关闭事件

        private void ReaderDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 检查关闭原因是否是用户点击了关闭按钮
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // 弹出确认对话框
                DialogResult result = MessageBox.Show(
                    "确定要退出吗？",
                    "请确认",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.No)
                {
                    e.Cancel = true; // 取消关闭
                    return;
                }
                else
                {
                    //这里千万不要在写close() 因为Close会出发FormClosing事件 会导致循环调用 直接写exit就行了
                    System.Windows.Forms.Application.Exit();
                }
            }
        }

        #endregion 关闭事件

        #region 结束

        /// <summary>
        /// 结束按钮
        /// </summary>
        /// <param name="sender"> </param>
        /// <param name="e"> </param>
        private void OverBtn_Click(object sender, EventArgs e)
        {
            //点击结束按钮 才可以编辑 串口信息、账号信息、工单信息、产品版本、扫码规则等，
            CombPorts.Enabled = true;
            ComBote.Enabled = true;
            BillNo.Enabled = true;
            PlanLst.Enabled = true;
            groupAct.Controls.Clear();
            radioButton2.Enabled = true;
            radiobtnHave.Enabled = true;
            PlanLst.SelectedIndex = -1;
            ResetAutomationState(true);
            btnStop.Enabled = true;
            AppInfo.IsCan = false;
            if (AppInfo.formModel.IsNotNull())
            {
                AppInfo.formModel.SNCode = "";
            }
            userCancelled = false;
            GetPortName();
            ClosePlan();
        }

        #endregion 结束

        #region 生成按钮

        /// <summary>
        /// 生成按钮
        /// </summary>
        public void BuildCommand()
        {
            // 清空之前的按钮列表（切换测试计划时重置）
            _allTestButtons.Clear();
            _currentExecuteIndex = 0;

            // 已经获取到了已分配的命令，生成按钮，切换测试计划的时候更换按钮
            if (AppInfo.IsCan)
            {
                return;
            }
            AppInfo.IsCan = true;
            var com = AppInfo.commandsModels;
            groupAct.Controls.Clear();

            // 提前创建复用的字体对象（避免重复创建消耗资源）
            var labelFont = new Font("微软雅黑", 15);
            var panelLabelFont = new Font("微软雅黑", 12);

            // 排序命令
            com = com.OrderBy(x => x.Sort).ToList();

            //暂停布局更新，批量添加控件后再更新布局
            BoxPanel.SuspendLayout();
            groupAct.SuspendLayout();
            this.SuspendLayout();
            var rolescope = AppInfo.User.RoleScope;
            try
            {
                // 清空容器（先清空再添加比逐个移除更高效）
                BoxPanel.Controls.Clear();

                for (int i = 0; i < com.Count; i++)
                {
                    // 计算位置（只计算一次）
                    int topPosition = 33 + i * 33;

                    // 创建标签
                    var label = new Label
                    {
                        Width = 60,
                        Height = 30,
                        Font = labelFont, // 复用字体
                        TextAlign = ContentAlignment.BottomCenter,
                        BackColor = SystemColors.Control,
                        ForeColor = SystemColors.ControlText,
                        Location = new Point(20, topPosition),
                        Name = $"{com[i].ActName}label",
                        Text = com[i].Sort.ToString()
                    };
                    BoxPanel.Controls.Add(label);

                    // 创建测试计划按钮
                    var button = new TestPlanButton
                    {
                        Name = com[i].ActName + "-" + com[i].ID,
                        Text = com[i].Name,
                        CommandType = com[i].CommandType,
                        CommandImg = com[i].ImgUrl ?? "",
                        BackColor = Color.SkyBlue,
                        Size = new Size(300, 33),
                        Font = labelFont, // 复用字体
                        Location = new Point(80, topPosition),
                        Enabled = true,
                        CommandDesc = com[i].Sort,
                        CommandKey = com[i].ID,
                        CommandTime = com[i].CommandTime.ToInt(),
                        commandtext = com[i].CommandText
                    };
                    if (rolescope == 0)
                    {
                        button.Enabled = false;
                    }
                    button.Click += PostAct; // 事件统一绑定
                    BoxPanel.Controls.Add(button);
                    _allTestButtons.Add(button);

                    // 创建状态面板
                    var panel = new System.Windows.Forms.Panel
                    {
                        Width = 80,
                        Height = 30,
                        BackColor = Color.Gray,
                        Enabled = false,
                        Location = new Point(400, topPosition),
                        Name = $"{com[i].ID}Panel"
                    };

                    // 面板内的标签
                    var panelLabel = new Label
                    {
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Text = "未测试",
                        ForeColor = Color.Black,
                        BackColor = Color.Transparent,
                        Font = panelLabelFont, // 复用字体
                        Name = $"{com[i].ID}panelLabel"
                    };

                    panel.Controls.Add(panelLabel);
                    BoxPanel.Controls.Add(panel);

                    var stateLabel = new Label
                    {
                        Width = 350,
                        Height = 30,
                        Font = labelFont, // 复用字体
                        TextAlign = ContentAlignment.BottomCenter,
                        BackColor = SystemColors.Window,
                        ForeColor = SystemColors.ControlText,
                        Location = new Point(490, topPosition),
                        Name = $"{com[i].ID}testlabel",
                        Text = ""
                    };
                    BoxPanel.Controls.Add(stateLabel);
                }

                groupAct.Controls.Add(BoxPanel);

                // 【新增】确保BoxPanel滚动区域足够（避免内容被截断）
                if (_allTestButtons.Any())
                {
                    var lastBtn = _allTestButtons.Last();

                    // 滚动区域最小高度 = 最后一个按钮底部 + 30px留白
                    BoxPanel.AutoScrollMinSize = new Size(0, lastBtn.Top + lastBtn.Height + 30);
                }
            }
            finally
            {
                // 恢复布局并一次性更新
                BoxPanel.ResumeLayout(false);
                groupAct.ResumeLayout(false);
                this.ResumeLayout(false);
                this.PerformLayout(); // 强制一次布局计算
                panel1.Refresh(); // 刷新绘制

                // 释放字体资源
                labelFont.Dispose();
                panelLabelFont.Dispose();
            }
        }

        #endregion 生成按钮

        #region 手动测试

        /// <summary>
        /// 手动测试方法
        /// </summary>
        /// <param name="sender"> </param>
        /// <param name="e"> </param>
        private void PostAct(object sender, EventArgs e)
        {
            serialPortSingleton = SerialPortSingleton.Instance;
            TestPlanButton clickedButton = (TestPlanButton)sender; // 关键：转换sender为Button类型
            ScrollToCurrentButton(clickedButton);
            string buttonText = clickedButton.Text; // 获取按钮文本
            string buttonName = clickedButton.Name; // 获取按钮名称
            string buttonType = clickedButton.CommandType.ToString(); // 获取按钮名称
            string CommandImg = clickedButton.CommandImg.ToString(); // 获取按钮图片
            string commandtext = clickedButton.commandtext; // 获取复合命令
            int? Commandsort = clickedButton.CommandDesc; // 获取命令排序
            long? CommandKey = clickedButton.CommandKey; // 获取命令排序
            int? Ctime = clickedButton.CommandTime; // 获取命令排序
            var panel = GetPanelByName(CommandKey + "Panel");
            var panellable = GetLabelByName(CommandKey + "panelLabel");
            if (!AppInfo.IsCan)
            {
                MessageBox.Show("请先开始测试计划,在执行指令!");
                return;
            }
            if (serialPortSingleton != null && serialPortSingleton._serialPort.IsOpen)
            {
                try
                {
                    //在这里判断一下 命令属于什么类型的
                    //提示性的需要进行messageboxshow
                    switch (buttonType)
                    {
                        case "1":

                            Image image = null;

                            //不为空的时候 获取一下图像信息
                            if (!string.IsNullOrWhiteSpace(CommandImg))
                            {
                                image = Imgpath(CommandImg);
                            }

                            //提示型的 需要弹出对话框
                            DialogResult result = ImgMessageBox.Show("提示内容", "标题", image);

                            //;DialogResult result = ImgMessageBox.ShowAsync(buttonName, "确认", image).Result;
                            if (result == DialogResult.OK)
                            {
                                WriteLog(buttonName, buttonText, "成功", Commandsort.Value, "成功", "成功", "0");
                                panel.BackColor = Color.MediumSpringGreen;
                                panellable.Text = "已通过";
                            }
                            else
                            {
                                WriteLog(buttonName, buttonText, "失败", Commandsort.Value, "失败", "失败", "0", 0);

                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                            }
                            break;

                        case "2":
                            buttonName = buttonName.Split('-')[0];
                            if (buttonName.ToUpper().StartsWith("5AA50F0106"))
                            {
                                var time = Tools.GetCurrentTimeBytes();
                                byte[] fixedFramePrefix = { 0x5A, 0xA5, 0x0F, 0x01, 0x06 }; // 固定前5字节
                                byte[] dataField = fixedFramePrefix.Concat(time).ToArray();

                                //获取最终发送命令
                                buttonName = Tools.ByteToHexString(dataField);

                                //开始计算CRC校验位
                                buttonName = SerialPortTool.GetCombinedHex(buttonName.ToUpper(), "H");

                                //日志准备
                                CWriteLog.Write("命令转换", $"发送时间-->{DateTime.Now},发送命令-->{buttonName}");
                            }

                            //命令形式的
                            serialPortSingleton.SetData_Hex("", buttonName, serialPortSingleton._serialPort);
                            CommonTools.Delay(300);
                            var GetData = serialPortSingleton.GetHexDataToString(serialPortSingleton._serialPort);

                            //获取校验位和校验值 进行对比
                            //这里重新取出一次命令
                            buttonName = clickedButton.Name.Split('-')[0];
                            var checkbitinfo = AppInfo.commandsModels.Where(x => x.ActName == buttonName && x.Sort == Commandsort);
                            var CheckBit = checkbitinfo.FirstOrDefault().CheckBit.Value;
                            var CheckValue = checkbitinfo.FirstOrDefault().CheckValue;
                            if (string.IsNullOrWhiteSpace(GetData))
                            {
                                //记录一下
                                CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{GetData}");
                                clickedButton.BackColor = Color.Red;
                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                                WriteLog(buttonName, buttonText, GetData, 0, CheckValue, GetData, CheckBit.ToString(), 0);
                                break;
                            }

                            var jiaoyanValue = Convert.ToInt32(GetData.Substring(CheckBit - 2, 2), 16);
                            if (Ctime != (int)CommandTime.时间)
                            {
                                if (jiaoyanValue == CheckValue.ToInt())
                                {
                                    CWriteLog.Write("成功", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{GetData},校验值是{CheckValue},返回校验位是{jiaoyanValue}");
                                    WriteLog(buttonName, buttonText, GetData, Commandsort.Value, CheckValue, jiaoyanValue.ToString(), CheckBit.ToString());
                                    clickedButton.BackColor = Color.MediumSpringGreen;
                                    panel.BackColor = Color.MediumSpringGreen;
                                    panellable.Text = "已通过";
                                }
                                else
                                {
                                    //记录一下
                                    CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{GetData},校验值是{CheckValue},返回校验位是{jiaoyanValue}");
                                    clickedButton.BackColor = Color.Red;
                                    panel.BackColor = Color.Red;
                                    panellable.Text = "未通过";
                                    WriteLog(buttonName, buttonText, GetData, Commandsort.Value, CheckValue, jiaoyanValue.ToString(), CheckBit.ToString(), 0);
                                }
                            }
                            else
                            {
                                if (jiaoyanValue >= CheckValue.ToInt())
                                {
                                    CWriteLog.Write("成功", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{GetData},校验值是{CheckValue},返回校验位是{jiaoyanValue}");
                                    WriteLog(buttonName, buttonText, GetData, Commandsort.Value, CheckValue, jiaoyanValue.ToString(), CheckBit.ToString());
                                    clickedButton.BackColor = Color.MediumSpringGreen;
                                    panel.BackColor = Color.MediumSpringGreen;
                                    panellable.Text = "已通过";
                                }
                                else
                                {
                                    //记录一下
                                    CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{GetData},校验值是{CheckValue},返回校验位是{jiaoyanValue}");
                                    clickedButton.BackColor = Color.Red;
                                    panel.BackColor = Color.Red;
                                    panellable.Text = "未通过";
                                    WriteLog(buttonName, buttonText, GetData, Commandsort.Value, CheckValue, jiaoyanValue.ToString(), CheckBit.ToString(), 0);
                                }
                            }

                            break;

                        case "3":
                            buttonName = buttonName.Split('-')[0];
                            var targetIp = AppInfo.sysConfigs.Where(x => x.ConfigName == "TCPSERVER" && x.ConfigType == "系统参数");
                            if (string.IsNullOrWhiteSpace(targetIp.FirstOrDefault().ConfigValue))
                            {
                                UpdateStatus($"执行失败,IP地址为空", clickedButton.CommandKey.Value);
                                clickedButton.BackColor = Color.Red;
                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                                WriteLog(buttonName, buttonText, "", 0, "", "", "", 0);
                                break;
                            }
                            if (!CommonTools.IsValidIPv4(targetIp.FirstOrDefault().ConfigValue))
                            {
                                UpdateStatus($"执行失败,{targetIp.FirstOrDefault().ConfigValue}无法转成本机IP地址", clickedButton.CommandKey.Value);
                                clickedButton.BackColor = Color.Red;
                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                                WriteLog(buttonName, buttonText, "", 0, "", "", "", 0);
                                break;
                            }

                            //获取发送的IP地址
                            var checkinfo = AppInfo.commandsModels.Where(x => x.ActName == buttonName && x.Sort == Commandsort);

                            var IPValue = checkinfo.FirstOrDefault().CheckValue;
                            TcpTools tcpTools = new TcpTools();
                            string res = string.Empty;
                            try
                            {
                                tcpTools.StartServer(targetIp.FirstOrDefault().ConfigValue, buttonName);
                                CommonTools.Delay(1500);
                                res = tcpTools.lastClientResponse;
                                CWriteLog.Write("TCP返回内容", $"返回内容{res}");
                                if (!string.IsNullOrWhiteSpace(res))
                                {
                                    if (res.StartsWith("HK01"))
                                    {
                                        CWriteLog.Write("TCP监听", $"返回内容是{res}重新发送");

                                        //包含了HK01 所以要排除掉 重新发送一次请求
                                        using (TcpClient tcpClient = tcpTools.tcpListener.AcceptTcpClient())
                                        {
                                            // 获取客户端信息
                                            var clientEndPoint = tcpClient.Client.RemoteEndPoint as IPEndPoint;
                                            string clientInfo = $"{clientEndPoint?.Address}:{clientEndPoint?.Port}";
                                            CWriteLog.Write("TCP监听", $"重新发送的客户端连接 {clientInfo}");

                                            // 处理客户端消息，传递hex命令参数，并获取响应
                                            res = tcpTools.HandleClientMessage(tcpClient, clientInfo, buttonName);
                                            CWriteLog.Write("TCP监听", $"最后一次返回内容是{res}");
                                        }
                                    }
                                }
                                tcpTools.StopServer();
                            }
                            catch (Exception ex)
                            {
                                CWriteLog.Write("TCP监控出现异常", $"错误内容是{ex.Message}--->{ex.InnerException}");
                            }
                            finally
                            {
                                tcpTools.StopServer();
                                CWriteLog.Write("TCP监控", $"监听结束!");
                            }

                            //开始判断
                            if (!string.IsNullOrWhiteSpace(res))
                            {
                                CWriteLog.Write("TCP监控", $"最终返回内容{res}");
                                res = Tools.ExtractIpBySplit(res);

                                //这个地方 res 有可能是IP地址 也有可能是HK01 YDKJ 那么就需要判断
                                if (Tools.IsValidIPAddress(res))
                                {
                                    if (Tools.AreIPsEqual(res, IPValue))
                                    {
                                        CWriteLog.Write("成功", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->{res},校验值是{IPValue},返回校验位是{0}");
                                        WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue, "0");
                                        clickedButton.BackColor = Color.MediumSpringGreen;
                                        panel.BackColor = Color.MediumSpringGreen;
                                        panellable.Text = "已通过";
                                    }
                                    else
                                    {
                                        CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{res},校验值是{IPValue},返回校验是{res}");
                                        clickedButton.BackColor = Color.Red;
                                        panel.BackColor = Color.Red;
                                        panellable.Text = "未通过";
                                        WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue.ToString(), "0", 0);
                                    }
                                }
                                else
                                {
                                    CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{res},校验值是{IPValue},返回校验是{res}");
                                    clickedButton.BackColor = Color.Red;
                                    panel.BackColor = Color.Red;
                                    panellable.Text = "未通过";
                                    WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue.ToString(), "0", 0);
                                }
                            }
                            else
                            {
                                //记录一下
                                CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{res},校验值是{IPValue},返回校验是{res}");
                                clickedButton.BackColor = Color.Red;
                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                                WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue.ToString(), "0", 0);
                            }
                            break;

                        case "4":
                            int index = 0;

                            //复合命令内的命令是属性自动带过来的,所以拆分的时候需要重新组合一次
                            //代表是复合型函数 需要拆掉
                            string commandaction = "";
                            string commandtitle = "";
                            var da = JsonConvert.DeserializeObject<List<Command>>(commandtext);
                            List<bool> onlineStatusList = new List<bool>();
                            if (da.Count > 0)
                            {
                                da = da.OrderBy(x => x.ActSort).ToList();
                                foreach (var item in da)
                                {
                                    commandaction = item.ActName;
                                    commandtitle = item.CmdName;
                                    index++;
                                    CWriteLog.Write("复合命令", $"开始执行第{index}个命令");
                                    CommonTools.Delay(300);
                                    bool hasFalse = onlineStatusList.Contains(false);
                                    CWriteLog.Write("复合命令", $"目前执行状态{JsonConvert.SerializeObject(onlineStatusList)}个命令");
                                    if (hasFalse)
                                    {
                                        clickedButton.BackColor = Color.Red;
                                        panel.BackColor = Color.Red;
                                        panellable.Text = "未通过";
                                        WriteLog(commandaction, buttonText + "--" + commandtitle, "失败", Commandsort.Value, "失败", "失败", "0", 0);
                                        break;
                                    }
                                    switch (item.CommandType)
                                    {
                                        case 1:
                                            Image imagefh = null;

                                            //不为空的时候 获取一下图像信息
                                            if (!string.IsNullOrWhiteSpace(item.imgPath))
                                            {
                                                imagefh = Imgpath(item.imgPath);
                                            }

                                            //提示型的 需要弹出对话框
                                            DialogResult resultfh = ImgMessageBox.Show("提示内容", "标题", imagefh);
                                            if (resultfh == DialogResult.OK)
                                            {
                                                onlineStatusList.Add(true);
                                            }
                                            else
                                            {
                                                onlineStatusList.Add(false);
                                            }
                                            break;

                                        case 2:
                                            double scaleFactor = 100000000;
                                            serialPortSingleton._serialPort.DiscardInBuffer();
                                            CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,命令内容是{item.ActName}");

                                            //选择命令型的
                                            serialPortSingleton.SetData_Hex("", item.ActName, serialPortSingleton._serialPort);
                                            CommonTools.Delay(300);
                                            var fhGetData = serialPortSingleton.GetHexDataToString(serialPortSingleton._serialPort);
                                            if (fhGetData.StartsWith("010410"))
                                            {
                                                CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,接收内容是{fhGetData}");
                                                var checkbitinf = da.Where(x => x.ActName == item.ActName && x.ActSort == item.ActSort);
                                                var CheckBi = checkbitinf.FirstOrDefault().CheckBit.ToInt();
                                                CWriteLog.Write("复合命令", $"开始测试{CheckBi}路电压");

                                                var hexString = fhGetData.Substring(6, 32);
                                                int segmentCount = hexString.Length / 4;
                                                string[] segments = new string[segmentCount];
                                                int startIndex = CheckBi * 4;
                                                segments[CheckBi] = hexString.Substring(startIndex, 4);
                                                string rawValue = segments[CheckBi];
                                                if (rawValue == "0000")
                                                {
                                                    CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,获得的数据是{rawValue}计算的电压电流值是0");
                                                    onlineStatusList.Add(false);
                                                }
                                                else
                                                {
                                                    double result1 = HexConverter​.ConvertHexToDecimal(rawValue);
                                                    CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,获得的数据是{rawValue}计算的电压电流值是{result1}");
                                                    if (10 < result1 && result1 < 15)
                                                    {
                                                        onlineStatusList.Add(true);
                                                    }
                                                }

                                                //for (int i = 0; i < segmentCount; i++)
                                                //{
                                                //    int startIndex = i * 4;
                                                //    segments[i] = hexString.Substring(startIndex, 4);
                                                //    string rawValue = segments[i];
                                                //    if (rawValue != "0000")
                                                //    {
                                                //        double result1 = HexConverter​.ConvertHexToDecimal(rawValue);
                                                //        CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,获得的数据是{rawValue}计算的电压电流值是{result1}");

                                                //        if (10 < result1 && result1 < 15)
                                                //        {
                                                //            CWriteLog.Write("复合命令读取电压电流值", $"开始执行第{index}个命令,读取电压电流值,结果是true");
                                                //            onlineStatusList.Add(true);
                                                //        }
                                                //        else if (0 < result1 && result1 < 3)
                                                //        {
                                                //            CWriteLog.Write("复合命令读取电压电流值", $"开始执行第{index}个命令,读取电压电流值,结果是true");
                                                //            onlineStatusList.Add(true);
                                                //        }
                                                //        else
                                                //        {
                                                //            CWriteLog.Write("复合命令读取电压电流值", $"开始执行第{index}个命令,指令性,结果是false");
                                                //            onlineStatusList.Add(false);
                                                //            break;
                                                //        }
                                                //    }
                                                //}
                                            }
                                            else if (fhGetData.StartsWith("0105000"))
                                            {
                                                CWriteLog.Write("复合命令继电器", $"开始执行第{index}个命令,继电器指令,结果是true");

                                                //说明是继电器 判断一下是否一致接口
                                                if (item.CheckValue.Equals(fhGetData))
                                                {
                                                    //说明通过
                                                    CWriteLog.Write("复合命令继电器", $"开始执行第{index}个命令,继电器指令,结果是true");
                                                    onlineStatusList.Add(true);
                                                }
                                                else
                                                {
                                                    CWriteLog.Write("复合命令继电器", $"开始执行第{index}个命令,继电器指令,结果是false");
                                                    onlineStatusList.Add(false);
                                                }
                                            }
                                            else
                                            {
                                                CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,自己编辑的命令,指令内容是{item.ActName}");

                                                //到这里可能是执行自己的程序 那么就按照正常的解析
                                                serialPortSingleton.SetData_Hex("", item.ActName, serialPortSingleton._serialPort);
                                                CommonTools.Delay(1700);
                                                var sGetData = serialPortSingleton.GetHexDataToString(serialPortSingleton._serialPort);
                                                CWriteLog.Write("复合命令", $"收到的内容是{sGetData}");
                                                CWriteLog.Write("复合命令", $"收到的内容是{sGetData}");

                                                //获取校验位和校验值 进行对比
                                                var checkbitinf = da.Where(x => x.ActName == item.ActName && x.ActSort == item.ActSort);
                                                var CheckBi = checkbitinf.FirstOrDefault().CheckBit.ToInt();
                                                var CheckValu = checkbitinf.FirstOrDefault().CheckValue;
                                                if (string.IsNullOrWhiteSpace(sGetData))
                                                {
                                                    onlineStatusList.Add(false);
                                                }

                                                var jiaoyanValu = Convert.ToInt32(sGetData.Substring(CheckBi - 2, 2), 16);

                                                if (jiaoyanValu == CheckValu.ToInt())
                                                {
                                                    onlineStatusList.Add(true);
                                                }
                                                else
                                                {
                                                    //记录一下
                                                    onlineStatusList.Add(false);
                                                }
                                            }
                                            break;

                                        default:
                                            break;
                                    }
                                }

                                bool allTrue1 = onlineStatusList.All(status => status);
                                if (allTrue1)
                                {
                                    WriteLog(commandaction, buttonText, "成功", Commandsort.Value, "成功", "成功", "0");
                                    clickedButton.BackColor = Color.MediumSpringGreen;
                                    panel.BackColor = Color.MediumSpringGreen;
                                    panellable.Text = "已通过";
                                }
                            }
                            break;

                        default:
                            break;
                    }
                    LoadLog();
                }
                catch (Exception ex)
                {
                    CWriteLog.Write("报错了!", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{ex.Message}");
                    WriteLog(buttonName, clickedButton.Text, ex.Message, Commandsort.Value, "异常", "失败", "0", 0);
                    LoadLog();
                    MessageBox.Show($"出现错误命令不支持");
                    clickedButton.BackColor = Color.Red;
                }
            }
            else
            {
                MessageBox.Show("请打开串口!");
            }
        }

        #endregion 手动测试

        #region 日志列表

        /// <summary>
        /// 读取日志
        /// </summary>
        public void LoadLog()
        {
            dataGridView1.Rows.Clear();
            string sql = @$"SELECT Command,Count(1) AS CONT,CommandName,CommandSort ,IsOk,WorkNo ,UserName,UserCode,tm.Name AS MachineName,trp.SeriesNo,trp.Name AS PlanName,sl.PlanSNCode   FROM Test_PlanLog  sl
            LEFT JOIN Test_Machine tm ON tm.ID =sl.MachineID
            LEFT JOIN Test_RulePlan trp  ON trp.ID =sl.Plan
            WHERE sl.WorkNo ='{AppInfo.formModel.WorkNo}'
            GROUP BY Command,CommandName ,IsOk ,tm.Name,trp.SeriesNo,trp.Name,sl.PlanSNCode,WorkNo,UserName,UserCode,CommandSort
            ORDER BY CommandSort ASC
            ";
            var dataTable = _commandServices.GetDataTableData(sql);
            foreach (DataRow dr2 in dataTable.Rows)
            {
                int index = this.dataGridView1.Rows.Add();
                this.dataGridView1.Rows[index].Cells[this.PlanName.Name].Value = dr2["PlanName"].ToString();
                this.dataGridView1.Rows[index].Cells[this.CommandSrot.Name].Value = dr2["CommandSort"].ToString();
                this.dataGridView1.Rows[index].Cells[this.PlanCode.Name].Value = dr2["PlanSNCode"].ToString();
                this.dataGridView1.Rows[index].Cells[this.MachineName.Name].Value = dr2["MachineName"].ToString();
                this.dataGridView1.Rows[index].Cells[this.CommandName.Name].Value = dr2["CommandName"].ToString();
                this.dataGridView1.Rows[index].Cells[this.ActName.Name].Value = dr2["Command"].ToString();
                this.dataGridView1.Rows[index].Cells[this.IsOk.Name].Value = dr2["IsOk"].ToString() == "1" ? "成功" : "失败";
                this.dataGridView1.Rows[index].Cells[this.Counts.Name].Value = dr2["CONT"].ToString();
                this.dataGridView1.Rows[index].Cells[this.SeriesNo.Name].Value = dr2["SeriesNo"].ToString();
                this.dataGridView1.Rows[index].Cells[this.Bill.Name].Value = dr2["WorkNo"].ToString();
                this.dataGridView1.Rows[index].Cells[this.UserName.Name].Value = dr2["SeriesNo"].ToString();
                this.dataGridView1.Rows[index].Cells[this.UserCode.Name].Value = dr2["SeriesNo"].ToString();
            }
        }

        #endregion 日志列表

        #region 获取上传图片

        public Image Imgpath(string imageFileName)
        {
            string serverIp = ConfigurationManager.AppSettings["serverIp"].ToString();
            int port = 80; // Web服务器端口（默认80可省略）

            // 构建完整URL
            string imageUrl = serverIp + imageFileName;
            string exeDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string folderName = "uploads";
            string folderPath = Path.Combine(exeDir, folderName);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath); // 会自动创建所有不存在的父目录
            }

            //增加判断 如果存在本地文件
            var name = imageFileName.Split('/')[2];

            // 后续下载和使用图片的代码与之前相同
            string tempPath = Path.Combine(folderPath, name);
            if (!File.Exists(tempPath))
            {
                //不存在直接下载
                using (var client = new WebClient())
                {
                    try
                    {
                        client.DownloadFile(imageUrl, tempPath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"图片加载失败：{ex.Message}");
                    }
                }
            }

            //存在直接返回
            return Image.FromFile(tempPath);
        }

        #endregion 获取上传图片

        #region 动态查询控件

        /// <summary>
        /// 找到按钮
        /// </summary>
        /// <param name="buttonName"> </param>
        /// <returns> </returns>
        public TestPlanButton GetButtonByName(string buttonName)
        {
            // 遍历窗体所有控件，查找指定Name的Button
            Control[] matches = this.Controls.Find(buttonName, true);

            if (matches.Length > 0 && matches[0] is TestPlanButton targetButton)
            {
                return targetButton;
            }
            return null;
        }

        public System.Windows.Forms.Panel GetPanelByName(string PanelName)
        {
            // 遍历窗体所有控件，查找指定Name的Button
            Control[] matches = this.Controls.Find(PanelName, true);

            if (matches.Length > 0 && matches[0] is System.Windows.Forms.Panel targetPanel)
            {
                return targetPanel;
            }
            return null;
        }

        public System.Windows.Forms.Label GetLabelByName(string LabelName)
        {
            // 遍历窗体所有控件，查找指定Name的Button
            Control[] matches = this.Controls.Find(LabelName, true);

            if (matches.Length > 0 && matches[0] is System.Windows.Forms.Label targetleble)
            {
                return targetleble;
            }
            return null;
        }

        #endregion 动态查询控件

        #region 验证

        // 验证方法
        private bool ValidateInput(string input)
        {
            // 检查是否匹配正则表达式
            if (!_validationRegex.IsMatch(input))
            {
                MessageBox.Show("输入格式不正确！\n请使用以下格式：MO开头+6位数字（例如：MO123456）",
                              "验证失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                BillNo.Focus(); // 让文本框重新获得焦点，方便用户修改
                return false;
            }
            return true;
        }

        #endregion 验证

        #region 开始/暂停

        /// <summary>
        /// 开始之前的验证操作
        /// </summary>
        /// <param name="msg"> </param>
        /// <returns> </returns>
        public bool Verification(out string msg)
        {
            msg = string.Empty;

            // 点击开始按钮 根据选择信息开始打开串口 -- 根据选择的SN是否输入-->输入之后校验版本-->通过之后生成测试按钮 这个时候开始变成暂停 -->
            // 点击暂停-->不触发任何事件只是暂停-->点击开始再次开始-但是需要重新校验版本 这个时候有可能更换设备

            //if (IsVer)
            //{
            //    return true;
            //}
            bool bol = false;
            if (string.IsNullOrWhiteSpace(BillNo.Text))
            {
                msg = "请填写单据编号!";
                return bol;
            }
            if (!_validationRegex.IsMatch(BillNo.Text))
            {
                msg = "单据编号格式不正确,请使用以下格式：MO开头+6位数字（例如：MO123456)!";
                return bol;
            }
            if (PlanLst.SelectedValue.ToLong() == 0)
            {
                msg = "请选择测试方案!";
                return bol;
            }

            formModel.Comstr = CombPorts.SelectedValue.ToString();
            formModel.BoTe = ComBote.SelectedItem.ToInt();
            formModel.WorkNo = BillNo.Text;
            formModel.PlanID = PlanLst.SelectedValue.ToLong();
            formModel.PlanName = PlanLst.Text.Trim();
            formModel.IsHander = 1;
            formModel.IsAuto = 0;

            //判断是否存在SN码 这样判断是为了 第一次点击开始的是hiSNCode一定是空的 第二次点击暂停就已经有值了 第三次点击也是不会进入的
            //只有当点击结束的时候 才会清空
            if (radiobtnHave.Checked && string.IsNullOrWhiteSpace(formModel.SNCode))
            {
                //如果选择了有SN码,那么就开始弹窗
                formModel.IsHave = true;
                while (formModel.IsHave)
                {
                    //如果选择了有SN码,那么就开始弹窗
                    WorkNoDialog workNoDialog = new WorkNoDialog();
                    DialogResult dialogResult = workNoDialog.ShowDialog();
                    if (dialogResult == DialogResult.OK)
                    {
                        formModel.SNCode = workNoDialog.SNCode;
                        formModel.IsHave = false;
                    }
                    else if (dialogResult == DialogResult.Cancel)
                    {
                        //就彻底结束 等待关闭
                        formModel.IsHave = false;
                        _isRunning = false;
                        workNoDialog.Close();
                        msg = "取消扫描SN编码,请重新选择";
                        return false;
                    }
                    else
                    {
                        MessageBox.Show("请输入测试SN码!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }

            //开始锁定
            CombPorts.Enabled = false;
            ComBote.Enabled = false;
            BillNo.Enabled = false;
            PlanLst.Enabled = false;
            radiobtnHave.Enabled = false;
            radioButton2.Enabled = false;
            IsVer = true;
            bol = true;
            AppInfo.formModel = formModel;
            WriteLog();
            return bol;
        }

        /// <summary>
        /// 开始/暂停
        /// </summary>
        /// <param name="sender"> </param>
        /// <param name="e"> </param>
        private void btnStop_Click(object sender, EventArgs e)
        {
            //点击开始之后就无法在编辑 串口信息、账号信息、工单信息、产品版本、扫码规则等，
            string msg = string.Empty;
            var bol = Verification(out msg);
            if (!bol)
            {
                MessageBox.Show(msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!IsCanTest(formModel))
            {
                AppInfo.formModel.SNCode = string.Empty;
                MessageBox.Show("测试方案与当前机器版本不符合!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            BuildCommand();
            NewSize();
            if (!_isRunning)
            {
                // 状态：未运行 -> 开始运行
                StartAutomation();
            }
            else
            {
                if (_isPaused)
                {
                    // 状态：暂停中 -> 继续运行
                    ResumeAutomation();
                }
                else
                {
                    // 状态：运行中 -> 暂停
                    PauseAutomation();
                }
            }
        }

        /// <summary>
        /// 暂停自动化测试
        /// </summary>
        private void PauseAutomation()
        {
            _isPaused = true;
            btnStop.Text = "开始";
        }

        /// <summary>
        /// 恢复自动化测试
        /// </summary>
        private void ResumeAutomation()
        {
            _isPaused = false;
            btnStop.Text = "暂停";
        }

        /// <summary>
        /// 开始自动化测试
        /// </summary>
        private void StartAutomation()
        {
            // 初始化状态
            _isRunning = true;
            _isPaused = false;
            _currentCommandIndex = 0;
            _cts = new CancellationTokenSource();
            btnStop.Text = "暂停";
            btnStop.Enabled = true; // 确保按钮可用

            // 保存当前命令列表（排序后）
            _currentCommands = AppInfo.commandsModels.OrderBy(x => x.Sort).ToList();

            // 开始执行命令序列
            _ = ExecuteCommandsAsync(_cts.Token);
        }

        /// <summary>
        /// 异步执行命令序列
        /// </summary>
        /// <param name="cancellationToken"> </param>
        /// <returns> </returns>
        private async Task ExecuteCommandsAsync(CancellationToken cancellationToken)
        {
            try
            {
                // 重置滚动记录
                _lastScrolledIndex = -1;
                bool isFirstEnterLoop = true; // 标记是否首次进入当前命令循环
                while (_currentCommandIndex < _currentCommands.Count && !cancellationToken.IsCancellationRequested && !userCancelled)
                {
                    // 如果处于暂停状态，等待恢复
                    while (_isPaused && !cancellationToken.IsCancellationRequested)
                    {
                        await Task.Delay(100); // 短暂延迟，减少CPU占用

                        //CommonTools.Delay(100);
                    }

                    // 检查是否需要取消
                    if (cancellationToken.IsCancellationRequested)
                        break;

                    // 执行当前命令（带重试机制）
                    var currentCmd = _currentCommands[_currentCommandIndex];
                    bool isSuccess = false;

                    //重试次数
                    retryCount = 0;

                    //标记是否已显示过提示框
                    hasPrompted = false;

                    //标记用户是否取消
                    userCancelled = false;

                    // 重试循环：最多重试_maxRetryCount次
                    while (retryCount < _maxRetryCount && !isSuccess && !cancellationToken.IsCancellationRequested)
                    {
                        // 检查暂停状态（重试过程中也需要响应暂停）
                        while (_isPaused && !cancellationToken.IsCancellationRequested)
                        {
                            await Task.Delay(100);
                        }

                        if (cancellationToken.IsCancellationRequested)
                            break;

                        // 执行命令
                        isSuccess = AutoArtCan(currentCmd.ActName, currentCmd.Name, currentCmd.ID.Value);
                        if (isFirstEnterLoop && _currentCommandIndex != _lastScrolledIndex)
                        {
                            // 【新增】找到当前命令对应的按钮
                            var currentBtn = GetButtonByCommandId(currentCmd.ID.Value);

                            // 【新增】滚动到当前按钮（确保在UI线程执行）
                            if (currentBtn != null)
                            {
                                if (BoxPanel.InvokeRequired)
                                {
                                    // 跨线程调用UI操作
                                    BoxPanel.Invoke(new Action(() =>
                                    {
                                        ScrollToCurrentButton(currentBtn);
                                    }));
                                }
                                else
                                {
                                    ScrollToCurrentButton(currentBtn);
                                }

                                // 更新上一次滚动的索引
                                _lastScrolledIndex = _currentCommandIndex;
                            }
                            isFirstEnterLoop = false; // 已滚动，标记为非首次
                        }

                        // 如果失败且未达到最大重试次数，则询问用户是否重试
                        if (!isSuccess && retryCount < _maxRetryCount)
                        {
                            // 在UI线程显示确认对话框
                            DialogResult result = DialogResult.Cancel;
                            if (this.InvokeRequired)
                            {
                                this.Invoke(new Action(() =>
                                {
                                    result = MessageBox.Show(
                                        $"执行失败，是否进行第 {retryCount + 1} 次重试？（共 {_maxRetryCount} 次）",
                                        "执行失败",
                                        MessageBoxButtons.YesNo,
                                        MessageBoxIcon.Question
                                    );
                                }));
                            }
                            else
                            {
                                result = MessageBox.Show(
                                    $"执行失败，是否进行第 {retryCount + 1} 次重试？（共 {_maxRetryCount} 次）",
                                    "执行失败",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question
                                );
                            }

                            if (result == DialogResult.Yes)
                            {
                                retryCount++;

                                // 显示重试提示
                                UpdateStatus($"执行失败,重试第 {retryCount} 次(共 {_maxRetryCount} 次)", currentCmd.ID.Value);
                                await Task.Delay(_retryInterval, cancellationToken);
                            }
                            else
                            {
                                // 用户取消重试，标记状态并退出循环
                                userCancelled = true;
                                break; // 关键：立即退出重试循环，避免弹窗相关逻辑残留
                            }
                        }
                    }

                    // 处理最终结果
                    if (userCancelled)
                    {
                        // 1. 先停止执行并禁用按钮
                        StopAndDisable();

                        // 2. 给出提示框 在关闭当前窗体 便于修改测方案
                        PlanOver("未通过测试,结束当前测试方案!");
                        return;
                    }
                    else if (!isSuccess)
                    {
                        // 1. 先停止执行并禁用按钮
                        StopAndDisable();

                        // 2. 给出提示框 在关闭当前窗体 便于修改测方案
                        PlanOver("未通过测试,结束当前测试方案!");

                        return;
                    }

                    // 移动到下一个命令
                    _currentCommandIndex++;

                    // 延迟2秒（可根据需要调整）
                    if (_currentCommandIndex < _currentCommands.Count)
                    {
                        //CommonTools.Delay(2000);

                        await Task.Delay(2000, cancellationToken);
                    }
                    if (_currentCommandIndex == _currentCommands.Count)
                    {
                        //说明已经彻底结束了! 但是不需要处理 只需要提示测试结束 请更换SNCODE
                        // 1. 先停止执行并禁用按钮
                        StopAndDisable();

                        // 2. 给出提示框 在关闭当前窗体 便于修改测方案
                        PlanOver("测试结束,请扫描SNCode进行新的测试!");
                    }
                }
            }
            catch (TaskCanceledException)
            {
                // 预期的取消操作，无需处理
            }
            finally
            {
                // 如果不是因为失败而停止，正常重置状态（保持按钮可用）
                if (_isRunning)
                {
                    //ResetAutomationState(false);
                }
            }
        }

        /// <summary>
        /// 停止执行并禁用按钮
        /// </summary>
        private void StopAndDisable()
        {
            _isRunning = false;
            _isPaused = false;

            // 在UI线程更新状态
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() =>
                {
                    btnStop.Text = "开始";
                    btnStop.Enabled = false; // 禁用按钮
                }));
            }
            else
            {
                btnStop.Text = "开始";
                btnStop.Enabled = false; // 禁用按钮
            }
        }

        // 重置自动化状态
        // 参数: isDisabled - 是否禁用按钮
        private void ResetAutomationState(bool isDisabled = false)
        {
            _isRunning = false;
            _isPaused = false;
            _currentCommandIndex = -1;

            // 在UI线程更新状态
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() =>
                {
                    btnStop.Text = "开始";
                    btnStop.Enabled = !isDisabled;
                }));
            }
            else
            {
                btnStop.Text = "开始";
                btnStop.Enabled = !isDisabled;
            }
        }

        #endregion 开始/暂停

        #region 关闭测试计划

        public void ClosePlan()
        {
            // 取消可能正在执行的任务
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                _cts.Cancel();
                _cts.Dispose();
            }
        }

        #endregion 关闭测试计划

        #region 结束当前测试计划

        /// <summary>
        /// 未通过
        /// </summary>
        public void PlanOver(string msg)
        {
            ClosePlan();

            //DialogResult result = MessageBox.Show("未通过测试,结束当前测试方案!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult result = MessageBox.Show(msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (result == DialogResult.OK)
            {
                AppInfo.IsCan = false;
                BuildCommand();

                //结束对话框之后之允许修改SN码 并重新生成一次命令
                if (radiobtnHave.Checked)
                {
                    formModel.IsHave = true;
                    while (formModel.IsHave)
                    {
                        //如果选择了有SN码,那么就开始弹窗
                        WorkNoDialog workNoDialog = new WorkNoDialog();

                        // 只调用一次ShowDialog()，保存结果
                        DialogResult dialogResult = workNoDialog.ShowDialog();
                        if (dialogResult == DialogResult.OK)
                        {
                            formModel.SNCode = workNoDialog.SNCode;
                            formModel.IsHave = false;
                            _isRunning = false;
                            _isPaused = false;
                            userCancelled = false;
                            btnStop_Click(null, null);
                        }
                        else if (dialogResult == DialogResult.Cancel || dialogResult == DialogResult.None)
                        {
                            //就彻底结束 等待关闭
                            formModel.IsHave = false;
                            _isRunning = false;
                            workNoDialog.Close();
                            return;
                        }
                        else
                        {
                            MessageBox.Show("请输入测试SN码!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            formModel.SNCode = string.Empty;
                        }
                    }
                    btnStop.Enabled = true;
                }
                else
                {
                    btnStop.Enabled = true;
                }
            }
        }

        #endregion 结束当前测试计划

        #region 自动化测试

        /// <summary>
        /// 自动化测试调用方法
        /// </summary>
        /// <param name="Code"> </param>
        /// <param name="Name"> </param>
        public bool AutoArtCan(string Code, string Name, long ID)
        {
            //返回值
            bool bol = false;

            //通过BtnName找到当前按钮
            //var btn = GetButtonByName(Name);
            var btn = FindTestPlanButtonByID(this, ID);
            ScrollToCurrentButton(btn);
            string buttonText = btn?.Text; // 获取按钮文本
            string buttonName = btn?.Name; // 获取按钮名称
            string buttonType = btn?.CommandType.ToString(); // 获取按钮名称
            string CommandImg = btn?.CommandImg.ToString(); // 获取按钮图片属性
            int? Commandsort = btn?.CommandDesc; // 获取按钮名称
            long? CommandKey = btn?.CommandKey; // 获取按钮ID
            string? commandtext = btn?.commandtext; // 获取按钮ID
            int? Ctime = btn?.CommandTime; // 获取按钮是否日期范围
            var panel = GetPanelByName(CommandKey + "Panel");
            var panellable = GetLabelByName(CommandKey + "panelLabel");
            serialPortSingleton = SerialPortSingleton.Instance;
            if (serialPortSingleton != null && serialPortSingleton._serialPort.IsOpen)
            {
                try
                {
                    //在这里判断一下 命令属于什么类型的
                    //提示性的需要进行messageboxshow
                    switch (buttonType)
                    {
                        case "1":

                            Image image = null;

                            //不为空的时候 获取一下图像信息
                            if (!string.IsNullOrWhiteSpace(CommandImg))
                            {
                                image = Imgpath(CommandImg);
                            }

                            //提示型的 需要弹出对话框
                            DialogResult result = ImgMessageBox.Show(buttonName, "确认", image);
                            if (result == DialogResult.OK)
                            {
                                CWriteLog.Write("成功", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->成功");

                                WriteLog(buttonName, buttonText, "成功", Commandsort.Value, "成功", "成功", "0");
                                panel.BackColor = Color.MediumSpringGreen;
                                panellable.Text = "已通过";
                                bol = true;
                            }
                            else
                            {
                                WriteLog(buttonName, buttonText, "失败", Commandsort.Value, "失败", "失败", "0", 0);
                                CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->失败");

                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                                bol = false;
                            }
                            break;

                        case "2":
                            buttonName = buttonName.Split('-')[0];

                            if (buttonName.ToUpper().StartsWith("5AA50F0106"))
                            {
                                var time = Tools.GetCurrentTimeBytes();
                                byte[] fixedFramePrefix = { 0x5A, 0xA5, 0x0F, 0x01, 0x06 }; // 固定前5字节
                                byte[] dataField = fixedFramePrefix.Concat(time).ToArray();

                                //获取最终发送命令
                                buttonName = Tools.ByteToHexString(dataField);

                                //开始计算CRC校验位
                                buttonName = SerialPortTool.GetCombinedHex(buttonName.ToUpper(), "H");

                                //日志准备
                                CWriteLog.Write("命令转换", $"发送时间-->{DateTime.Now},发送命令-->{buttonName}");
                            }

                            //命令形式的
                            serialPortSingleton.SetData_Hex("", buttonName, serialPortSingleton._serialPort);
                            CommonTools.Delay(300);
                            var GetData = serialPortSingleton.GetHexDataToString(serialPortSingleton._serialPort);

                            //获取校验位和校验值 进行对比
                            //这里重新取出一次命令
                            buttonName = btn.Name.Split('-')[0];
                            var checkbitinfo = AppInfo.commandsModels.Where(x => x.ActName == buttonName && x.Sort == Commandsort);
                            var CheckBit = checkbitinfo.FirstOrDefault().CheckBit.Value;
                            var CheckValue = checkbitinfo.FirstOrDefault().CheckValue;
                            if (string.IsNullOrWhiteSpace(GetData))
                            {
                                //记录一下
                                CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->{GetData}");
                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                                WriteLog(buttonName, buttonText, GetData, 0, CheckValue, GetData, CheckBit.ToString(), 0);
                                break;
                            }

                            var jiaoyanValue = Convert.ToInt32(GetData.Substring(CheckBit - 2, 2), 16);

                            //判断是否是时间类型
                            if (Ctime != (int)CommandTime.时间)
                            {
                                if (jiaoyanValue == CheckValue.ToInt())
                                {
                                    CWriteLog.Write("成功", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->{GetData},校验值是{CheckValue},返回校验位是{jiaoyanValue}");
                                    WriteLog(buttonName, buttonText, GetData, Commandsort.Value, CheckValue, jiaoyanValue.ToString(), CheckBit.ToString());
                                    panel.BackColor = Color.MediumSpringGreen;
                                    panellable.Text = "已通过";
                                    bol = true;
                                }
                                else
                                {
                                    //记录一下
                                    CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->{GetData},校验值是{CheckValue},,返回校验位是{jiaoyanValue}");
                                    panel.BackColor = Color.Red;
                                    panellable.Text = "未通过";
                                    WriteLog(buttonName, buttonText, GetData, Commandsort.Value, CheckValue, jiaoyanValue.ToString(), CheckBit.ToString(), 0);
                                    bol = false;
                                }
                            }
                            else
                            {
                                if (jiaoyanValue >= CheckValue.ToInt())
                                {
                                    CWriteLog.Write("成功", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->{GetData},校验值是{CheckValue},返回校验位是{jiaoyanValue}");
                                    WriteLog(buttonName, buttonText, GetData, Commandsort.Value, CheckValue, jiaoyanValue.ToString(), CheckBit.ToString());
                                    panel.BackColor = Color.MediumSpringGreen;
                                    panellable.Text = "已通过";
                                    bol = true;
                                }
                                else
                                {
                                    //记录一下
                                    CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->{GetData},校验值是{CheckValue},返回校验位是{jiaoyanValue}");
                                    panel.BackColor = Color.Red;
                                    panellable.Text = "未通过";
                                    WriteLog(buttonName, buttonText, GetData, Commandsort.Value, CheckValue, jiaoyanValue.ToString(), CheckBit.ToString(), 0);
                                    bol = false;
                                }
                            }

                            break;

                        case "3":
                            buttonName = buttonName.Split('-')[0];
                            var targetIp = AppInfo.sysConfigs.Where(x => x.ConfigName == "TCPSERVER" && x.ConfigType == "系统参数");
                            if (string.IsNullOrWhiteSpace(targetIp.FirstOrDefault().ConfigValue))
                            {
                                UpdateStatus($"执行失败,IP地址为空", CommandKey.Value);
                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                                WriteLog(buttonName, buttonText, "", 0, "", "", "", 0);
                                break;
                            }
                            if (!CommonTools.IsValidIPv4(targetIp.FirstOrDefault().ConfigValue))
                            {
                                UpdateStatus($"执行失败,{targetIp.FirstOrDefault().ConfigValue}无法转成本机IP地址", CommandKey.Value);

                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                                WriteLog(buttonName, buttonText, "", 0, "", "", "", 0);
                                break;
                            }

                            //获取发送的IP地址
                            var checkinfo = AppInfo.commandsModels.Where(x => x.ActName == buttonName && x.Sort == Commandsort);

                            var IPValue = checkinfo.FirstOrDefault().CheckValue;
                            TcpTools tcpTools = new TcpTools();
                            string res = string.Empty;
                            try
                            {
                                tcpTools.StartServer(targetIp.FirstOrDefault().ConfigValue, buttonName);
                                CommonTools.Delay(1500);
                                res = tcpTools.lastClientResponse;
                                CWriteLog.Write("TCP返回内容", $"返回内容{res}");
                                if (!string.IsNullOrWhiteSpace(res))
                                {
                                    if (res.StartsWith("HK01"))
                                    {
                                        CWriteLog.Write("TCP监听", $"返回内容是{res}重新发送");

                                        //包含了HK01 所以要排除掉 重新发送一次请求
                                        using (TcpClient tcpClient = tcpTools.tcpListener.AcceptTcpClient())
                                        {
                                            // 获取客户端信息
                                            var clientEndPoint = tcpClient.Client.RemoteEndPoint as IPEndPoint;
                                            string clientInfo = $"{clientEndPoint?.Address}:{clientEndPoint?.Port}";
                                            CWriteLog.Write("TCP监听", $"重新发送的客户端连接 {clientInfo}");

                                            // 处理客户端消息，传递hex命令参数，并获取响应
                                            res = tcpTools.HandleClientMessage(tcpClient, clientInfo, buttonName);
                                            CWriteLog.Write("TCP监听", $"最后一次返回内容是{res}");
                                        }
                                    }
                                }
                                tcpTools.StopServer();
                            }
                            catch (Exception ex)
                            {
                                CWriteLog.Write("TCP监控出现异常", $"错误内容是{ex.Message}--->{ex.InnerException}");
                            }
                            finally
                            {
                                tcpTools.StopServer();
                                CWriteLog.Write("TCP监控", $"监听结束!");
                            }

                            //开始判断
                            if (!string.IsNullOrWhiteSpace(res))
                            {
                                CWriteLog.Write("TCP监控", $"最终返回内容{res}");
                                res = Tools.ExtractIpBySplit(res);

                                //这个地方 res 有可能是IP地址 也有可能是HK01 YDKJ 那么就需要判断
                                if (Tools.IsValidIPAddress(res))
                                {
                                    if (Tools.AreIPsEqual(res, IPValue))
                                    {
                                        CWriteLog.Write("成功", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->{res},校验值是{IPValue},返回校验位是{0}");
                                        WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue, "0");

                                        panel.BackColor = Color.MediumSpringGreen;
                                        panellable.Text = "已通过";
                                        bol = true;
                                    }
                                    else
                                    {
                                        CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{res},校验值是{IPValue},返回校验是{res}");

                                        panel.BackColor = Color.Red;
                                        panellable.Text = "未通过";
                                        WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue.ToString(), "0", 0);
                                    }
                                }
                                else
                                {
                                    CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{res},校验值是{IPValue},返回校验是{res}");

                                    panel.BackColor = Color.Red;
                                    panellable.Text = "未通过";
                                    WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue.ToString(), "0", 0);
                                    ////说明是字符串 那么就开始判断是不是HK01了
                                    //var str = AppInfo.sysConfigs.Where(x => x.ConfigName == "主机网络返回" && x.ConfigType == "系统参数");
                                    //var content = str.FirstOrDefault().ConfigValue;
                                    //var cons = content.Split(',');
                                    //foreach (var item in cons)
                                    //{
                                    //    // item 有可能是 KH01
                                    //    if (res.Contains(item))
                                    //    {
                                    //        CWriteLog.Write("成功", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->{res},校验值是{item},返回校验位是{0}");
                                    //        WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue, "0");
                                    //        panel.BackColor = Color.MediumSpringGreen;
                                    //        panellable.Text = "已通过";
                                    //        break;
                                    //    }
                                    //    else
                                    //    {
                                    //        CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{res},校验值是{item},返回校验是{res}");
                                    //        panel.BackColor = Color.Red;
                                    //        panellable.Text = "未通过";
                                    //        WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue.ToString(), "0", 0);
                                    //        break;
                                    //    }
                                    //}
                                }
                            }
                            else
                            {
                                //记录一下
                                CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},发送命令-->{buttonName},返回内容-->{res},校验值是{IPValue},返回校验是{res}");
                                panel.BackColor = Color.Red;
                                panellable.Text = "未通过";
                                WriteLog(buttonName, buttonText, res, Commandsort.Value, IPValue, IPValue.ToString(), "0", 0);
                            }
                            break;

                        case "4":

                            //代表是复合型函数 需要拆掉
                            var da = JsonConvert.DeserializeObject<List<Command>>(commandtext);
                            if (da.Count > 0)
                            {
                                da = da.OrderBy(x => x.ActSort).ToList();
                                List<bool> onlineStatusList = new List<bool>();
                                int index = 0;
                                foreach (var item in da)
                                {
                                    index++;
                                    CommonTools.Delay(300);
                                    bool hasFalse = onlineStatusList.Contains(false);
                                    if (hasFalse)
                                    {
                                        panel.BackColor = Color.Red;
                                        panellable.Text = "未通过";
                                        WriteLog(buttonName, buttonText, "失败", Commandsort.Value, "失败", "失败", "0", 0);
                                        break;
                                    }
                                    switch (item.CommandType)
                                    {
                                        case 1:
                                            Image imagefh = null;

                                            //不为空的时候 获取一下图像信息
                                            if (!string.IsNullOrWhiteSpace(item.imgPath))
                                            {
                                                imagefh = Imgpath(item.imgPath);
                                            }

                                            //提示型的 需要弹出对话框
                                            DialogResult resultfh = ImgMessageBox.Show("提示内容", "标题", imagefh);
                                            if (resultfh == DialogResult.OK)
                                            {
                                                onlineStatusList.Add(true);
                                            }
                                            else
                                            {
                                                onlineStatusList.Add(false);
                                            }
                                            break;

                                        case 2:

                                            double scaleFactor = 100000000;
                                            serialPortSingleton._serialPort.DiscardInBuffer();

                                            //选择命令型的
                                            serialPortSingleton.SetData_Hex("", item.ActName, serialPortSingleton._serialPort);
                                            CommonTools.Delay(300);
                                            var fhGetData = serialPortSingleton.GetHexDataToString(serialPortSingleton._serialPort);
                                            if (fhGetData.StartsWith("010410"))
                                            {
                                                CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,接收内容是{fhGetData}");
                                                var checkbitinf = da.Where(x => x.ActName == item.ActName && x.ActSort == item.ActSort);
                                                var CheckBi = checkbitinf.FirstOrDefault().CheckBit.ToInt();
                                                CWriteLog.Write("复合命令", $"开始测试{CheckBi}路电压");

                                                var hexString = fhGetData.Substring(6, 32);
                                                int segmentCount = hexString.Length / 4;
                                                string[] segments = new string[segmentCount];
                                                int startIndex = CheckBi * 4;
                                                segments[CheckBi] = hexString.Substring(startIndex, 4);
                                                string rawValue = segments[CheckBi];
                                                if (rawValue == "0000")
                                                {
                                                    CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,获得的数据是{rawValue}计算的电压电流值是0");
                                                    onlineStatusList.Add(false);
                                                }
                                                else
                                                {
                                                    double result1 = HexConverter​.ConvertHexToDecimal(rawValue);
                                                    CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,获得的数据是{rawValue}计算的电压电流值是{result1}");
                                                    if (10 < result1 && result1 < 15)
                                                    {
                                                        onlineStatusList.Add(true);
                                                    }
                                                }

                                                //CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,接收内容是{fhGetData}");
                                                //var hexString = fhGetData.Substring(6, 32);
                                                //int segmentCount = hexString.Length / 4;
                                                //string[] segments = new string[segmentCount];

                                                //CWriteLog.Write("复合命令", $"开始测试{CheckBi}路电压");

                                                //var hexString = fhGetData.Substring(6, 32);
                                                //int segmentCount = hexString.Length / 4;
                                                //string[] segments = new string[segmentCount];
                                                //int startIndex = CheckBi * 4;
                                                //segments[CheckBi] = hexString.Substring(startIndex, 4);
                                                //string rawValue = segments[CheckBi];
                                                //if (rawValue == "0000")
                                                //{
                                                //    CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,获得的数据是{rawValue}计算的电压电流值是0");
                                                //    onlineStatusList.Add(false);
                                                //}
                                                //else
                                                //{
                                                //    double result1 = HexConverter​.ConvertHexToDecimal(rawValue);
                                                //    CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,获得的数据是{rawValue}计算的电压电流值是{result1}");
                                                //    if (10 < result1 && result1 < 15)
                                                //    {
                                                //        onlineStatusList.Add(true);
                                                //    }
                                                //}
                                                //for (int i = 0; i < segmentCount; i++)
                                                //{
                                                //    int startIndex = i * 4;
                                                //    segments[i] = hexString.Substring(startIndex, 4);
                                                //    string rawValue = segments[i];
                                                //    if (rawValue != "0000")
                                                //    {
                                                //        double result1 = HexConverter​.ConvertHexToDecimal(rawValue);
                                                //        CWriteLog.Write("复合命令", $"开始执行第{index}个命令,指令性,读取电压电流值,获得的数据是{rawValue}计算的电压电流值是{result1}");

                                                //        if (10 < result1 && result1 < 15)
                                                //        {
                                                //            CWriteLog.Write("复合命令读取电压电流值", $"开始执行第{index}个命令,读取电压电流值,结果是true");
                                                //            onlineStatusList.Add(true);
                                                //        }
                                                //        else if (0 < result1 && result1 < 3)
                                                //        {
                                                //            CWriteLog.Write("复合命令读取电压电流值", $"开始执行第{index}个命令,读取电压电流值,结果是true");
                                                //            onlineStatusList.Add(true);
                                                //        }
                                                //        else
                                                //        {
                                                //            CWriteLog.Write("复合命令读取电压电流值", $"开始执行第{index}个命令,指令性,结果是false");
                                                //            onlineStatusList.Add(false);
                                                //            break;
                                                //        }
                                                //    }
                                                //}
                                            }
                                            else if (fhGetData.StartsWith("0105000"))
                                            {
                                                //说明是继电器 判断一下是否一致接口
                                                if (item.CheckValue.Equals(fhGetData))
                                                {
                                                    //说明通过
                                                    onlineStatusList.Add(true);
                                                }
                                                else
                                                {
                                                    onlineStatusList.Add(false);
                                                }
                                            }
                                            else
                                            {
                                                //到这里可能是执行自己的程序 那么就按照正常的解析
                                                serialPortSingleton.SetData_Hex("", item.ActName, serialPortSingleton._serialPort);
                                                CommonTools.Delay(1700);
                                                var sGetData = serialPortSingleton.GetHexDataToString(serialPortSingleton._serialPort);

                                                //获取校验位和校验值 进行对比
                                                var checkbitinf = da.Where(x => x.ActName == item.ActName && x.ActSort == item.ActSort);
                                                var CheckBi = checkbitinf.FirstOrDefault().CheckBit.ToInt();
                                                var CheckValu = checkbitinf.FirstOrDefault().CheckValue;
                                                if (string.IsNullOrWhiteSpace(sGetData))
                                                {
                                                    onlineStatusList.Add(false);
                                                }

                                                var jiaoyanValu = Convert.ToInt32(sGetData.Substring(CheckBi - 2, 2), 16);

                                                if (jiaoyanValu == CheckValu.ToInt())
                                                {
                                                    onlineStatusList.Add(true);
                                                }
                                                else
                                                {
                                                    //记录一下
                                                    onlineStatusList.Add(false);
                                                }
                                            }
                                            break;

                                        default:
                                            break;
                                    }
                                }

                                bool allTrue1 = onlineStatusList.All(status => status);
                                if (allTrue1)
                                {
                                    WriteLog(buttonName, buttonText, "成功", Commandsort.Value, "成功", "成功", "0");
                                    panel.BackColor = Color.MediumSpringGreen;
                                    panellable.Text = "已通过";
                                    bol = true;
                                }
                            }
                            break;

                        default:
                            break;
                    }
                }
                catch (Exception ex)
                {
                    CWriteLog.Write("失败", $"发送时间-->{DateTime.Now},指令名称--->{buttonText},发送命令-->{buttonName},返回内容-->{ex.Message}");
                    MessageBox.Show($"出现错误命令不支持");
                    bol = false;
                    panel.BackColor = Color.Red;
                    panellable.Text = "未通过";
                    WriteLog(buttonName, buttonText, ex.Message, Commandsort.Value, "异常", "失败", "0", 0);
                }
                LoadLog();
            }
            else
            {
                MessageBox.Show("请打开串口!");
                bol = false;
            }
            return bol;
        }

        #endregion 自动化测试

        #region 自定义BUTTON搜索

        public TestPlanButton FindTestPlanButtonByID(Control parent, long targetID)
        {
            foreach (Control c in parent.Controls)
            {
                // 如果是TestPlanButton且ID匹配
                if (c is TestPlanButton btn && btn.CommandKey == targetID)
                {
                    return btn;
                }

                // 递归查找子控件
                var childResult = FindTestPlanButtonByID(c, targetID);
                if (childResult != null)
                {
                    return childResult;
                }
            }
            return null;
        }

        #endregion 自定义BUTTON搜索

        #region 更改UI上的测试次数

        // 更新状态显示（确保在UI线程执行）
        private void UpdateStatus(string message, long ID)
        {
            var btn = FindTestPlanButtonByID(this, ID);
            long? CommandKey = btn.CommandKey; // 获取按钮名称
            var panellable = GetLabelByName(CommandKey + "testlabel");

            // 如果有状态标签控件则更新标签
            if (panellable != null)
            {
                if (panellable.InvokeRequired)
                {
                    panellable.Invoke(new Action<string, long>(UpdateStatus), message, ID);
                }
                else
                {
                    panellable.Text = message;
                }
            }
            else
            {
                CWriteLog.Write("", "");
            }
        }

        #endregion 更改UI上的测试次数

        #region 滚动到按钮位置

        private void ScrollToCurrentButton(TestPlanButton targetBtn)
        {
            if (targetBtn == null || BoxPanel == null)
                return;

            // 【修正1】正确计算可视区域（AutoScrollPosition是偏移量，需取负值）
            int scrollX = BoxPanel.AutoScrollPosition.X;
            int scrollY = BoxPanel.AutoScrollPosition.Y;

            // 可视区域的实际左上角坐标 = (-scrollX, -scrollY)
            Rectangle visibleRect = new Rectangle(
                -scrollX,          // 可见区域左上角X
                -scrollY,          // 可见区域左上角Y
                BoxPanel.ClientSize.Width,  // 可见宽度
                BoxPanel.ClientSize.Height  // 可见高度
            );

            // 【修正2】获取按钮在Panel中的绝对坐标（包含滚动偏移）
            Rectangle btnRect = new Rectangle(
                targetBtn.Left,
                targetBtn.Top,
                targetBtn.Width,
                targetBtn.Height
            );

            // 【优化】添加缓冲区域（10px），避免边缘微小偏差导致的滚动
            int buffer = 10;
            visibleRect.Inflate(-buffer, -buffer); // 向内收缩10px作为有效区域

            // 按钮完全在可视区域内时，不滚动
            if (visibleRect.Contains(btnRect))
            {
                return;
            }

            // 计算目标位置（按钮顶部距离可视区域顶部10px）
            int targetY = targetBtn.Top - 10;
            targetY = Math.Max(0, targetY);
            targetY = Math.Min(targetY, BoxPanel.VerticalScroll.Maximum);

            // 执行平滑滚动
            SmoothScrollTo(targetY);
        }

        /// <summary>
        /// 平滑滚动到目标位置（减少跳动感）
        /// </summary>
        private void SmoothScrollTo(int targetY)
        {
            if (BoxPanel == null) return;

            // 【优化1】停止并释放上一次的定时器（关键！）
            if (_scrollTimer != null)
            {
                _scrollTimer.Stop();
                _scrollTimer.Dispose();
                _scrollTimer = null;
            }

            // 获取当前滚动位置（注意：AutoScrollPosition.Y是偏移量，需转换为实际位置）
            int currentY = -BoxPanel.AutoScrollPosition.Y;
            int step = 15; // 减小步长，更平滑
            int interval = 15; // 延长间隔，减少刷新频率

            // 【优化2】如果距离很近（<30px），直接定位（避免微小滚动的跳动）
            if (Math.Abs(currentY - targetY) <= 30)
            {
                BoxPanel.AutoScrollPosition = new Point(0, targetY);
                return;
            }

            // 创建新的滚动定时器
            _scrollTimer = new System.Windows.Forms.Timer();
            _scrollTimer.Interval = interval;
            _scrollTimer.Tick += (s, e) =>
            {
                // 计算下一步位置（根据距离动态调整步长，越近越慢）
                int distance = Math.Abs(currentY - targetY);
                int currentStep = distance < 100 ? step / 2 : step;

                if (distance <= currentStep)
                {
                    // 到达目标，停止滚动
                    BoxPanel.AutoScrollPosition = new Point(0, targetY);
                    _scrollTimer.Stop();
                    _scrollTimer.Dispose();
                    _scrollTimer = null;
                }
                else
                {
                    // 向目标位置移动
                    currentY = currentY < targetY ? currentY + currentStep : currentY - currentStep;
                    BoxPanel.AutoScrollPosition = new Point(0, currentY);
                }
            };
            _scrollTimer.Start();
        }

        /// <summary>
        /// 根据命令ID查找对应的按钮
        /// </summary>
        private TestPlanButton GetButtonByCommandId(long commandId)
        {
            // 从存储的按钮列表中，找到CommandKey（即ID）匹配的按钮
            return _allTestButtons.FirstOrDefault(btn =>
                btn.CommandKey == commandId // 假设CommandKey是字符串类型的ID

            // 若CommandKey是int类型，直接比较：btn.CommandKey == commandId
            );
        }

        #endregion 滚动到按钮位置

        #region 窗体Size+1

        public void NewSize()
        {
            // 获取当前尺寸
            Size currentSize = this.Size;

            // 计算新尺寸
            Size newSize = new Size(
                currentSize.Width + 1,
                currentSize.Height + 1
            );
            this.Size = newSize;
        }

        #endregion 窗体Size+1

        #region 等待

        /// <summary>
        /// 等待客户端连接
        /// </summary>
        /// <param name="timeoutMs"> 超时时间（毫秒） </param>
        /// <returns> 是否连接成功 </returns>
        private bool WaitForClientConnection(int timeoutMs)
        {
            int elapsed = 0;
            while (elapsed < timeoutMs)
            {
                if (!string.IsNullOrEmpty(tcpServer?.CurrentClientInfo()))
                {
                    return true;
                }
                Thread.Sleep(100);
                elapsed += 100;
            }
            return false;
        }

        #endregion 等待
    }
}