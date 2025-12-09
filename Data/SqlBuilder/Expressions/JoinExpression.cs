using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class JoinExpression 
        : ConditionalExpression
        , IPartableExpression
    {
        public override IEnumerable<ISqlExpression> ListParts()
        {
            foreach(var item in base.ListParts())
                yield return item;
            if (Source != null) 
                yield return Source;
        }
        public int Offset { get; set; }
        public override bool IsEmpty => Source.IsNullOrEmpty();
        public override bool IsComplex => false;
        public ISqlExpression? Source
        {
            get;
            set;
        }
        public JoinType Type { get; set; }
        public JoinExpression(ISqlExpression? source, int offset, JoinType type = JoinType.Left)
            : base()
        {
            Source = source;
            Offset = offset;
            Type = type;
        }
    }
    public enum JoinType : int
    {
        /// <summary>
        /// 默认
        /// </summary>
        None = 0,
        /// <summary>
        /// 内联
        /// </summary>
        Inner = 1,
        /// <summary>
        /// 左联
        /// </summary>
        Left = 2,
        /// <summary>
        /// 右联
        /// </summary>
        Right = 3,
        /// <summary>
        /// 交叉
        /// </summary>
        Cross = 4,
        /// <summary>
        /// 全联
        /// </summary>
        Full = 5,
    }
}
