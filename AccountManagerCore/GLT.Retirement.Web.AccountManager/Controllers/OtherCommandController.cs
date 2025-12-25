using JC.Manager.Model.TableEntity;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.PortableExecutable;
using Test.Retirement.Common;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Services.AccountManager.SysManager;
using Test.Retirement.Web.AccountManager.Filter;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class OtherCommandController : BaseController
    {
        #region 注入

        /// <summary>
        /// 注入日志组件
        /// </summary>
        private readonly ILogger<OtherCommandController> _logger;

        /// <summary>
        /// 注入接口
        /// </summary>
        private readonly IOtherCommandServices _otherCommandServices;

        /// <summary>
        /// 获取用户
        /// </summary>
        private readonly IUserInfo _userInfo;

        public OtherCommandController(ILogger<OtherCommandController> logger, IOtherCommandServices otherCommandServices, IUserInfo userInfo)
        {
            _logger = logger;
            _otherCommandServices = otherCommandServices;
            _userInfo = userInfo;
        }

        #endregion 注入

        [AuthCheck(true, "menu", "")]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AddMachine()
        {
            return View();
        }

        /// <summary>
        /// 获取列表数据
        /// </summary>
        /// <param name="commandsSearch"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetOtherMac([FromBody] MachineSearch commandsSearch)
        {
            return await _otherCommandServices.GetMachineData(commandsSearch);
        }

        /// <summary>
        /// 获取列表数据
        /// </summary>
        /// <param name="commandsSearch"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetOtherCmd(string? Machine)
        {
            return await _otherCommandServices.GetOtherCmd(Machine.ToLong());
        }

        public async Task<IActionResult> SaveOtherCmd([FromBody] ActivePlan activePlan)
        {
            var data = await _otherCommandServices.SaveCmd(activePlan);
            return data.Succeed ? Success() : BadResult();
        }
        public async Task<IActionResult> UpdateCmd([FromBody] ActivePlan activePlan)
        {
            var data = await _otherCommandServices.UpdateCmd(activePlan);
            return data.Succeed ? Success() : BadResult();
        }

        public async Task<IActionResult> SaveOtherMac([FromBody] OtherMachine machine)
        {
            if (machine.ID == 0)
            {
                //说明是新增的
                var bol = await _otherCommandServices.ExistBol<OtherMachine>(it => it.Name == machine.Name);
                if (bol)
                {
                    //如果存在就返回true 不允许保存
                    return BadResult("机器已经存在!");
                }

                //可以保存进行保存
                machine.State = (int)CommandStateEnum.正常;
                machine.ID = YitIdHelper.NextId();
                machine.PYM = PinYin.PY(machine.Name);
                var res = await _otherCommandServices.Add(machine);
                return Result(res > 0);
            }
            else
            {
                //修改,判断修改之后的数据是否存在重复 如果不重复就继续保存修改
                var info = await _otherCommandServices.QuerySingle<OtherMachine>(it => it.ID == machine.ID);
                if (!info.IsNotNull())
                {
                    return BadResult("无效请求!");
                }
                if (info.Name == machine.Name)
                {
                    //直接修改
                    machine.State = 1;
                    machine.PYM = PinYin.PY(machine.Name);
                    var re = await _otherCommandServices.Update(machine);
                    return Result(re);
                }
                else
                {
                    var bol = await _otherCommandServices.ExistBol<OtherMachine>(it => it.Name == machine.Name);
                    if (bol)
                    {
                        //修改之后的数据存在重复
                        return BadResult("机器已经存在!");
                    }
                }
                machine.State = 1;
                machine.PYM = PinYin.PY(machine.Name);
                var res = await _otherCommandServices.Update(machine);
                return Result(res);
            }
        }

        public async Task<IActionResult> GetOneMachine([FromQuery] string Key)
        {
            var data = await _otherCommandServices.QuerySingle<OtherMachine>(x => x.ID == Key.ToLong());
            return Success(data);
        }

        public async Task<IActionResult> SaveOtherCommand([FromBody] OtherCommand machineSeries)
        {
            if (machineSeries.ID == 0)
            {
                //说明是新增的
                var bol = await _otherCommandServices.ExistBol<OtherCommand>(x => x.MachineID == machineSeries.MachineID && x.ActName == machineSeries.ActName);
                if (bol)
                {
                    //如果存在就返回true 不允许保存
                    return BadResult("机器已经存在!");
                }

                //可以保存进行保存
                machineSeries.State = (int)CommandStateEnum.正常;
                machineSeries.ID = YitIdHelper.NextId();

                var res = await _otherCommandServices.Add(machineSeries);
                return Result(res > 0);
            }
            else
            {
                //修改,判断修改之后的数据是否存在重复 如果不重复就继续保存修改
                var info = await _otherCommandServices.QuerySingle<OtherCommand>(x => x.MachineID == machineSeries.MachineID && x.ActName == machineSeries.ActName);
                if (!info.IsNotNull())
                {
                    return BadResult("无效请求!");
                }
                if (info.Name == machineSeries.Name)
                {
                    //直接修改
                    machineSeries.State = 1;
                    var re = await _otherCommandServices.Update(machineSeries);
                    return Result(re);
                }
                else
                {
                    var bol = await _otherCommandServices.ExistBol<OtherCommand>(x => x.MachineID == machineSeries.MachineID && x.ActName == machineSeries.ActName);
                    if (bol)
                    {
                        //修改之后的数据存在重复
                        return BadResult("命令已经存在!");
                    }
                }
                machineSeries.State = 1;
                var res = await _otherCommandServices.Update(machineSeries);
                return Result(res);
            }
        }

        public async Task<IActionResult> DelMachine([FromQuery] string Key)
        {
            var data = await _otherCommandServices.DelByCond<OtherCommand>(x => x.ID == Key.ToLong());
            return data ? Success() : BadResult();
        }

        public async Task<IActionResult> DelOtherCommand([FromQuery] string Key)
        {
            var da = await _otherCommandServices.DelByCond<OtherCommand>(x => x.ID == Key.ToLong());
            return da ? Success() : BadResult();
        }

        public async Task<IActionResult> GetOneAct([FromQuery] string Key)
        {
            var data = await _otherCommandServices.GetOtherCmds(Key.ToLong());
            return Success(data);
        }
    }
}