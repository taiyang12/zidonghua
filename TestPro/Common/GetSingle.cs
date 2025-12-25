using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestPro.Common
{
    ///// <summary>
    ///// 获取单例
    ///// </summary>
    ///// <typeparam name="T"></typeparam>
    //public class GetSingle<T> where T : Form, new()
    //{
    //    private static T t = null;
    //    public static T CreateInstrance()
    //    {
    //        if (null == t || t.IsDisposed)
    //        {
    //            t = new T();
    //        }
    //        return t;
    //    }
    //}
    /// <summary>
    /// 支持接口注入的单例提供器
    /// </summary>
    /// <typeparam name="T"> 接口类型 </typeparam>
    /// <summary>
    /// 支持构造函数注入的窗口单例提供器
    /// </summary>
    /// <typeparam name="T"> 窗口类型 </typeparam>
    public static class FormSingleton<T> where T : Form
    {
        private static readonly object _lock = new object();

        private static T _instance;

        private static Func<T> _instanceFactory;

        /// <summary>
        /// 设置窗口实例工厂（用于注入构造函数参数）
        /// </summary>
        /// <param name="factory"> 创建窗口实例的工厂方法，可包含构造函数参数 </param>
        public static void SetFactory(Func<T> factory)
        {
            lock (_lock)
            {
                _instanceFactory = factory;

                // 如果已存在实例，检查是否需要重建
                if (_instance?.IsDisposed != false)
                {
                    _instance = null;
                }
            }
        }

        /// <summary>
        /// 获取窗口单例实例
        /// </summary>
        /// <returns> 窗口单例实例 </returns>
        /// <exception cref="InvalidOperationException"> 当未设置工厂方法时抛出 </exception>
        public static T GetInstance()
        {
            // 双重检查锁定确保线程安全
            if (_instance?.IsDisposed == false)
                return _instance;

            lock (_lock)
            {
                if (_instance?.IsDisposed == false)
                    return _instance;

                // 必须通过工厂方法创建实例（确保构造函数参数被正确注入）
                if (_instanceFactory == null)
                {
                    throw new InvalidOperationException("请先调用SetFactory方法设置窗口实例工厂");
                }

                // 通过工厂方法创建实例（工厂方法内部处理构造函数注入）
                _instance = _instanceFactory();
                return _instance;
            }
        }

        /// <summary>
        /// 重置窗口实例（关闭现有窗口并释放）
        /// </summary>
        public static void Reset()
        {
            lock (_lock)
            {
                if (_instance?.IsDisposed == false)
                {
                    _instance.Close();
                    _instance.Dispose();
                }
                _instance = null;
            }
        }
    }
}