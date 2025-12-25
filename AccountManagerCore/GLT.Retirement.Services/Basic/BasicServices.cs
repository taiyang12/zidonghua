using SqlSugar;
using System.Data;
using System.Linq.Expressions;
using System.Security.Cryptography;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.Basic;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.TableEntity.Main;

namespace Test.Retirement.Services.Basic
{
    public class BasicServices : IBasicServices
    {
        public IBasicRepository BaseDal;//通过在子类的构造函数中注入，这里是基类，不用构造函数

        public virtual async Task<int> Add<T>(T model) where T : class, new()
        {
            return await BaseDal.Add(model);
        }

        public virtual async Task<int> Add<T>(List<T> listEntity) where T : class, new()
        {
            return await BaseDal.Add(listEntity);
        }

        public virtual async Task<T> Add<T>(T listEntity, bool IsBackEntiy) where T : class, new()
        {
            return await BaseDal.Add(listEntity, true);
        }

        public virtual async Task<bool> Delete<T>(int ID) where T : class, new()
        {
            return await BaseDal.Delete<T>(ID);
        }

        public virtual async Task<bool> Del<T>(long ID) where T : class, new()
        {
            return await BaseDal.Del<T>(ID);
        }

        public virtual async Task<bool> DeleteByIds<T>(object[] ids) where T : class, new()
        {
            return await BaseDal.DeleteByIds<T>(ids);
        }

        public virtual async Task<bool> DelByCond<T>(Expression<Func<T, bool>> DelExpression) where T : class, new()
        {
            return await BaseDal.DelByCond<T>(DelExpression);
        }

        public async Task<DataTable> ExecuteBySql(string strSql)
        {
            return await BaseDal.ExecuteBySql(strSql);
        }

        public DataTable GetDataTableData(string strSql)
        {
            return BaseDal.GetDataTableData(strSql);
        }

        public async Task<DataTable> ExecuteBySql(string strSql, SugarParameter sugarParameter)
        {
            return await BaseDal.ExecuteBySql(strSql, sugarParameter);
        }

        public async Task<bool> ExistBol<T>(Expression<Func<T, bool>> whereExpression) where T : class, new()
        {
            return await BaseDal.ExistBol(whereExpression);
        }

        public async Task<List<T>> Query<T>() where T : class, new()
        {
            return await BaseDal.Query<T>();
        }

        public async Task<List<T>> Query<T>(Expression<Func<T, bool>> whereExpression) where T : class, new()
        {
            return await BaseDal.Query(whereExpression);
        }

        public async Task<List<T>> Query<T>(Expression<Func<T, bool>> whereExpression, string OrderbyLambda) where T : class, new()
        {
            return await BaseDal.Query(whereExpression, OrderbyLambda);
        }

        public async Task<T> QuerySingle<T>(Expression<Func<T, bool>> whereExpression) where T : class, new()
        {
            return await BaseDal.QuerySingle(whereExpression);
        }

        public async Task<bool> Update<T>(T model) where T : class, new()
        {
            return await BaseDal.Update(model);
        }

        public async Task<bool> Update<T>(Expression<Func<T, bool>> whereExpression, Expression<Func<T, bool>> whereExpressio) where T : class, new()
        {
            return await BaseDal.Update(whereExpression, whereExpressio);
        }

        #region 四级联动

        /// <summary>
        /// 省 如山东省
        /// </summary>
        /// <returns> </returns>
        public async Task<List<SelectViewData>> GetProvince()
        {
            var data = await BaseDal.GetProvince();
            List<SelectViewData> Province = new List<SelectViewData>();
            if (data.Count > 0)
            {
                //转换实体
                Province = data.Select(p => new SelectViewData { name = p.name, value = p.id }).ToList();
            }
            return Province;
        }

        /// <summary>
        /// 城市 如济南市
        /// </summary>
        /// <param name="Pid"> </param>
        /// <returns> </returns>
        public async Task<List<SelectViewData>> GetCity(string Pid)
        {
            var data = await BaseDal.GetCity(Pid);
            List<SelectViewData> City = new List<SelectViewData>();
            if (data.Count > 0)
            {
                //转换实体
                City = data.Select(p => new SelectViewData { name = p.name, value = p.id }).ToList();
            }
            return City;
        }

        /// <summary>
        /// 区 如 高新区
        /// </summary>
        /// <param name="Cid"> </param>
        /// <returns> </returns>
        public async Task<List<SelectViewData>> GetArea(string Cid)
        {
            var data = await BaseDal.GetArea(Cid);
            List<SelectViewData> Area = new List<SelectViewData>();
            if (data.Count > 0)
            {
                //转换实体
                Area = data.Select(p => new SelectViewData { name = p.name, value = p.id }).ToList();
            }
            return Area;
        }

        /// <summary>
        /// 街道
        /// </summary>
        /// <param name="Pid"> </param>
        /// <returns> </returns>
        public async Task<List<SelectViewData>> GetStreet(string Aid)
        {
            var data = await BaseDal.GetStreet(Aid);
            List<SelectViewData> Street = new List<SelectViewData>();
            if (data.Count > 0)
            {
                //转换实体
                Street = data.Select(p => new SelectViewData { name = p.name, value = p.id }).ToList();
            }
            return Street;
        }

        #endregion 四级联动

        #region 写日志

        public void WriteLog(LoggerEntity loggerEntity)
        {
            BaseDal.WriteLog(loggerEntity);
        }

        public void WriteLog(PlanLog loggerEntity)
        {
            BaseDal.WriteLog(loggerEntity);
        }

        #endregion 写日志
    }
}