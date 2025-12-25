using SqlSugar;
using SqlSugar.Extensions;
using System.Data;
using System.Linq.Expressions;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Area = Test.Retirement.Model.SysModels.Area;

namespace Test.Retirement.Repository.Basic
{
    public class BasicRepository : IBasicRepository
    {
        public readonly ISqlSugarClient DB;

        public BasicRepository(ISqlSugarClient sqlSugar)
        {
            //_unitOfWork = unitOfWork;
            DB = sqlSugar;
        }

        #region 事务

        /// <summary>
        /// 启用事务
        /// </summary>
        public void BeginTran()
        {
            DB.AsTenant().BeginTran();
        }

        /// <summary>
        /// 提交事务
        /// </summary>
        public void CommitTran()
        {
            DB.AsTenant().CommitTran();
        }

        /// <summary>
        /// 回滚事务
        /// </summary>
        public void RollbackTran()
        {
            DB.AsTenant().RollbackTran();
        }

        #endregion 事务

        public virtual async Task<int> Add<T>(T model) where T : class, new()
        {
            try
            {
                return await DB.Insertable(model).ExecuteCommandAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public virtual async Task<T> Add<T>(T model, bool IsBackEntity) where T : class, new()
        {
            return await DB.Insertable(model).ExecuteReturnEntityAsync();
        }

        public virtual async Task<int> Add<T>(List<T> listEntity) where T : class, new()
        {
            return await DB.Insertable(listEntity).ExecuteCommandAsync();
        }

        public virtual async Task<bool> Delete<T>(int ID) where T : class, new()
        {
            return await DB.Deleteable<T>(ID).ExecuteCommandAsync() > 0;
        }

        public virtual async Task<bool> Del<T>(long ID) where T : class, new()
        {
            return await DB.Deleteable<T>(ID).ExecuteCommandAsync() > 0;
        }

        /// <summary>
        /// 根据表达式删除
        /// </summary>
        /// <typeparam name="T"> </typeparam>
        /// <param name="ids"> </param>
        /// <returns> </returns>
        public virtual async Task<bool> DelByCond<T>(Expression<Func<T, bool>> DelExpression) where T : class, new()
        {
            return await DB.Deleteable<T>().Where(DelExpression).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> DeleteByIds<T>(object[] ids) where T : class, new()
        {
            return await DB.Deleteable<T>(ids).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> ExistBol<T>(Expression<Func<T, bool>> whereExpression) where T : class, new()
        {
            return await DB.Queryable<T>().Where(whereExpression).AnyAsync();
        }

        public async Task<List<T>> Query<T>() where T : class, new()
        {
            return await DB.Queryable<T>().ToListAsync();
        }

        public async Task<List<T>> Query<T>(Expression<Func<T, bool>> whereExpression) where T : class, new()
        {
            return await DB.Queryable<T>().Where(whereExpression).ToListAsync();
        }

        public async Task<List<T>> Query<T>(Expression<Func<T, bool>> whereExpression, string OrderbyLambda) where T : class, new()
        {
            return await DB.Queryable<T>().Where(whereExpression).OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda).ToListAsync();
        }

        public async Task<T> QuerySingle<T>(Expression<Func<T, bool>> whereExpression) where T : class, new()
        {
            var lst = await DB.Queryable<T>().Where(whereExpression).FirstAsync();
            return lst;
        }

        public async Task<bool> Update<T>(T model) where T : class, new()
        {
            return await DB.Updateable(model).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> Update<T>(List<T> model) where T : class, new()
        {
            return await DB.Updateable(model).ExecuteCommandAsync() > 0;
        }

        public async Task<bool> Update<T>(Expression<Func<T, bool>> whereExpression, Expression<Func<T, bool>> whereExpressio) where T : class, new()
        {
            return await DB.Updateable<T>().SetColumns(whereExpression).Where(whereExpressio).ExecuteCommandAsync() > 0;
        }

        public async Task<int> Update<T>(Expression<Func<T, bool>> whereExpression) where T : class, new()
        {
            return await DB.Updateable<T>().SetColumnsIF(whereExpression != null, whereExpression).ExecuteCommandAsync();
        }

        public async Task<DataTable> ExecuteBySql(string strSql)
        {
            return await DB.Ado.GetDataTableAsync(strSql);
        }

        public DataTable GetDataTableData(string strSql)
        {
            return DB.Ado.GetDataTable(strSql);
        }

        public async Task<DataTable> ExecuteBySql(string strSql, SugarParameter sugarParameter)
        {
            return await DB.Ado.GetDataTableAsync(strSql, sugarParameter);
        }

        public async Task<DataTable> ExecuteBySql(string strSql, SugarParameter[] sugarParameter)
        {
            return await DB.Ado.GetDataTableAsync(strSql, sugarParameter);
        }

        public async Task<int> ExecuteIntBySql(string sql, SugarParameter sugarParameter)
        {
            return await DB.Ado.ExecuteCommandAsync(sql, sugarParameter);
        }

        public async Task<int> ExecuteIntBySql(string sql, SugarParameter[] sugarParameter)
        {
            return await DB.Ado.ExecuteCommandAsync(sql, sugarParameter);
        }

        #region 四级联动

        /// <summary>
        /// 省 如山东省
        /// </summary>
        /// <returns> </returns>
        public async Task<List<Province>> GetProvince()
        {
            return await DB.Queryable<Province>().ToListAsync();
        }

        /// <summary>
        /// 城市 如济南市
        /// </summary>
        /// <param name="Pid"> </param>
        /// <returns> </returns>
        public async Task<List<City>> GetCity(string Pid)
        {
            return await DB.Queryable<City>().Where(it => it.pid == Pid).ToListAsync();
        }

        /// <summary>
        /// 区 如 高新区
        /// </summary>
        /// <param name="Cid"> </param>
        /// <returns> </returns>
        public async Task<List<Area>> GetArea(string Cid)
        {
            return await DB.Queryable<Area>().Where(it => it.pid == Cid).ToListAsync();
        }

        /// <summary>
        /// 街道
        /// </summary>
        /// <param name="Pid"> </param>
        /// <returns> </returns>
        public async Task<List<Street>> GetStreet(string Aid)
        {
            return await DB.Queryable<Street>().Where(it => it.pid == Aid).ToListAsync();
        }

        #endregion 四级联动

        #region 多表联查，最大支持16个表

        public async Task<List<TResult>> QueryMuchAsync<T, T2, TResult>(
            Expression<Func<T, T2, object[]>> joinExpression, Expression<Func<T, T2, TResult>> selectExpression,
            Expression<Func<T, T2, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, object>> groupExpression = null)
        {
            var query = DB.Queryable(joinExpression);
            if (groupExpression.IsNotNull())
            {
                query = query.GroupBy(groupExpression);
            }

            return await query.OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda)
                .WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression)
                .ToListAsync();
        }

        public async Task<List<TResult>> QueryMuchAsync<T, T2, T3, TResult>(
            Expression<Func<T, T2, T3, object[]>> joinExpression,
            Expression<Func<T, T2, T3, TResult>> selectExpression,
            Expression<Func<T, T2, T3, bool>> whereLambda = null,
               string OrderbyLambda = null,
            Expression<Func<T, T2, T3, object>> groupExpression = null)
        {
            var query = DB.Queryable(joinExpression);
            if (groupExpression.IsNotNull())
            {
                query = query.GroupBy(groupExpression);
            }

            return await query.OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda)
                .WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression)
                .ToListAsync();
        }

