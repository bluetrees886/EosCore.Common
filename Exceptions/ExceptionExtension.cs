using EosCore.Common.App;
using EosCore.Common.Exceptions;
using EosCore.Common.Logger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace System
{
    public static class ExceptionExtension
    {
        public static string BuildHtmlMessage(this Exception? err, string format = "<blockquote>{0}{1}</blockquote>")
        {
            if (err != null)
            {
                if (err is FriendlyException)
                    return err.Message;
                return string.Format(format, WebUtility.HtmlEncode(err.Message), err.InnerException.BuildHtmlMessage(format));
            }
            return string.Empty;
        }
        public static string BuildLogMessage(this Exception? err)
        {
            if (err != null)
            {
                if (ProcessContext.Current != null)
                {
                    //var requst = ProcessContext.Current.Request;
                    //string requestUrl = $"{ProcessContext.Current.Request.Url}";
                    StringBuilder build = new StringBuilder();
                    if (ProcessContext.Current.Request != null && ProcessContext.Current.Request.Url != null)
                    {
                        var requestUrl = ProcessContext.Current.Request.Url.ToString();
                        build.AppendFormat("在请求地址：\"{0}\"时出现异常!", requestUrl).AppendLine();
                    }
                    build.AppendFormat("错误信息为:{0}:{1}\r\n{2}\r\n[{3}]", err.GetType().FullName, err.Message, err.StackTrace, BuildLogMessage(err.InnerException));
                    return build.ToString();
                }
                else
                {
                    return string.Format("{0}:{1}\r\n{2}\r\n[{3}]", err.GetType().FullName, err.Message, err.StackTrace, BuildLogMessage(err.InnerException));
                }
            }
            return string.Empty;
        }
        public static void Log(this Exception? err, ILog log)
        {
            if (err is FriendlyException ferr)
                log.Warn(ferr.BuildLogMessage());
            else if (err is FatalException fterr)
                log.Fatal(fterr.BuildLogMessage());
            else if (err is BaseException berr)
                log.Error(berr.BuildLogMessage());
            else if (err != null)
                log.Error(err.BuildLogMessage());
        }
    }
}
