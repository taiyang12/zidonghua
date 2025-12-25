using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.ControlModel
{
    public  class TreeGridModel
    {
        /// <summary>
        /// 节点ID
        /// </summary>
        public string id { get; set; }
        public string Code { get; set; }
        /// <summary>
        /// 上级节点
        /// </summary>
        public string parentId { get; set; }
        /// <summary>
        /// 节点名称
        /// </summary>
        public string title { get; set; }
        public string titleLeaf { get; set; }
        public string PriceLeaf { get; set; }
        public object self { get; set; }
        public object checkArr { get; set; }
        /// <summary>
        /// 是否禁用
        /// </summary>
        public bool? disabled { get; set; }
        /// <summary>
        /// 是否展开
        /// </summary>
        public bool? spread { get; set; } = true;
        /// <summary>
        /// 是否最后一级
        /// </summary>
        public bool? last { get; set; }
        public List<TreeGridModel> children { get; set; }
    }

    public class checkArrInfo
    {
        /// <summary>
        /// 操作结果类型
        /// </summary>
        public string type { get; set; }

        /// <summary>
        /// 此页要显示的记录列表
        /// </summary>
        public string @checked { get; set; }
    }
}
