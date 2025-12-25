using JC.Manager.Model.SysModels;
using JC.Manager.Model.TableEntity;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Services.Basic;

namespace Test.Retirement.Services.AccountManager.SysManager
{
    public class OtherCommandServices : BasicServices, IOtherCommandServices
    {
        /// <summary>
        /// 仓储基类
        /// </summary>
        private IBasicRepository _dal;

        /// <summary>
        /// 构造函数(使用构造函数注入方式)
        /// </summary>
        /// <param name="dal"> </param>
        public OtherCommandServices(IBasicRepository dal)
        {
            _dal = dal;
            BaseDal = dal;
        }

        public async Task<UIDataGrid> GetMachineData(MachineSearch machineSearch)
        {
            var exp = Expressionable.Create<OtherMachine>();
            exp.AndIF(!string.IsNullOrWhiteSpace(machineSearch.MachineName), it => it.Name.Contains(machineSearch.MachineName));
            var Search = exp.ToExpression();

            //调用方法
            return await _dal.QuerySinglePageAsync(machineSearch.page, 10000, machineSearch.CountNo, (mach) => new OtherMachine
            {
                ID = mach.ID,
                Name = mach.Name,
                MachinePort = mach.MachinePort,
                State = mach.State
            }, Search, OtherMachine.OrdeName);
        }

        public async Task<UIDataGrid> GetOtherCmd(long MachineID)
        {
            var da = await _dal.QueryMuchPageAsync<OtherMachine, OtherCommand, CommandsModel>(1, 1000000, 0, (mac, comm) => new object[] {
                                JoinType.Inner, mac.ID == comm.MachineID&&comm.State==(int)CommandStateEnum.正常&&comm.MachineID==MachineID,
                                }, (mac, comm) => new CommandsModel()
                                {
                                    Name = comm.Name,
                                    ActName = comm.ActName,
                                    CheckValue = comm.CheckValue,
                                    ID = comm.ID
                                }, (mac, comm) => comm.State == (int)CommandStateEnum.正常);
            return da;

            //var exp = Expressionable.Create<OtherCommand>();
            //exp.AndIF(!string.IsNullOrWhiteSpace(machineSearch.ActName), it => it.Name.Contains(machineSearch.ActName));
            //var Search = exp.ToExpression();

            ////调用方法
            //return await _dal.QuerySinglePageAsync(machineSearch.page, 10000, machineSearch.CountNo, (commands) => new OtherCommand
            //{
            //    ID = commands.ID,
            //    SeriesNo = commands.SeriesNo,
            //    Name = commands.Name,
            //    ActName = commands.ActName,
            //    CommandType = commands.CommandType,
            //    CheckValue = commands.CheckValue,
            //    CheckBit = commands.CheckBit,
            //}, Search, OtherCommand.OrdeName);
        }

        public async Task<MessageResult> SaveCmd(ActivePlan activePlan)
        {
            MessageResult messageResult = new MessageResult();
            var id = YitIdHelper.NextId();

            Commands commands = new Commands();

            commands.ID = id;
            commands.Name = activePlan.Name;
            commands.Sort = activePlan.Sort;
            commands.State = (int)CommandStateEnum.正常;
            commands.MachineID = activePlan.MachineID.ToLong();
            commands.CommandType = 4;
            commands.SeriesNo = activePlan.SeriesNo;
            commands.CommandText = JsonConvert.SerializeObject(activePlan.commands);
            var i = await _dal.Add(commands);
            messageResult.Succeed = i > 0;
            return messageResult;
        }

        public async Task<MessageResult> UpdateCmd(ActivePlan activePlan)
        {
            MessageResult messageResult = new MessageResult();

            var cmd = await _dal.QuerySingle<Commands>(x => x.ID == activePlan.Act);

            cmd.Name = activePlan.Name;
            cmd.Sort = activePlan.Sort;
            cmd.CommandType = 4;
            cmd.CommandText = JsonConvert.SerializeObject(activePlan.commands);

            messageResult.Succeed = await _dal.Update(cmd);
            return messageResult;
        }

        public async Task<ActivePlan> GetOtherCmds(long CommandID)
        {
            var data = await _dal.QuerySingle<Commands>(x => x.ID == CommandID);
            ActivePlan activePlan = new ActivePlan();
            activePlan.Act = CommandID;
            activePlan.Name = data.Name;
            activePlan.Sort = data.Sort;

            activePlan.commands = JsonConvert.DeserializeObject<List<Command>>(data.CommandText);

            return activePlan;
        }
    }
}