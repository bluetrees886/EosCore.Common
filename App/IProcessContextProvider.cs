using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.App
{
    /// <summary>
    /// 应用程序处理上下文提供者
    /// </summary>
    public interface IProcessContextProvider
    {
        /// <summary>
        /// 尝试获取当前应用程序处理上下文
        /// </summary>
        /// <param name="processContext">当前应用程序处理上下文</param>
        /// <returns>是否获取到应用程序处理上下文</returns>
        bool TryGetProcessContext([NotNullWhen(true)]out IProcessContext? processContext);
    }
}
