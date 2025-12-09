using EosCore.Common.Data.Linq.Expressions;
using EosCore.Common.Data.SqlBuilder.Expressions;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Data.Linq.Visitors
{
    internal class MethodVisitor : BaseMethodVisitor
    {
        private IMethodVisitor _defaultVisitor;
        private Dictionary<Type, IMethodVisitor> _typeVisitor;
        public MethodVisitor()
        {
            _typeVisitor = new Dictionary<Type, IMethodVisitor>();
            _typeVisitor[typeof(System.Linq.Queryable)] = new QueryableMethodVisitor();
            _typeVisitor[typeof(string)] = new StringMethodVisitor();
            _typeVisitor[typeof(Enumerable)] = new EnumerableMethodVisitor();
            _defaultVisitor = new ObjectMethodVisitor();
        }
        public virtual ISqlExpression Call(MethodCallExpression node, params ISqlExpression[] args)
        {
            if (node.Method.DeclaringType != null)
            {
                if (_typeVisitor.TryGetValue(node.Method.DeclaringType, out IMethodVisitor? visitor))
                    return visitor.Call(node, args)!;
            }
            return _defaultVisitor.Call(node, args)!;
        }
        public virtual ISqlExpression Concretize(ISqlExpression expression)
        {
            return concretizeGroupJoin(expression);
        }
    }
}
