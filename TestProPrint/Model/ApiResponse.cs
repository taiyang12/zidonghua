using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProPrint.Model
{
    public class ApiResponse<T>
    {
        //{"Succeed":true,"msg":"操作成功","code":0,"data":{"Token":"","userModel":{"Id":1,"Name":"ZhYan","UserCode":"jingzhuo","RoleID":[1],"RoleName":"超超级管理员","UserMobile":"18605312674","RoleScope":1}
        //},"count":0}

        public ApiResponse()
        { }

        public string msg { get; set; }
        public int code { get; set; }
        public bool Succeed { get; set; }
        public T data { get; set; }
    }
}