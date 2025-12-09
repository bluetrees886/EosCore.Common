using EosCore.Common.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace EosCore.Common.Exceptions
{
    public class ExceptionPolicy
    {
        /// <summary>
        /// 系统异常处理函数
        /// </summary>
        /// <param name="ex">异常</param>
        /// <param name="log">日志组件</param>
        /// <param name="autoAlertErr"></param>
        /// <returns>预留返回值表示是否处理完毕，一般为true，暂无意义</returns>
        public static bool HandleException(Exception ex, ILog log, bool autoAlertErr = true)
        {
            if (ex is FriendlyException fdex)
            {
                fdex.Log(log);
                log.Warn(ex.Message);
            }
            else if (ex is FatalException)
            {
                ex.Log(log);
                log.Fatal(BuildLogMessage(ex), ex);
            }
            else
            {
                log.Error(BuildLogMessage(ex), ex);
            }
            return true;
        }

        private static string BuildLogMessage(Exception? ex)
        {
            if (ex != null)
            {
                return string.Format("{0}:{1}\r\n{2}\r\n[{3}]", ex.GetType().FullName, ex.Message, ex.StackTrace, BuildLogMessage(ex.InnerException));
            }
            return string.Empty;
        }
    }
}
