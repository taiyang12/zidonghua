using SqlSugar;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Area = Test.Retirement.Model.SysModels.Area;

namespace Test.Retirement.IRepository.Basic
{
    /// <summary>
    /// 仓储基础接口
    /// </summary>
    public interface IBasicRepository
    {
        #region 事务

        /// <summary>
        /// 启用事务
        /// </summary>
        void BeginTran();

        /// <summary>
        /// 提交事务
        /// </summary>
        void CommitTran();

        /// <summary>
        /// 回滚事务
        /// </summary>
        void RollbackTran();

        #endregion 事务

        #region 增删改查

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model"> </param>
        /// <returns> </returns>
        Task<int> Add<T>(T model) where T : class, new();

        /// <summary>
        /// 新增后返回实体
        /// </summary>
        /// <param name="model"> </param>
        /// <param name="IsBackEntity"> </param>
        /// <returns> </returns>
        Task<T> Add<T>(T model, bool IsBackEntity) where T : class, new();

        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="listEntity"> </param>
        /// <returns> </returns>
        Task<int> Add<T>(List<T> listEntity) where T : class, new();

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        Task<bool> Delete<T>(int ID) where T : class, new();

        /// <summary>
        /// 删除
        /// </summary>
        /// <typeparam name="T"> </typeparam>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        Task<bool> Del<T>(long ID) where T : class, new();

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids"> </param>
        /// <returns> </returns>
        Task<bool> DeleteByIds<T>(object[] ids) where T : class, new();

        /// <summary>
        /// 根据表达式删除
        /// </summary>
        /// <typeparam name="T"> </typeparam>
        /// <param name="ids"> </param>
        /// <returns> </returns>
        Task<bool> DelByCond<T>(Expression<Func<T, bool>> DelExpression) where T : class, new();

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="model"> </param>
        /// <returns> </returns>
        Task<bool> Update<T>(T model) where T : class, new();

        Task<bool> Update<T>(List<T> model) where T : class, new();

        /// <summary>
        /// 软删除与注销/恢复审核统一方法
        /// </summary>
        /// <param name="State"> </param>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        Task<bool> Update<T>(Expression<Func<T, bool>> whereExpression, Expression<Func<T, bool>> whereExpressio) where T : class, new();

        Task<List<T>> Query<T>() where T : class, new();

        Task<List<T>> Query<T>(Expression<Func<T, bool>> whereExpression) where T : class, new();

        Task<List<T>> Query<T>(Expression<Func<T, bool>> whereExpression, string OrderbyLambda) where T : class, new();

        /// <summary>
        /// 返回单个类
        /// </summary>
        /// <typeparam name="T"> </typeparam>
        /// <param name="whereExpression"> </param>
        /// <returns> </returns>
        Task<T> QuerySingle<T>(Expression<Func<T, bool>> whereExpression) where T : class, new();

        Task<bool> ExistBol<T>(Expression<Func<T, bool>> whereExpression) where T : class, new();

        #endregion 增删改查

        #region 执行SQL语句

        Task<DataTable> ExecuteBySql(string strSql);

        Task<DataTable> ExecuteBySql(string strSql, SugarParameter sugarParameter);

        Task<DataTable> ExecuteBySql(string strSql, SugarParameter[] sugarParameter);

        Task<int> ExecuteIntBySql(string sql, SugarParameter sugarParameter);

        Task<int> ExecuteIntBySql(string sql, SugarParameter[] sugarParameter);

        #endregion 执行SQL语句

        #region 获取省市县

        /// <summary>
        /// 省 如山东省
        /// </summary>
        /// <returns> </returns>
        Task<List<Province>> GetProvince();

        /// <summary>
        /// 城市 如济南市
        /// </summary>
        /// <param name="Pid"> </param>
        /// <returns> </returns>
        Task<List<City>> GetCity(string Pid);

        /// <summary>
        /// 区 如 高新区
        /// </summary>
        /// <param name="Cid"> </param>
        /// <returns> </returns>
        Task<List<Area>> GetArea(string Cid);

        /// <summary>
        /// 街道
        /// </summary>
        /// <param name="Pid"> </param>
        /// <returns> </returns>
        Task<List<Street>> GetStreet(string Aid);

        #endregion 获取省市县

