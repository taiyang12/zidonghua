using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SearchModel
{
    /// <summary>
    /// 房源
    /// </summary>
    public class HousingStockSearch: PageModel
    {
        /// <summary>
        /// 楼宇名称
        /// </summary>
        public string? FloorName { get; set; }
        /// <summary>
        /// 楼层ID
        /// </summary>
        public string? FloorID { get; set; }
        public string? RoomID { get; set; }
        /// <summary> 
        /// 房间状态
        /// </summary> 
        public string? FloorState { get; set; }
        /// <summary>
        /// 楼层数
        /// </summary>
        public string? FloorLevel { get; set; }
        /// <summary>
        /// 房间名称
        /// </summary>
        public string? RoomName { get; set; }
        /// <summary>
        /// 房间用途
        /// </summary>
        public string? RoomUse { get; set; }
        /// <summary>
        /// 房间名称
        /// </summary>
        public string? BedName { get; set; }
    }
}
