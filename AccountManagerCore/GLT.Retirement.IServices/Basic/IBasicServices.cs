using SqlSugar;
using System.Data;
using System.Linq.Expressions;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.TableEntity.Main;

namespace Test.Retirement.IServices.Basic
{
    /// <summary>
    /// 基础接口
    /// </summary>
    public interface IBasicServices
    {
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

        /// <summary>
        /// 软删除与注销/恢复审核统一方法
        /// </summary>
        /// <param name="State"> </param>
        /// <param name="ID"> </param>
        /// <returns> </returns>
        Task<bool> Update<T>(Expression<Func<T, bool>> whereExpression, Expression<Func<T, bool>> whereExpressio) where T : class, new();

        /// <summary>
        /// 查询全部
        /// </summary>
        /// <typeparam name="T"> </typeparam>
        /// <returns> </returns>
        Task<List<T>> Query<T>() where T : class, new();

        /// <summary>
        /// 根据条件查询(复杂查询建议直接写SQL)
        /// </summary>
        /// <typeparam name="T"> </typeparam>
        /// <param name="whereExpression"> </param>
        /// <returns> </returns>
        Task<List<T>> Query<T>(Expression<Func<T, bool>> whereExpression) where T : class, new();

        /// <summary>
        /// 查询单个类,增加排序
        /// </summary>
        /// <typeparam name="T"> </typeparam>
        /// <param name="whereExpression"> </param>
        /// <param name="OrderbyLambda"> </param>
        /// <returns> </returns>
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

        #endregion 执行SQL语句

        #region 获取省市县

        /// <summary>
        /// 省 如山东省
        /// </summary>
        /// <returns> </returns>
        Task<List<SelectViewData>> GetProvince();

        /// <summary>
        /// 城市 如济南市
        /// </summary>
        /// <param name="Pid"> </param>
        /// <returns> </returns>
        Task<List<SelectViewData>> GetCity(string Pid);

        /// <summary>
        /// 区 如 高新区
        /// </summary>
        /// <param name="Cid"> </param>
        /// <returns> </returns>
        Task<List<SelectViewData>> GetArea(string Cid);

        /// <summary>
        /// 街道
        /// </summary>
        /// <param name="Pid"> </param>
        /// <returns> </returns>
        Task<List<SelectViewData>> GetStreet(string Aid);

        #endregion 获取省市县

        #region 写日志接口

        /// <summary>
        /// 写日志
        /// </summary>
        /// <param name="loggerEntity"> </param>
        void WriteLog(LoggerEntity loggerEntity);

        void WriteLog(PlanLog loggerEntity);

        #endregion 写日志接口

        #region 无异步

        DataTable GetDataTableData(string sql);

        #endregion 无异步
    }
}