using Newtonsoft.Json;
using PosStationCommon.HttpEx;
using System.Configuration;
using System.Reflection;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Extensions;
using Test.Retirement.IServices.AccountManager.Auth;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.TableEntity.Main;
using TestPro.Common;

namespace TestPro
{
    public partial class Login : Form
    {
        private IAuthServices _authServices;

        private ICommandServices _commandServices;

        private ITestPlanServices _testPlanServices;

        private HttpTools httpTools;

        public Login(IAuthServices authServices, ICommandServices commandServices, ITestPlanServices testPlanServices)
        {
            InitializeComponent();
            _authServices = authServices;
            httpTools = new HttpTools();
            _commandServices = commandServices;
            _testPlanServices = testPlanServices;
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="sender"> </param>
        /// <param name="e"> </param>
        private void LoginIn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAccount.Text))
            {
                lblTip.Text = "用户名不能为空！";
                return;
            }
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                lblTip.Text = "密码不能为空！";
                return;
            }
            string password = MD5Encrypt.MD5Hash(txtPassword.Text);

            //Dictionary<string, string> dic = new Dictionary<string, string>();
            //dic.Add("UserName", txtAccount.Text);
            //dic.Add("Password", txtPassword.Text);

            //var user = Task.Run(async () => await httpTools.PostAsync("api/LoginAPI/Login", JsonConvert.SerializeObject(dic))).Result;
            //var usermodel = JsonConvert.DeserializeObject<ApiResponse<LoginModel>>(user);
            var user = Task.Run(async () => await _authServices.ChecKLogin(txtAccount.Text, txtPassword.Text)).Result;

            //Test.Retirement.Model.SysModels.UserModel userModel = new Test.Retirement.Model.SysModels.UserModel();
            //userModel.UserCode = usermodel.data.userModel.UserCode;
            //userModel.UserMobile = usermodel.data.userModel.UserMobile;
            //userModel.PWD = usermodel.data.userModel.PWD;
            //userModel.Name = usermodel.data.userModel.Name;
            //userModel.RoleID = usermodel.data.userModel.RoleID;
            //userModel.RoleName = usermodel.data.userModel.RoleName;
            //userModel.DBID = usermodel.data.userModel.DBID;
            //userModel.RoleScope = usermodel.data.userModel.RoleScope;

            //Md5加密

            if (user == null)
            {
                lblTip.Text = "用户不存在！";
                return;
            }
            CWriteLog.Write(CommonEnum.系统.ToString(), "登录成功!");
            lblTip.Text = string.Empty;
            AppInfo.User = user;

            //点击 弹出对话框 扫码二维码选择机器
            this.Hide();
            FormSingleton<FrmAction>.SetFactory(() => new FrmAction(_testPlanServices, _commandServices));
            var mainForm = FormSingleton<FrmAction>.GetInstance();
            CWriteLog.Write(CommonEnum.系统.ToString(), "跳转页面!");
            mainForm.Show();
        }

        /// <summary>
        /// 关闭
        /// </summary>
        /// <param name="sender"> </param>
        /// <param name="e"> </param>
        private void BackOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            try
            {
                ////开始加载系统参数
                //var user = Task.Run(async () => await httpTools.PostAsync("api/Command/GetConfigInfo", "")).Result;
                //var usermodel = JsonConvert.DeserializeObject<ApiResponse<List<Test.Retirement.Model.TableEntity.Main.SysConfig>>>(user);
                //开始加载系统参数
                var data = Task.Run(async () => await _commandServices.GetSysConfigs()).Result;
                AppInfo.sysConfigs = data;

                //AppInfo.sysConfigs = usermodel.data;
                var isupdate = ConfigurationManager.AppSettings["AutoUpdate"].ToString();
                Version currentVersion = Assembly.GetExecutingAssembly().GetName().Version;
                Version.Text = currentVersion.ToString();
                string VersionV1 = currentVersion.ToString();
                if (!string.IsNullOrWhiteSpace(isupdate) && isupdate == "1")
                {
                    //获取当前版本
                    var ver = Task.Run(async () => await _authServices.GetVersion()).Result;
                    var updateInfo = ver.data;

                    //huo
                    int i = AutoUpdater_CheckForUpdateEvent(updateInfo.Version, VersionV1);
                    if (i > 0)
                    {
                        DialogResult result = MessageBox.Show(
                         $"发现新版本 {updateInfo.Version}，是否更新?",
                         "发现更新",
                     MessageBoxButtons.YesNo,
                     MessageBoxIcon.Information);
                        if (result == DialogResult.Yes)
                        {
                            StartUpdateProcess(updateInfo, VersionV1);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CWriteLog.Write(CommonEnum.系统.ToString(), "系统参数获取失败-->" + ex.Message);
            }
        }

        private void StartUpdateProcess(Account account, string VersionV1)
        {
            try
            {
                // 获取当前程序路径
                string currentExePath = Application.ExecutablePath;
                string updaterPath = Path.Combine(Application.StartupPath, "AutoUpdate.exe");

                // 检查升级程序是否存在
                if (!File.Exists(updaterPath))
                {
                    MessageBox.Show("升级程序不存在，无法更新", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string accountinfo = JsonConvert.SerializeObject(account);
                var accountinfo33 = JsonConvert.DeserializeObject<Account>(accountinfo);
                AutoUpdateInfo autoUpdate = new AutoUpdateInfo();
                autoUpdate.currentVersion = VersionV1;
                autoUpdate.currentExePath = currentExePath;
                AppInfo.autoUpdate = autoUpdate;

                // 启动升级程序，并传递参数
                //System.Diagnostics.Process.Start(updaterPath, $"\"{accountinfo}\"");

                // 启动升级程序，并传递参数
                System.Diagnostics.Process.Start(updaterPath);
                System.Threading.Thread.Sleep(500);

                // 退出当前程序
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动升级程序失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int AutoUpdater_CheckForUpdateEvent(string VersionV1, string VersionV2)
        {
            string[] v1Parts = VersionV1.Split('.');
            string[] v2Parts = VersionV2.Split('.');
            int maxLength = Math.Max(v1Parts.Length, v2Parts.Length);

            for (int i = 0; i < maxLength; i++)
            {
                int v1 = i < v1Parts.Length ? int.Parse(v1Parts[i]) : 0;
                int v2 = i < v2Parts.Length ? int.Parse(v2Parts[i]) : 0;

                if (v1 > v2) return 1;
                if (v1 < v2) return -1;
            }

            return 0;
        }
    }
}