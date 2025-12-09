using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace EosCore.Common.Logger
{
    internal class DefaultLog : ILog
    {
        //private string _filePath => $"{DateTimeOffset.Now:yyyyMMdd}.log";
        public string Name { get; private set; }
        
        public void Debug(object message)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Debug));
            Trace.WriteLine(message);
        }

        public void Debug(object message, Exception exception)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Debug));
            Trace.WriteLine(message);
            Trace.WriteLine(exception.BuildLogMessage());
        }

        public void Info(object message)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Info));
            Trace.WriteLine(message);
        }

        public void Info(object message, Exception exception)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Info));
            Trace.WriteLine(message);
            Trace.WriteLine(exception.BuildLogMessage());
        }

        public void Warn(object message)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Warn));
            Trace.WriteLine(message);
        }

        public void Warn(object message, Exception exception)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Warn));
            Trace.WriteLine(message);
            Trace.WriteLine(exception.BuildLogMessage());
        }

        public void Error(object message)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Error));
            Trace.WriteLine(message);
        }

        public void Error(object message, Exception exception)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Error));
            Trace.WriteLine(message);
            Trace.WriteLine(exception.BuildLogMessage());
        }

        public void Fatal(object message)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Fatal));
            Trace.WriteLine(message);
        }

        public void Fatal(object message, Exception exception)
        {
            Trace.WriteLine(Name);
            Trace.WriteLine(nameof(Fatal));
            Trace.WriteLine(message);
            Trace.WriteLine(exception.BuildLogMessage());
        }

        public DefaultLog(string name)
        {
            Name = name;
        }
    }
}
