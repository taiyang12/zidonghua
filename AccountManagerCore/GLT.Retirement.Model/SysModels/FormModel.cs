using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysModels
{
    public class FormModel
    {
        /// <summary>
        /// COM串口
        /// </summary>
        public string Comstr { get; set; }

        /// <summary>
        /// 产品SN码
        /// </summary>
        public string SNCode { get; set; }

        /// <summary>
        /// 波特率
        /// </summary>
        public int BoTe { get; set; }

        /// <summary>
        /// 测试方案ID
        /// </summary>
        public long PlanID { get; set; }

        /// <summary>
        /// 测试方案名称
        /// </summary>
        public string PlanName { get; set; }

        /// <summary>
        /// 工单信息
        /// </summary>
        public string WorkNo { get; set; }

        /// <summary>
        /// 是否存在SN码
        /// </summary>
        public bool IsHave { get; set; }

        /// <summary>
        /// 手动
        /// </summary>
        public int IsHander { get; set; }

        /// <summary>
        /// 自动
        /// </summary>
        public int IsAuto { get; set; }

        public string? msg { get; set; }
    }
}