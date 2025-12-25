namespace JC.Manager.Model.SysModels
{
    public class MessageResult
    {
        public bool Succeed { get; set; }
        public string msg { get; set; }
        public int code { get; set; }
        public object data { get; set; }
        public int count { get; set; }
        public decimal? dec { get; set; }
    }

    public class MessageResult<T>
    {
        public int code { get; set; }
        public int count { get; set; }
        public T data { get; set; }
        public decimal? dec { get; set; }
        public string msg { get; set; }
        public bool Succeed { get; set; }

        /// <summary>
        /// 失败返回结果
        /// </summary>
        /// <param name="message"> 错误消息 </param>
        /// <param name="code"> 错误码 </param>
        /// <returns> 统一返回结果 </returns>
        public static MessageResult<T> Fail(string message, int code = 1)
        {
            return new MessageResult<T>
            {
                Succeed = false,
                code = 0,
                msg = message,
                data = default
            };
        }

        /// <summary>
        /// 成功返回结果
        /// </summary>
        /// <param name="data"> 返回数据 </param>
        /// <param name="message"> 成功消息 </param>
        /// <returns> 统一返回结果 </returns>
        public static MessageResult<T> Success(T data, string message = "操作成功")
        {
            return new MessageResult<T>
            {
                Succeed = true,
                code = 1,
                msg = message,
                data = data
            };
        }
    }
}