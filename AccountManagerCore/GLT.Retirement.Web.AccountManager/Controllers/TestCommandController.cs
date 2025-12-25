using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Test.Retirement.Common;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Extensions.Cache;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Web.AccountManager.Filter;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class TestCommandController : BaseController
    {
        #region 注入

        private readonly ICommandServices _commandServices;

        private readonly ICache _cache;

        private readonly ILogger<TestCommandController> _logger;

        public TestCommandController(ICommandServices customerServers, ILogger<TestCommandController> logger, ICache cache)
        {
            _commandServices = customerServers;
            _logger = logger;
            _cache = cache;
        }

        #endregion 注入

        #region 视图

        [AuthCheck(true, "menu", "")]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Commands()
        {
            return View();
        }

        public IActionResult CompositionCMD()
        {
            return View();
        }

        public IActionResult ActPlan()
        {
            ViewBag.Code = CommonTools.GenerateTransactionID();
            return View();
        }

        #endregion 视图

        /// <summary>
        /// 获取树
        /// </summary>
        /// <returns> </returns>
        public async Task<IActionResult> GetTreeData()
        {
            //优先从缓存获取
            var cachedataEx = _cache.Exists("CommandTreeData");
            if (cachedataEx)
            {
                var cachedata = _cache.Get<List<TreeGridModel>>("CommandTreeData");
            }

            var rootNode = await _commandServices.GetTreeData();
            _cache.Set("CommandTreeData", rootNode, 30);
            return SuccessTree(new { status = new StatusInfo { code = 200, message = "操作成功" }, data = rootNode });
        }

        public async Task<IActionResult> GetCopyData()
        {
            var oo = await _commandServices.GetCopyData();
            return Success(oo);
        }

        /// <summary>
        /// 获取一个命令信息
        /// </summary>
        /// <param name="Key"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> GetOneAct([FromQuery] string Key)
        {
            var data = await _commandServices.QuerySingle<Commands>(x => x.ID == Key.ToLong());
            return Success(data);
        }

        /// <summary>
        /// 保存指令
        /// </summary>
        /// <param name="commands"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> SaveCommands([FromBody] Commands commands)
        {
            if (commands.ID == 0)
            {
                var bol = await _commandServices.ExistBol<Commands>(it => it.Name == commands.Name && it.MachineID == commands.MachineID && it.SeriesNo == commands.SeriesNo);
                if (bol)
                {
                    //如果存在就返回true 不允许保存
                    return BadResult("命令已经存在!");
                }
                if (commands.CommandType != (int)CommandType.提示型)
                {
                    commands.HorL = commands.HorL ?? (int)HorLEnum.高位;
                    if (commands.HorL == (int)HorLEnum.高位)
                    {
                        commands.ActName = SerialPortTool.GetCombinedHex(commands.ActName.ToUpper(), "H");
                    }
                    else
                    {
                        commands.ActName = SerialPortTool.GetCombinedHex(commands.ActName.ToUpper(), "L");
                    }
                }
                commands.State = 1;
                commands.ID = YitIdHelper.NextId();

                var res = await _commandServices.Add(commands);
                return Result(res > 0);
            }
            else
            {
                //修改,判断修改之后的数据是否存在重复 如果不重复就继续保存修改
                var info = await _commandServices.QuerySingle<Commands>(it => it.ID == commands.ID);
                if (!info.IsNotNull())
                {
                    return BadResult("无效请求!");
                }
                if (info.Name == commands.Name)
                {
                    //直接修改
                    commands.State = 1;
                    commands.MachineID = info.MachineID;
                    if (!commands.ActName.Equals(info.ActName))
                    {
                        if (commands.CommandType != (int)CommandType.提示型)
                        {
                            //不一样了 就需要重新加密了 而不是直接去掉后四位了
                            commands.HorL = commands.HorL ?? (int)HorLEnum.高位;
                            if (commands.HorL == (int)HorLEnum.高位)
                            {
                                commands.ActName = SerialPortTool.GetCombinedHex(commands.ActName.ToUpper(), "H");
                            }
                            else
                            {
                                commands.ActName = SerialPortTool.GetCombinedHex(commands.ActName.ToUpper(), "L");
                            }
                        }
                    }
                    var re = await _commandServices.Update(commands);
                    return Result(re);
                }
                else
                {
                    var bol = await _commandServices.ExistBol<Commands>(it => it.Name == commands.Name && it.MachineID == commands.MachineID && it.SeriesNo == commands.SeriesNo);
                    if (bol)
                    {
                        //修改之后的数据存在重复
                        return BadResult("命令已经存在!");
                    }
                }
                commands.State = 1;
                commands.MachineID = info.MachineID;
                if (!commands.ActName.Equals(info.ActName))
                {
                    if (commands.CommandType != (int)CommandType.提示型)
                    {
                        //不一样了 就需要重新加密了 而不是直接去掉后四位了
                        commands.HorL = commands.HorL ?? (int)HorLEnum.高位;
                        if (commands.HorL == (int)HorLEnum.高位)
                        {
                            commands.ActName = SerialPortTool.GetCombinedHex(commands.ActName.ToUpper(), "H");
                        }
                        else
                        {
                            commands.ActName = SerialPortTool.GetCombinedHex(commands.ActName.ToUpper(), "L");
                        }
                    }
                }
                var res = await _commandServices.Update(commands);
                return Result(res);
            }
        }

        /// <summary>
        /// 获取
        /// </summary>
        /// <param name="commandsSearch"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetCommandData([FromBody] CommandsSearch commandsSearch)
        {
            return await _commandServices.GetCommandData(commandsSearch);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="Key"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> DelCommand([FromQuery] string Key)
        {
            var data = await _commandServices.DelByCond<Commands>(x => x.ID == Key.ToLong());
            return data ? Success() : BadResult("操作失败!");
        }

        public async Task<IActionResult> CopyCommand([FromBody] CopyItem copyItem)
        {
            if (string.IsNullOrWhiteSpace(copyItem.CopyFrom) || string.IsNullOrWhiteSpace(copyItem.CopyTo))
            {
                return BadResult("系列项目不能为空");
            }
            if (copyItem.CopyFrom.Equals(copyItem.CopyTo))
            {
                return BadResult("不能相同系列进行复制");
            }

            //获取From的命令列表
            var bol = await _commandServices.CopyCommand(copyItem);
            return bol ? Success() : BadResult("操作失败");
        }
    }
}