        #region 多表联查 最大支持16个表

        Task<List<TResult>> QueryMuchAsync<T, T2, TResult>(
            Expression<Func<T, T2, object[]>> joinExpression,
            Expression<Func<T, T2, TResult>> selectExpression,
            Expression<Func<T, T2, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, object>> groupExpression = null);

        Task<List<TResult>> QueryMuchAsync<T, T2, T3, TResult>(
            Expression<Func<T, T2, T3, object[]>> joinExpression,
            Expression<Func<T, T2, T3, TResult>> selectExpression,
            Expression<Func<T, T2, T3, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, object>> groupExpression = null);

        Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, TResult>(
            Expression<Func<T, T2, T3, T4, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, object>> groupExpression = null);

        Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, TResult>(
            Expression<Func<T, T2, T3, T4, T5, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, object>> groupExpression = null);

        Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, object>> groupExpression = null);

        Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, T7, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, T7, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, object>> groupExpression = null);

        Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, T7, T8, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, bool>> whereLambda = null,
             string OrderbyLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, object>> groupExpression = null);

        Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, T7, T8, T9, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, bool>> whereLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, object>> groupExpression = null);

        Task<List<TResult>> QueryMuchAsync<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>(
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, bool>> whereLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, T9, T10, object>> groupExpression = null);

        #endregion 多表联查 最大支持16个表

        #region 多表联查分页  最大支持16个表

        Task<UIDataGrid> QueryMuchPageAsync<T, T2, TResult>(
       int Page, int rows, int CountNO,
            Expression<Func<T, T2, object[]>> joinExpression,
            Expression<Func<T, T2, TResult>> selectExpression,
            Expression<Func<T, T2, bool>> whereLambda = null,
                string OrderLambda = null,
            Expression<Func<T, T2, object>> groupExpression = null) where T : class, new();

        Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, TResult>(
        int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, object[]>> joinExpression,
            Expression<Func<T, T2, T3, TResult>> selectExpression,
            Expression<Func<T, T2, T3, bool>> whereLambda = null,
                string OrderLambda = null,
            Expression<Func<T, T2, T3, object>> groupExpression = null) where T : class, new();

        Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, TResult>(
           int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, T4, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, bool>> whereLambda = null,
                string OrderLambda = null,
            Expression<Func<T, T2, T3, T4, object>> groupExpression = null) where T : class, new();

        Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, T5, TResult>(
            int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, T4, T5, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, bool>> whereLambda = null,
                string OrderLambda = null,
            Expression<Func<T, T2, T3, T4, T5, object>> groupExpression = null) where T : class, new();

        Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, T5, T6, TResult>(
       int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, T4, T5, T6, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, bool>> whereLambda = null,
                string OrderLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, object>> groupExpression = null) where T : class, new();

        Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, T5, T6, T7, TResult>(
           int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, bool>> whereLambda = null,
                string OrderLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, object>> groupExpression = null) where T : class, new();

        Task<UIDataGrid> QueryMuchPageAsync<T, T2, T3, T4, T5, T6, T7, T8, TResult>(
        int Page, int rows, int CountNO,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, object[]>> joinExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, TResult>> selectExpression,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, bool>> whereLambda = null,
                string OrderLambda = null,
            Expression<Func<T, T2, T3, T4, T5, T6, T7, T8, object>> groupExpression = null) where T : class, new();

        #endregion 多表联查分页  最大支持16个表

        #region 单表分页查询

        /// <summary>
        /// 单表
        /// </summary>
        /// <typeparam name="T"> </typeparam>
        /// <typeparam name="TResult"> </typeparam>
        /// <param name="pagination"> </param>
        /// <param name="selectExpression"> </param>
        /// <param name="whereLambda"> </param>
        /// <param name="groupExpression"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> QuerySinglePageAsync<T, TResult>(int Page, int rows, int CountNO, Expression<Func<T, TResult>> selectExpression,
    Expression<Func<T, bool>> whereLambda = null,
    string OrderLambda = null,
    Expression<Func<T, object>> groupExpression = null)
    where T : class, new();

        #endregion 单表分页查询

        #region 写日志

        void WriteLog(LoggerEntity loggerEntity);

        void WriteLog(PlanLog loggerEntity);

        #endregion 写日志

        DataTable GetDataTableData(string sql);
    }
}