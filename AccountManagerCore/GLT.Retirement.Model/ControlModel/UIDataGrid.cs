namespace Test.Retirement.Model.ControlModel
{
    public class UIDataGrid
    {

        /// <summary>
        /// 返回成功是0
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 一共有多少行
        /// </summary>
        public string count { get; set; }
        public string msg { get; set; }
        /// <summary>
        /// 具体的当前分页数据
        /// </summary>
        public object data { get; set; }
        public UIDataGrid()
        { }
        public UIDataGrid(string code, string count, object data)
        {
            code = code;
            count = count;
            this.data = data;
        }
    }
}
