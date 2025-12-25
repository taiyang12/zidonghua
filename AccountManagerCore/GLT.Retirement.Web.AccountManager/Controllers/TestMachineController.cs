using JC.Manager.Model.TableEntity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Test.Retirement.Common;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Web.AccountManager.Filter;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class TestMachineController : BaseController
    {
        #region 注入

        private readonly ICommandServices _commandServices;

        private readonly ILogger<TestMachineController> _logger;

        public TestMachineController(ICommandServices customerServers, ILogger<TestMachineController> logger)
        {
            _commandServices = customerServers;
            _logger = logger;
        }

        #endregion 注入

        public IActionResult AddMachine()
        {
            return View();
        }

        public async Task<IActionResult> AllotMenubutton([FromBody] JObject keyValuePairs)
        {
            //获取菜单和按钮
            JArray JArrayMX = JsonConvert.DeserializeObject<JArray>(keyValuePairs["Menubutton"].ToString());//这个是所选按钮明细
            List<DTreeResult> list = JArrayMX.ToObject<List<DTreeResult>>();

            //传递给业务层进行处理
            var data = await _commandServices.AllotFunMenuButton(list, keyValuePairs["ID"].ToLong());
            if (data)
            {
                return Success();
            }
            else
            {
                return BadResult("分配失败");
            }
        }

        public IActionResult Commands()
        {
            return View();
        }

        public async Task<IActionResult> Dels([FromQuery] string Key)
        {
            var data = await _commandServices.DelByCond<Commands>(x => x.ID == Key.ToLong());
            return data ? Success() : BadResult();
        }

        public async Task<IActionResult> DelMachine([FromQuery] string Key)
        {
            var data = await _commandServices.DelByCond<Machine>(x => x.ID == Key.ToLong());
            return data ? Success() : BadResult();
        }

        public async Task<IActionResult> GetCommandsData()
        {
            var data = await _commandServices.GetCommandsData();

            return new JsonResult(new { status = new StatusInfo { code = 200, message = "操作成功" }, data = data });
        }

        /// <summary>
        /// 获取客户数据
        /// </summary>
        /// <param name="layuiGridPager"> </param>
        /// <param name="UserName"> </param>
        /// <param name="UserState"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetMachineData([FromBody] MachineSearch custSearch)
        {
            return await _commandServices.GetMachineData(custSearch);
        }

        public async Task<IActionResult> GetOneAct([FromQuery] string Key)
        {
            var data = await _commandServices.QuerySingle<Commands>(x => x.ID == Key.ToLong());
            return Success(data);
        }

        public async Task<IActionResult> GetOneMachine([FromQuery] string Key)
        {
            var data = await _commandServices.QuerySingle<Machine>(x => x.ID == Key.ToLong());
            return Success(data);
        }

        /// <summary>
        /// 根据ID获取对应权限菜单
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> GetRoleModelData(string ID)
        {
            var data = await _commandServices.GetRoleModelData(ID);
            var info = data.ToArray();
            if (info.Length == 0)
            {
                return null;
            }
            return Success(info.Aggregate((a, b) => a + "," + b));
        }

        /// <summary>
        /// </summary>
        /// <param name="layuiGridPager"> </param>
        /// <param name="UserName"> </param>
        /// <param name="UserState"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetSeriesGrid(LayuiGridPager layuiGridPager, string? Machine)
        {
            return await _commandServices.GetSeriesData(Machine.ToLong());
        }

        [AuthCheck(true, "menu", "")]
        public IActionResult Machine()
        {
            return View();
        }

        public async Task<IActionResult> SaveMachine([FromBody] Machine machine)
        {
            if (machine.ID == 0)
            {
                //说明是新增的
                var bol = await _commandServices.ExistBol<Machine>(it => it.Name == machine.Name);
                if (bol)
                {
                    //如果存在就返回true 不允许保存
                    return BadResult("机器已经存在!");
                }

                //可以保存进行保存
                machine.State = (int)CommandStateEnum.正常;
                machine.ID = YitIdHelper.NextId();
                machine.PYM = PinYin.PY(machine.Name);

                machine.BaseAct = SerialPortTool.GetCombinedHex(machine.BaseAct.ToUpper(), "H");

                var res = await _commandServices.Add(machine);
                return Result(res > 0);
            }
            else
            {
                //修改,判断修改之后的数据是否存在重复 如果不重复就继续保存修改
                var info = await _commandServices.QuerySingle<Machine>(it => it.ID == machine.ID);
                if (!info.IsNotNull())
                {
                    return BadResult("无效请求!");
                }
                if (info.BaseAct != machine.BaseAct)
                {
                    machine.BaseAct = SerialPortTool.GetCombinedHex(machine.BaseAct.ToUpper(), "H");
                }
                if (info.Name == machine.Name)
                {
                    //直接修改
                    machine.State = 1;
                    machine.PYM = PinYin.PY(machine.Name);
                    var re = await _commandServices.Update(machine);
                    return Result(re);
                }
                else
                {
                    var bol = await _commandServices.ExistBol<Machine>(it => it.Name == machine.Name);
                    if (bol)
                    {
                        //修改之后的数据存在重复
                        return BadResult("机器已经存在!");
                    }
                }
                machine.State = 1;
                machine.PYM = PinYin.PY(machine.Name);
                var res = await _commandServices.Update(machine);
                return Result(res);
            }
        }

        public async Task<IActionResult> DelMachineSeries([FromQuery] string Key)
        {
            var da = await _commandServices.DelByCond<MachineSeries>(x => x.ID == Key.ToLong());
            return da ? Success() : BadResult();
        }

        public async Task<IActionResult> SaveSeries([FromBody] MachineSeries machineSeries)
        {
            var da = await _commandServices.QuerySingle<MachineSeries>(x => x.MachineID == machineSeries.MachineID && x.SeriesNo == machineSeries.SeriesNo);
            if (da.IsNotNull())
            {
                return BadResult("同一个机器下不允许出现两个相同的批次");
            }

            //同一个机器下不允许出现两个相同的批次
            if (machineSeries.ID == 0)
            {
                machineSeries.ID = YitIdHelper.NextId();
                machineSeries.State = (int)CommandStateEnum.正常;
                await _commandServices.Add(machineSeries);
            }
            else
            {
                machineSeries.State = (int)CommandStateEnum.正常;
                await _commandServices.Update(machineSeries);
            }

            return Success();
        }
    }
}