using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    /// <summary>
    /// 应用程序处理上下文
    /// 用来为桌面应用程序（服务程序）、Web应用程序提供一致的上下文接口
    /// </summary>
    public interface IProcessContext
    {
        /// <summary>
        /// 请求
        /// </summary>
        IProcessRequest Request { get; }
        /// <summary>
        /// 响应
        /// </summary>
        IProcessResponse Response { get; }
        /// <summary>
        /// 此次处理中全局共享数据
        /// </summary>
        IDictionary<object, object?> Items { get; }
        /// <summary>
        /// 请求完成时的回调通知
        /// </summary>
        /// <param name="callback">回调方法</param>
        /// <returns>订阅标记</returns>
        //ISubscriptionToken? AddOnRequestCompleted(Action<IProcessContext> callback);
        /// <summary>
        /// 在处理管道完成时调用Disposable
        /// </summary>
        /// <param name="target"></param>
        /// <returns>订阅标记</returns>
        //ISubscriptionToken? DisposeOnPipelineCompleted(IDisposable target);
        /// <summary>
        /// 获取应用程序开始时间
        /// </summary>
        /// <returns></returns>
        DateTime GetApplicationStartTime();
        /// <summary>
        /// 处理响应的客户端缓存
        /// </summary>
        /// <param name="lastModifyTime"></param>
        /// <param name="etag"></param>
        /// <returns></returns>
        bool ProcessClientCache(DateTime? lastModifyTime, string etag);
        /// <summary>
        /// 获取缓存项
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        object? GetCacheItem(string name);
        /// <summary>
        /// 设置缓存项
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        void SetCacheItem(string name, object value);
    }
}
