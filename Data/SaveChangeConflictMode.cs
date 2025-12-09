using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data
{
    public enum SaveChangeConflictMode
    {
        //
        // 摘要:
        //     指定当检测到第一个并发冲突错误时，应立即停止对更新数据库的尝试。
        FailOnFirstConflict = 0,
        //
        // 摘要:
        //     指定应尝试对数据库的所有更新，并且应在该过程结束时累积和返回并发冲突。
        ContinueOnConflict = 1
    }
}
