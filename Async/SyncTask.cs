using EosCore.Common.App;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Async
{
    public static class SyncTask
    {
        /// <summary>
        /// 阻塞等待任务完成，仅用于无法异步调用的场和
        /// </summary>
        /// <param name="task">任务</param>
        public static void Run(Task task)
        {
            Task ltask;
            //并行度大于1，当前线程阻塞，等待任务完成。
            //并行度大于1时，当前线程阻塞也不影响调度所以当前线程阻塞也不会死锁
            if (TaskScheduler.Current.MaximumConcurrencyLevel > 1)
            {
                ltask = task;
            }
            //并行度小于1，当前线程阻塞，使用新线程执行任务
            //并行度小于1时，当前线程阻塞则没有线程可以执行任务，所以必须使用新线程执行任务
            else
            {
                //传播上下文
                var context = CallContext.HostContext;
                ltask = Task.Run(async () =>
                {
                    var originalContext = CallContext.HostContext;
                    CallContext.HostContext = context;
                    try
                    {
                        await task;
                    }
                    finally
                    {
                        CallContext.HostContext = originalContext;
                    }
                });

            }
            ltask.Wait();
        }
        /// <summary>
        /// 阻塞等待任务完成，仅用于无法异步调用的场和
        /// </summary>
        /// <typeparam name="T">返回值类型</typeparam>
        /// <param name="task">任务</param>
        /// <returns>任务返回值</returns>
        public static T Run<T>(Task<T> task)
        {
            Task<T> ltask;
            //并行度大于1，当前线程阻塞，等待任务完成。
            //并行度大于1时，当前线程阻塞也不影响调度所以当前线程阻塞也不会死锁
            if (TaskScheduler.Current.MaximumConcurrencyLevel > 1)
            {
                ltask = task;
            }
            //并行度小于1，当前线程阻塞，使用新线程执行任务
            //并行度小于1时，当前线程阻塞则没有线程可以执行任务，所以必须使用新线程执行任务
            else
            {
                //传播上下文
                var context = CallContext.HostContext;
                ltask = Task.Run(async () =>
                {
                    var originalContext = CallContext.HostContext;
                    CallContext.HostContext = context;
                    try
                    {
                        return await task;
                    }
                    finally
                    {
                        CallContext.HostContext = originalContext;
                    }
                });

            }
            ltask.Wait();
            return ltask.Result;
        }
    }
}
