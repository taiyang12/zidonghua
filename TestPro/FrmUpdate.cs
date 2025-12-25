using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Net;
using Test.Retirement.Extensions;
using Test.Retirement.Model.TableEntity.Main;

namespace TestPro
{
    public partial class FrmUpdate : Form
    {
        #region 私有字段

        // 新增：保存主窗体引用
        private readonly Form _mainForm;

        // 版本信息（从服务器获取）
        private readonly Account _updateInfo;

        // 主程序路径（用于关闭主程序）
        private readonly string _mainExePath;

        // 升级程序路径
        private readonly string _updaterExePath;

        // 临时下载路径（升级包）
        private readonly string _tempZipPath;

        // 服务器地址
        private readonly string _UpdateUrl;

        // 取消令牌（控制下载取消）
        private readonly BackgroundWorker _downloadWorker = new BackgroundWorker();

        #endregion 私有字段

        #region 构造函数

        /// <summary>
        /// 初始化更新弹窗
        /// </summary>
        /// <param name="currentVersion"> 当前版本 </param>
        /// <param name="updateInfo"> 服务器最新版本信息 </param>
        /// <param name="mainExePath"> 主程序路径 </param>
        public FrmUpdate(Form form, string currentVersion, Account updateInfo, string mainExePath)
        {
            InitializeComponent();
            _mainForm = form;
            _updateInfo = updateInfo;
            _mainExePath = mainExePath;
            _updaterExePath = Path.Combine(Application.StartupPath, "AutoUpdate.exe");
            _tempZipPath = Path.Combine(Path.GetTempPath(), $"net8.0-windows.zip");
            var targetIp = AppInfo.sysConfigs.Where(x => x.ConfigName == "SERVER" && x.ConfigType == "系统参数");
            _UpdateUrl = targetIp.FirstOrDefault().ConfigValue;

            // 初始化下载线程
            _downloadWorker.WorkerSupportsCancellation = true;
            _downloadWorker.WorkerReportsProgress = true;

            _downloadWorker.DoWork += DownloadWorker_DoWork;
            _downloadWorker.ProgressChanged += DownloadWorker_ProgressChanged;
            _downloadWorker.RunWorkerCompleted += DownloadWorker_RunWorkerCompleted;

            // 初始化界面数据
            InitUI(currentVersion);
        }

        #endregion 构造函数

        #region UI 初始化

        /// <summary>
        /// 初始化界面文本与样式
        /// </summary>
        private void InitUI(string currentVersion)
        {
            // 版本对比显示
            lblVersion.Text = $"当前版本：{currentVersion} → 最新版本：{_updateInfo.Version}";

            // 更新说明
            txtUpdateDesc.Text = _updateInfo.Description;

            // 进度条初始状态
            progressBar.Value = 0;
            lblProgress.Text = "准备下载...";

            // 禁用进度相关控件
            progressBar.Visible = false;
            lblProgress.Visible = false;
        }

        #endregion UI 初始化

        #region 下载逻辑（BackgroundWorker）

        /// <summary>
        /// 异步下载升级包
        /// </summary>
        private void DownloadWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                using (var webClient = new WebClient())
                {
                    // 注册进度事件
                    webClient.DownloadProgressChanged += (s, args) =>
                    {
                        if (_downloadWorker.CancellationPending)
                        {
                            webClient.CancelAsync();
                            e.Cancel = true;
                            return;
                        }

                        // 报告进度（已下载字节数、总字节数）
                        _downloadWorker.ReportProgress(args.ProgressPercentage,
                            new long[] { args.BytesReceived, args.TotalBytesToReceive });
                    };

                    // 开始下载（阻塞当前后台线程，不影响UI）
                    webClient.DownloadFileAsync(new Uri(_UpdateUrl), _tempZipPath);

                    // 等待下载完成（防止BackgroundWorker提前结束）
                    while (webClient.IsBusy && !_downloadWorker.CancellationPending)
                    {
                        System.Threading.Thread.Sleep(100);
                    }

                    // 检查是否取消
                    if (_downloadWorker.CancellationPending)
                    {
                        e.Cancel = true;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                e.Result = ex;
            }
        }

        /// <summary>
        /// 进度更新（线程安全，更新UI）
        /// </summary>
        private void DownloadWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (e.UserState is long[] bytes)
            {
                long received = bytes[0];
                long total = bytes[1];

                // 更新进度条
                progressBar.Value = e.ProgressPercentage;

                // 显示进度文本（百分比+大小）
                lblProgress.Text = $"正在下载：{e.ProgressPercentage}% （{FormatFileSize(received)}/{FormatFileSize(total)}）";
            }
        }

        /// <summary>
        /// 下载完成后处理（启动升级程序/提示异常）
        /// </summary>
        private void DownloadWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            // 恢复按钮状态
            btnUpdate.Enabled = true;
            btnCancel.Text = "关闭";

            // 处理取消
            if (e.Cancelled)
            {
                lblProgress.Text = "下载已取消";

                // 删除不完整的升级包
                if (File.Exists(_tempZipPath)) File.Delete(_tempZipPath);
                return;
            }

