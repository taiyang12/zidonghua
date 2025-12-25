using ICSharpCode.SharpZipLib.Zip;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Test.Retirement.Extensions;
using Test.Retirement.IServices.AccountManager.Auth;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.TableEntity.Main;

namespace AutoUpdate
{
    public partial class AutoUp : Form
    {
        #region 私有字段

        // 版本信息（从服务器获取）
        private readonly Account _updateInfo;

        // 升级程序路径
        private readonly string _updaterExePath;

        // 临时下载路径（升级包）
        private readonly string _tempZipPath;

        // 服务器地址
        private readonly string _UpdateUrl;

        // 取消令牌（控制下载取消）
        private readonly BackgroundWorker _downloadWorker = new BackgroundWorker();

        private ICommandServices _commandServices;

        private IAuthServices _authServices;

        #endregion 私有字段

        #region 构造函数

        /// <summary>
        /// 初始化更新弹窗
        /// </summary>
        /// <param name="currentVersion"> 当前版本 </param>
        /// <param name="updateInfo"> 服务器最新版本信息 </param>
        /// <param name="mainExePath"> 主程序路径 </param>
        public AutoUp(IAuthServices authServices, ICommandServices commandServices)
        {
            _authServices = authServices;
            _commandServices = commandServices;
            InitializeComponent();               //获取当前版本
            var ver = Task.Run(async () => await _authServices.GetVersion()).Result;
            var updateInfo = ver.data;
            _updateInfo = updateInfo;

            _updaterExePath = Path.Combine(Application.StartupPath, "AutoUpdate.exe");
            _tempZipPath = Path.Combine(Path.GetTempPath(), $"update_{updateInfo.Version}.zip");

            //开始加载系统参数
            var data = Task.Run(async () => await _commandServices.GetSysConfigs()).Result;
            AppInfo.sysConfigs = data;
            var targetIp = AppInfo.sysConfigs.Where(x => x.ConfigName == "SERVER" && x.ConfigType == "系统参数");
            _UpdateUrl = targetIp.FirstOrDefault().ConfigValue + "/Uploads/NewPro.zip";

            // 初始化下载线程
            _downloadWorker.WorkerSupportsCancellation = true;
            _downloadWorker.WorkerReportsProgress = true;

            _downloadWorker.DoWork += DownloadWorker_DoWork;
            _downloadWorker.ProgressChanged += DownloadWorker_ProgressChanged;
            _downloadWorker.RunWorkerCompleted += DownloadWorker_RunWorkerCompleted;

            // 初始化界面数据
            InitUI();
        }

        #endregion 构造函数

        #region UI 初始化

