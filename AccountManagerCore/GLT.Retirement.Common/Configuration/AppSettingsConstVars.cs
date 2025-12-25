namespace Test.Retirement.Common.Configuration
{
    /// <summary>
    /// 配置文件格式化
    /// </summary>
    public static class AppSettingsConstVars
    {
        #region 数据库================================================================================

        /// <summary>
        /// 获取数据库连接字符串
        /// </summary>
        public static readonly string DbSqlConnection = AppSettingsHelper.GetContent("DbConfig", "ConnectionString");

        /// <summary>
        /// 获取数据库类型
        /// </summary>
        public static readonly string DbDbType = AppSettingsHelper.GetContent("ConnectionStrings", "DbType");

        /// <summary>
        /// 自动更新开关
        /// </summary>
        public static readonly bool AtuoUpdate =
            bool.Parse(AppSettingsHelper.GetContent("Update", "AtuoUpdate").ToLower().Equals("true")
                ? "true"
                : "false");

        /// <summary>
        /// 版本号
        /// </summary>
        public static readonly string Version = AppSettingsHelper.GetContent("Update", "Version");

        /// <summary>
        /// 更新服务器地址
        /// </summary>

        public static readonly string Url = AppSettingsHelper.GetContent("Update", "Url");

        #endregion 数据库================================================================================
    }
}