            // 处理异常
            if (e.Result is Exception ex)
            {
                lblProgress.Text = "下载失败";
                MessageBox.Show($"更新失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // 删除损坏的升级包
                if (File.Exists(_tempZipPath)) File.Delete(_tempZipPath);
                return;
            }

            // 下载成功：启动升级程序
            StartUpdater();
        }

        #endregion 下载逻辑（BackgroundWorker）

        #region 辅助方法

        /// <summary>
        /// 计算文件MD5值（用于校验）
        /// </summary>
        private string CalculateFileMd5(string filePath)
        {
            using (var md5 = System.Security.Cryptography.MD5.Create())
            using (var stream = File.OpenRead(filePath))
            {
                var hashBytes = md5.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        /// <summary>
        /// 格式化文件大小（B→KB→MB）
        /// </summary>
        private string FormatFileSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{(bytes / 1024.0):F1} KB";
            return $"{(bytes / (1024.0 * 1024.0)):F1} MB";
        }

        /// <summary>
        /// 启动升级程序并关闭主程序
        /// </summary>
        private void StartUpdater()
        {
            try
            {
                // 检查升级程序是否存在
                if (!File.Exists(_updaterExePath))
                {
                    throw new Exception("升级程序（AutoUpdate.exe）缺失，无法继续更新");
                }

                // 启动升级程序（传递参数：主程序路径、升级包路径、MD5）
                System.Diagnostics.Process.Start(_updaterExePath,
                    $"\"{_mainExePath}\" \"{_tempZipPath}\"");

                // 关闭主程序（通过主程序的进程ID）
                var mainProcess = System.Diagnostics.Process.GetCurrentProcess();
                mainProcess.CloseMainWindow();
                mainProcess.Kill(); // 确保主程序退出（避免文件占用）

                // 关闭更新弹窗
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动升级程序失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion 辅助方法

        #region 控件事件

        /// <summary>
        /// 点击【更新】按钮
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_downloadWorker.IsBusy) return;
            _mainForm.Hide();

            // 检查网络（简单判断）
            if (!System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable())
            {
                MessageBox.Show("当前无网络连接，无法下载更新", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 显示进度控件，禁用更新按钮
            progressBar.Visible = true;
            lblProgress.Visible = true;
            btnUpdate.Enabled = false;
            btnCancel.Text = "取消下载";

            // 开始异步下载
            _downloadWorker.RunWorkerAsync();
        }

        /// <summary>
        /// 点击【取消/关闭】按钮
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // 下载中：取消下载
            if (_downloadWorker.IsBusy)
            {
                _downloadWorker.CancelAsync();
                btnCancel.Text = "取消中...";
                btnCancel.Enabled = false;
            }

            // 未下载/下载完成：关闭弹窗
            else
            {
                this.Close();
            }
        }

        #endregion 控件事件

        #region 窗体美化（圆角+渐变背景）

        /// <summary>
        /// 重写OnPaint实现圆角与渐变背景
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // 1. 绘制渐变背景
            using (var gradientBrush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(245, 247, 250), // 浅蓝底
                Color.FromArgb(220, 230, 245), // 深蓝底
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(gradientBrush, this.ClientRectangle);
            }

            // 2. 绘制圆角边框（避免直角生硬）
            using (var pen = new Pen(Color.FromArgb(180, 200, 220), 1))
            {
                var rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

                // 圆角半径（10px）
                using (var path = new GraphicsPath())
                {
                    path.AddArc(rect.X, rect.Y, 20, 20, 180, 90);
                    path.AddArc(rect.Right - 20, rect.Y, 20, 20, 270, 90);
                    path.AddArc(rect.Right - 20, rect.Bottom - 20, 20, 20, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - 20, 20, 20, 90, 90);
                    path.CloseAllFigures();
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }

        /// <summary>
        /// 禁用窗体默认边框（配合自定义圆角）
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // 居中显示
            this.StartPosition = FormStartPosition.CenterParent;

            // 禁用默认边框，设置固定大小
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Size = new Size(500, 400);
        }

        #endregion 窗体美化（圆角+渐变背景）

        #region 按钮美化（Hover效果）

        /// <summary>
        /// 重写按钮OnMouseEnter（hover时变色）
        /// </summary>
        private void btn_MouseEnter(object sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.Button btn)
            {
                btn.BackColor = Color.FromArgb(70, 130, 180); // 深灰蓝
                btn.ForeColor = Color.White;
            }
        }

        /// <summary>
        /// 重写按钮OnMouseLeave（离开时恢复）
        /// </summary>
        private void btn_MouseLeave(object sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.Button btn)
            {
                btn.BackColor = Color.FromArgb(220, 220, 220); // 浅灰
                btn.ForeColor = Color.Black;
            }
        }

        #endregion 按钮美化（Hover效果）
    }

    /// <summary>
    /// 版本信息模型（与服务器version.json对应）
    /// </summary>
    public class UpdateInfo
    {
        public string Version { get; set; } // 最新版本号
        public string UpdateUrl { get; set; } // 升级包下载地址
        public string Description { get; set; } // 更新说明
        public string MD5 { get; set; } // 升级包MD5校验值
        public long Size { get; set; } // 升级包大小（字节）
    }
}