        /// <summary>
        /// 初始化界面文本与样式
        /// </summary>
        private void InitUI()
        {
            // 版本对比显示
            lblVersion.Text = $"最新版本：{_updateInfo.Version}";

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

        public void StartUnzipProcess(string zipFilePath)
        {
            // 获取目标目录（正确目录）
            string currentExeDir = Path.GetDirectoryName(Application.ExecutablePath);

            // 定义ZIP内部需要剥离的多余前缀（根据实际情况修改，比如"net8.0-windows/"）
            string zipInnerPrefixToRemove = "net8.0-windows/"; // 注意保持与ZIP内一致的分隔符

            // 获取总文件数和总大小
            long totalFiles = 0;
            long totalSize = 0;
            using (var zipFile = new ZipFile(zipFilePath))
            {
                totalFiles = zipFile.Count;
                foreach (ZipEntry entry in zipFile)
                {
                    if (!entry.IsDirectory)
                    {
                        totalSize += entry.Size;
                    }
                }
            }

            int extractedFiles = 0;
            long extractedSize = 0;

            using (var zipStream = new ZipInputStream(File.OpenRead(zipFilePath)))
            {
                ZipEntry entry;
                while ((entry = zipStream.GetNextEntry()) != null)
                {
                    if (entry.IsDirectory)
                        continue;

                    // 1. 处理ZIP内的文件路径（统一分隔符）
                    string entryName = entry.Name.Replace('/', Path.DirectorySeparatorChar);

                    // 2. 去除多余的前缀目录（关键步骤） 例如：将"net8.0-windows\AWSSDK.Core.dll"变成"AWSSDK.Core.dll"
                    if (entryName.StartsWith(zipInnerPrefixToRemove.Replace('/', Path.DirectorySeparatorChar)))
                    {
                        entryName = entryName.Substring(zipInnerPrefixToRemove.Length);
                    }

                    // 3. 防止处理后路径为空（避免异常）
                    if (string.IsNullOrWhiteSpace(entryName))
                        continue;

                    // 4. 组合正确的目标路径（此时已无重复目录）
                    string targetFilePath = Path.Combine(currentExeDir, entryName);

                    // 5. 创建目标文件的目录
                    string targetDir = Path.GetDirectoryName(targetFilePath);
                    if (!Directory.Exists(targetDir))
                    {
                        Directory.CreateDirectory(targetDir);
                    }

                    // 检查文件是否正在被使用，如果是则跳过
                    if (File.Exists(targetFilePath))
                    {
                        if (IsFileInUse(targetFilePath))
                        {
                            // 跳过正在使用的文件，继续解压其他文件
                            continue;
                        }

                        // 尝试删除文件，如果失败则跳过
                        try
                        {
                            File.Delete(targetFilePath);
                        }
                        catch (Exception)
                        {
                            // 如果删除失败，跳过该文件
                            continue;
                        }
                    }

                    // 7. 解压到正确路径
                    using (var fileStream = File.Create(targetFilePath))
                    {
                        byte[] buffer = new byte[4096];
                        int bytesRead;
                        while ((bytesRead = zipStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            fileStream.Write(buffer, 0, bytesRead);
                            extractedSize += bytesRead;

                            // 实时报告进度（基于文件大小）
                            int progress = totalSize > 0 ? (int)((float)extractedSize / totalSize * 100) : 0;

                            this.Invoke(new Action(() =>
                            {
                                progressBar.Value = progress;
                                lblProgress.Text = $"正在解压：{progress}% ({FormatFileSize(extractedSize)}/{FormatFileSize(totalSize)})";
                            }));
                        }
                    }

                    // 更新进度
                    extractedFiles++;

                    // 报告文件完成进度
                    int fileProgress = (int)((float)extractedFiles / totalFiles * 100);
                }
            }
            CloseUpdaterAndStartMainProgram();
        }

        // 检查文件是否正在被使用
        private bool IsFileInUse(string filePath)
        {
            try
            {
                using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    return false; // 文件可以被打开，说明没有被占用
                }
            }
            catch (IOException)
            {
                return true; // 文件正在被使用
            }
            catch (Exception)
            {
                return true; // 其他异常也认为文件正在被使用
            }
        }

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

            // 2. 判断下载是否被取消
            if (e.Cancelled)
            {
                lblProgress.Text = "下载已取消";

                // 清理不完整文件
                if (File.Exists(_tempZipPath))
                    File.Delete(_tempZipPath);
                return;
            }

            // 3. 判断下载过程是否抛出异常（如网络错误）
            if (e.Result is Exception ex)
            {
                lblProgress.Text = "下载失败";
                MessageBox.Show($"下载出错：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // 清理可能的损坏文件
                if (File.Exists(_tempZipPath))
                    File.Delete(_tempZipPath);
                return;
            }

            // 4. 验证文件是否存在（物理层面）
            if (!File.Exists(_tempZipPath))
            {
                lblProgress.Text = "下载文件不存在";
                MessageBox.Show("下载完成，但文件未找到，请重试", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 5. 验证文件大小是否合理（可选，快速判断是否为空文件）
            FileInfo fileInfo = new FileInfo(_tempZipPath);
            if (fileInfo.Length == 0)
            {
                lblProgress.Text = "下载文件为空";
                MessageBox.Show("下载的文件为空，可能服务器返回错误", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                File.Delete(_tempZipPath); // 删除空文件
                return;
            }

            // 6. 验证文件完整性（关键步骤，通过MD5比对）
            //if (!VerifyFileIntegrity(_tempZipPath, _updateInfo.MD5))
            //{
            //    lblProgress.Text = "文件校验失败";
            //    MessageBox.Show("下载的文件已损坏或被篡改，请重新下载", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    File.Delete(_tempZipPath); // 删除损坏文件
            //    return;
            //}

            // 7. 所有检查通过：确认下载完成
            lblProgress.Text = "下载完成，准备解压...";
            MessageBox.Show("更新包下载完成，即将开始升级", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 获取当前程序路径
            string currentExePath = Application.ExecutablePath;

            // 继续执行解压流程（调用之前的解压方法）
            StartUnzipProcess(_tempZipPath);
        }

        // 辅助方法：验证文件MD5（确保文件完整）
        private bool VerifyFileIntegrity(string filePath, string expectedMd5)
        {
            try
            {
                using (var md5 = System.Security.Cryptography.MD5.Create())
                {
                    using (var stream = File.OpenRead(filePath))
                    {
                        byte[] hashBytes = md5.ComputeHash(stream);
                        string actualMd5 = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                        return actualMd5 == expectedMd5; // 比对服务器提供的MD5和本地计算的MD5
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"校验文件时出错：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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
                    $" \"{_tempZipPath}\"");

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

        private void CloseUpdaterAndStartMainProgram()
        {
            try
            {
                // 1. 获取主程序TestPro.exe的路径（与升级程序同目录）
                string mainProgramPath = Path.Combine(
                    Path.GetDirectoryName(Application.ExecutablePath),  // 升级程序所在目录（即目标目录）
                    "TestPro.exe"  // 主程序文件名
                );

                // 2. 验证主程序是否存在
                if (!File.Exists(mainProgramPath))
                {
                    throw new FileNotFoundException("主程序TestPro.exe不存在", mainProgramPath);
                }

                // 3. 启动主程序（设置工作目录为程序所在目录，避免依赖文件找不到）
                Process.Start(new ProcessStartInfo
                {
                    FileName = mainProgramPath,
                    WorkingDirectory = Path.GetDirectoryName(mainProgramPath)  // 关键：设置工作目录
                });

                // 4. 短暂延迟（确保主程序有时间启动，可选）
                System.Threading.Thread.Sleep(500);

                // 5. 关闭当前升级程序（AutoUpdate.exe） 方式1：优雅关闭（适用于WinForm程序，会触发关闭事件）
                Application.Exit();

                // 方式2：如果Application.Exit()无效，强制终止当前进程（慎用） Process.GetCurrentProcess().Kill();
            }
            catch (Exception ex)
            {
                // 启动失败时提示用户，避免升级程序直接退出导致无法操作
                MessageBox.Show(
                    $"启动主程序失败：{ex.Message}\n请手动启动程序：{Path.GetDirectoryName(Application.ExecutablePath)}",
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                // 启动失败时不关闭升级程序，方便用户排查问题
            }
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

        private void AutoUp_Load(object sender, EventArgs e)
        {
        }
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