        public async Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, TResult>(
            Expression<Func<T, T2, T3, T4, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, object>> groupExpression = null)
        {
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            return await query.OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda).WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression)
                .ToListAsync();
        }

        public async Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, TResult>(
            Expression<Func<T, T2, T3, T4, T5, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, object>> groupExpression = null)
        {
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            return await query.OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda).WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression)
                .ToListAsync();
        }

        public async Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, object>> groupExpression = null)
        {
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            return await query.OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda).WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression)
                .ToListAsync();
        }

        public async Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, T7, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, T7, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, object>> groupExpression = null)
        {
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            return await query.OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda).WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression)
                .ToListAsync();
        }

        public async Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, T7, T8, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, object>> groupExpression = null)
        {
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            return await query.OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda).WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression)
                .ToListAsync();
        }

        public async Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, bool>> whereLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, object>> groupExpression = null)
        {
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            return await query.WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression)
                .ToListAsync();
        }

        public async Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, bool>> whereLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, object>> groupExpression = null)
        {
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            return await query.WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression)
                .ToListAsync();
        }

        #endregion 多表联查，最大支持16个表

        #region 多表联查分页 最大支持16个表

        public async Task<UIDataGrid> QueryMuchPageAsync<T, T2, TResult>(int Page, int rows, int CountNO,
            Expression<Func<T, T2, object[]>> joinExpression, Expression<Func<T, T2, TResult>> selectExpression,
            Expression<Func<T, T2, bool>> whereLambda = null,
            string OrderbyLambda = null,
            Expression<Func<T, T2, object>> groupExpression = null)
            where T : class, new()
        {
            RefAsync<int> totalCount = 0;
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            var list = await query
                  .OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda)
                .WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression).ToPageListAsync(Page, rows, totalCount);
            CountNO = totalCount;
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = list
            };
            return uIDataGrid;
        }

        public async Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, TResult>(int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, object[]>> joinExpression,
            Expression<Func<T, T2, T3, TResult>> selectExpression,
            Expression<Func<T, T2, T3, bool>> whereLambda = null,
            string OrderbyLambda = null,
            Expression<Func<T, T2, T3, object>> groupExpression = null) where T : class, new()
        {
            RefAsync<int> totalCount = 0;
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            var list = await query
          .OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda)
                .WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression).ToPageListAsync(Page, rows, totalCount);
            CountNO = totalCount;
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = list
            };
            return uIDataGrid;
        }

        public async Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, TResult>(int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, T4, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, object>> groupExpression = null) where T : class, new()
        {
            RefAsync<int> totalCount = 0;
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            var list = await query
              .OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda)
                .WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression).ToPageListAsync(Page, rows, totalCount);
            CountNO = totalCount;
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = list
            };
            return uIDataGrid;
        }

        public async Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, T5, TResult>(int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, T4, T5, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, object>> groupExpression = null) where T : class, new()
        {
            RefAsync<int> totalCount = 0;
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            var list = await query
                   .OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda)
                .WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression).ToPageListAsync(Page, rows, totalCount);
            CountNO = totalCount;
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = list
            };
            return uIDataGrid;
        }

        public async Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, T5, T6, TResult>(int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, T4, T5, T6, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, TResult>> selectExpression,

            Expression<Func<T, T2, T3, T4, T5, T6, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, object>> groupExpression = null) where T : class, new()
        {
            RefAsync<int> totalCount = 0;
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            var list = await query
               .OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda)
                .WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression).ToPageListAsync(Page, rows, totalCount);
            CountNO = totalCount;
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = list
            };
            return uIDataGrid;
        }

        public async Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, T5, T6, T7, TResult>(
            int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, bool>> whereLambda = null,
                            string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, object>> groupExpression = null) where T : class, new()
        {
            RefAsync<int> totalCount = 0;
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            var list = await query
              .OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda)
                .WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression).ToPageListAsync(Page, rows, totalCount);
            CountNO = totalCount;
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = list
            };
            return uIDataGrid;
        }

        public async Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, T5, T6, T7, T8, TResult>(
         int Page, int rows, int CountNO, Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, object>> groupExpression = null) where T : class, new()
        {
            RefAsync<int> totalCount = 0;
            var query = DB.Queryable(joinExpression);
            if (!groupExpression.IsNullOrEmpty())
            {
                query = query.GroupBy(groupExpression);
            }

            var list = await query.OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda).WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression).ToPageListAsync(Page, rows, totalCount);
            CountNO = totalCount;
            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = list
            };
            return uIDataGrid;
        }

        #endregion 多表联查分页 最大支持16个表

        #region 单表查询

        /// <summary>
        /// 单表查询
        /// </summary>
        /// <typeparam name="T"> </typeparam>
        /// <typeparam name="TResult"> </typeparam>
        /// <param name="pagination"> </param>
        /// <param name="selectExpression"> </param>
        /// <param name="whereLambda"> </param>
        /// <param name="groupExpression"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> QuerySinglePageAsync<T, TResult>(int Page, int rows, int CountNO, Expression<Func<T, TResult>> selectExpression,
    Expression<Func<T, bool>> whereLambda = null,
    string OrderbyLambda = null,
    Expression<Func<T, object>> groupExpression = null)
    where T : class, new()
        {
            RefAsync<int> totalCount = 0;
            var list = await DB.Queryable<T>()
                .OrderByIF(!OrderbyLambda.IsNullOrEmpty(), OrderbyLambda)
                .WhereIF(!whereLambda.IsNullOrEmpty(), whereLambda)
                .Select(selectExpression).ToPageListAsync(Page, rows, totalCount);
            CountNO = totalCount;

            UIDataGrid uIDataGrid = new UIDataGrid
            {
                code = "0",
                count = totalCount.ObjToString(),
                data = list
            };
            return uIDataGrid;
        }

        #endregion 单表查询

        #region 写日志

        public void WriteLog(LoggerEntity loggerEntity)
        {
            try
            {
                loggerEntity.LogTime = DateTime.Now;
                DB.Insertable(loggerEntity).ExecuteCommand();
            }
            catch (Exception ex)
            {
            }
        }

        public void WriteLog(PlanLog loggerEntity)
        {
            try
            {
                loggerEntity.Time = DateTime.Now;
                DB.Insertable(loggerEntity).ExecuteCommand();
            }
            catch (Exception ex)
            {
            }
        }

        public Task<UIDataGrid> QuerySinglePageAsync<T1, T2, T3, T4, T5>(int page, int rows, int countNO, Func<object, object, object, object, object, object[]> value, Expression<Func<T1, T2, T3, T4, T5, bool>> expression, string ordeName)
        {
            throw new NotImplementedException();
        }

        #endregion 写日志
    }
}