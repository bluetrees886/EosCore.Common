using EosCore.Common.Data.Linq.Expressions;
using EosCore.Common.Data.Linq.Visitors;
using EosCore.Common.Data.Mapping;
using EosCore.Common.Data.SqlBuilder.Expressions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EosCore.Common.Data.Linq
{
    internal class SqlExpressionVisitor : ExpressionVisitor
    {
        private static bool _isNullable(Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
        private static bool _hasAndNotNullable(Type? type) => type != null && !_isNullable(type);
        private MethodVisitor _methodVisitor;
        private IExpressionTypeVisitor _expressionTypeVisitor;
        private IDataMapping _mapping;
        private Stack<LinqSqlExpression> _sqlStack;
        private StringBuilder _traceContext;
        private void _push(object linq, ISqlExpression sqlExpression)
        {
            _sqlStack.Push(LinqSqlExpression.New(linq, sqlExpression));
        }
        private ISqlExpression _pop()
        {
            return _sqlStack.Pop().GetInner();
        }
        private LinqSqlExpression _popExp()
        {
            return _sqlStack.Pop();
        }
        private void _pushExp(LinqSqlExpression exp)
        {
            _sqlStack.Push(exp);
        }
        private void _trace(string message)
        {
            _traceContext.AppendLine(message);
        }
        public SqlExpressionVisitor(IDataMapping mapping) : base()
        {
            _sqlStack = new Stack<LinqSqlExpression>();
            _mapping = mapping;
            _traceContext = new StringBuilder();
            _methodVisitor = new MethodVisitor(); //new QueryableMethodVisitor();
            _expressionTypeVisitor = new ExpressionTypeVisitor();
        }
        protected virtual ISqlExpression named(string? name, ISqlExpression expression)
        {
            if (expression is ISqlNamedExpression namedExpression)
            {
                namedExpression.Name = name;
                return namedExpression;
            }
            return SqlExpression.Named(name, expression);
        }
        protected virtual IEnumerable<object> getList(IEnumerable list)
        {
            foreach (var item in list)
            {
                yield return item;
            }
        }
        protected virtual IEnumerable<ISqlExpression> getVisitedItems(IEnumerable items)
        {
            foreach (var _ in items)
            {
                yield return _pop();
            }
        }
        protected virtual ISqlExpression[] getVisitedReverseArray(IEnumerable items)
        {
            return getVisitedItems(items).Reverse().ToArray();
        }

        protected virtual void buildValue(Expression node, object? value)
        {
            if (value == null)
            {
                _push(node, SqlExpression.Const(value));
            }
            else
            {
                buildTypeValue(node, value.GetType(), value);
            }
        }
        protected virtual void buildTypeValue(Expression node, Type type, object? value)
        {
            if (value is Expression expression)
            {
                Visit(expression);
            }
            //table souce is Constant
            else if (value is Queryable queryable && 
                queryable.Expression.NodeType == ExpressionType.Constant)
            {
                if(queryable.Sql!=null)
                    _push(node, new TableSourceEntityExpression(queryable.Sql, queryable));
                else
                    _push(node, new TableSourceEntityExpression(SqlExpression.TableSource(queryable.FullDataName, queryable.Hints), queryable));
            }
            else if (value is IQueryable qNode)
            {
                if (qNode.TryBuild(out var sql))
                {
                    _push(node, sql);
                }
                else
                {
                    buildValue(node, qNode.Provider.Execute(qNode.Expression));
                }
            }
            else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Queryable<>))
            {
                var entityMapping = _mapping.GetEntity(type.GenericTypeArguments[0]);
                _push(node, new TableSourceEntityExpression(SqlExpression.TableSource(entityMapping.FullDataName), entityMapping));
            }
            else if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IQueryable<>))
            {
                var entityMapping = _mapping.GetEntity(type.GenericTypeArguments[0]);
                _push(node, new TableSourceEntityExpression(SqlExpression.TableSource(entityMapping.FullDataName), entityMapping));
            }
            else if (type.IsValueType || type == typeof(string))
            {
                _push(node, SqlExpression.Const(value));
            }
            else if (value is IEnumerable list)
            {
                _push(node, SqlExpression.Sets(getList(list).ToArray()));
            }
            else
            {
                //var vType = value?.GetType();
                _push(node, SqlExpression.Const(value));
            }
        }
        protected virtual ISqlExpression memberAssign(string? name, Expression expression, ISqlExpression sqlExpression)
        {
            return named(name, sqlExpression);
        }
        protected virtual IEnumerable<ISqlExpression> memberListAssign(NewExpression node, ISqlExpression[] args)
        {
            for (var i = 0; i < args.Length; i++)
            {
                yield return memberAssign(node.Members![i].Name, node.Arguments[i], args[i]);
            }
        }
        protected virtual ISqlExpression identifier(MemberExpression node, ISqlExpression parent, string name)
        {
            return new MemberIdentifierExpression(node, parent, name, ConstraintDirection.Source);
        }
        protected virtual ISqlExpression identifier(System.Linq.Expressions.ParameterExpression node, string? name)
        {
            return new ParameterIdentifierExpression(node, name, ConstraintDirection.Source);
        }
        #region protected overrides
        protected override Expression VisitBinary(System.Linq.Expressions.BinaryExpression node)
        {
            var ret = base.VisitBinary(node);
            var right = _pop();
            var left = _pop();
            _push(node, _expressionTypeVisitor.Visit(node, node.NodeType, left, right));
            return ret;
        }
        protected virtual object? getMember(object? instance, MemberInfo memberInfo)
        {
            if (memberInfo.MemberType == MemberTypes.Property)
            {
                var propertyInfo = (PropertyInfo)memberInfo;
                if (propertyInfo.CanRead )
                {
                    var getMethod = propertyInfo.GetMethod;
                    if (instance != null || (getMethod != null && getMethod.IsStatic))
                        return propertyInfo.GetValue(instance);
                }
            }
            else if (memberInfo.MemberType == MemberTypes.Field)
            {
                var fieldInfo = (FieldInfo)memberInfo;
                if (instance != null || fieldInfo.IsStatic)
                    return fieldInfo.GetValue(instance);
            }
            return default;
        }
        protected virtual Type? getMemberResultType(MemberInfo memberInfo)
        {
            if (memberInfo.MemberType == MemberTypes.Property)
            {
                return ((PropertyInfo)memberInfo).PropertyType;
            }
            else if (memberInfo.MemberType == MemberTypes.Field)
            {
                return ((FieldInfo)memberInfo).FieldType;
            }
            return default;
        }
        protected virtual bool tryGetMember(MemberExpression node, out object? value)
        {
            if (node.Expression is ConstantExpression constNode)
            {
                value = getMember(constNode.Value, node.Member);
                return true;
            }
            else if (node.Expression is MemberExpression memberNode)
            {
                if (tryGetMember(memberNode, out value))
                {
                    value = getMember(value, node.Member);
                    return true;
                }
            }
            value = default;
            return false;
        }
        protected override Expression VisitMember(MemberExpression node)
        {
            //这里用栈处理多级成员，例如L1.L2.L3，仅保留最末级的属性名，默认的Visit次序是L1.L2.L3=>L1.L2
            var ret = base.VisitMember(node);
            if (node.Expression != null)
            {
                var parentExp = _popExp();
                var parent = parentExp.GetInner();
                if (parent is ConstExpression constExp)
                {
                    var value = getMember(constExp.Value, node.Member);
                    buildValue(node, value);
                }
                //if (tryGetMember(node, out object? value))
                //{
                //    buildValue(node, value);
                //}
                //类型为空或者为nullable的成员不需要构造Expression，nullable会访问Value属性，这个属性忽略即可
                else if (node.Member.DeclaringType != null)
                {
                    if (_isNullable(node.Member.DeclaringType))
                    {
                        _pushExp(parentExp);
                    }
                    else
                    {
                        var entity = _mapping.GetEntity(node.Member.DeclaringType);
                        _push(node, identifier(node, parent, entity.GetColumn(node.Member.Name).DataName));
                    }
                }
                else
                {
                    _push(node, SqlExpression.Empty);
                    //_sqlExpression.Push(SqlExpression.Identifier(node.Member.Name));
                }
            }
            else
            {
                var value = getMember(null, node.Member);
                buildValue(node, value);
            }
            return ret;
        }
        protected override Expression VisitConstant(ConstantExpression node)
        {
            var ret = base.VisitConstant(node);
            buildTypeValue(node, node.Type, node.Value);
            return ret;
        }
        protected override MemberBinding VisitMemberBinding(MemberBinding node)
        {
            var ret = base.VisitMemberBinding(node);
            return ret;
        }
        protected override MemberAssignment VisitMemberAssignment(MemberAssignment node)
        {
            var ret = base.VisitMemberAssignment(node);
            var bindingExp = _pop();
            _push(node, memberAssign(node.Member.Name, node.Expression, bindingExp));
            return ret;
        }
        protected override MemberMemberBinding VisitMemberMemberBinding(MemberMemberBinding node)
        {
            var ret = base.VisitMemberMemberBinding(node);
            var args = getVisitedReverseArray(node.Bindings);
            _push(node, named(node.Member.Name, SqlExpression.Collect(args)));
            return ret;
        }
        protected override MemberListBinding VisitMemberListBinding(MemberListBinding node)
        {
            return base.VisitMemberListBinding(node);
        }
        protected override Expression VisitNew(NewExpression node)
        {
            if (node.Arguments.Any() && node.Members == null)
                throw new NotSupportedException($"New expression need to infer member.");
            var ret = base.VisitNew(node);
            var args = getVisitedReverseArray(node.Arguments);
            _push(node, SqlExpression.Collect(memberListAssign(node, args).ToArray()));
            return ret;
        }
        protected override Expression VisitMemberInit(MemberInitExpression node)
        {
            var ret = base.VisitMemberInit(node);
            var args = getVisitedReverseArray(node.Bindings);
            var para = _pop();

            if (para is IEnumerable<ISqlExpression> list)
            {
                _push(node, SqlExpression.Collect(list.Concat(args).ToArray()));
            }
            else
            {
                _push(node, SqlExpression.Collect(args.Prepend(para).ToArray()));
            }
            return ret;
        }
        protected override Expression VisitBlock(System.Linq.Expressions.BlockExpression node)
        {
            var ret = base.VisitBlock(node);
            _push(node, SqlExpression.Collect(getVisitedReverseArray(node.Expressions)));
            return ret;
        }
        protected override Expression VisitTypeBinary(TypeBinaryExpression node)
        {
            return base.VisitTypeBinary(node);
        }
        protected override Expression VisitListInit(ListInitExpression node)
        {
            return base.VisitListInit(node);
        }
        protected override Expression VisitLambda<T>(Expression<T> node)
        {
            var ret = base.VisitLambda(node);
            var _ = getVisitedReverseArray(node.Parameters);
            return ret;
        }
        protected override Expression VisitInvocation(InvocationExpression node)
        {
            return base.VisitInvocation(node);
        }
        protected override ElementInit VisitElementInit(ElementInit node)
        {
            return base.VisitElementInit(node);
        }
        protected override Expression VisitUnary(UnaryExpression node)
        {
            var ret = base.VisitUnary(node);
            _push(node, _expressionTypeVisitor.Visit(node, node.NodeType, _pop()));
            return ret;
        }
        protected override Expression VisitNewArray(NewArrayExpression node)
        {
            return base.VisitNewArray(node);
        }
        protected override Expression VisitConditional(System.Linq.Expressions.ConditionalExpression node)
        {
            return base.VisitConditional(node);
        }
        protected override Expression VisitExtension(Expression node)
        {
            return base.VisitExtension(node);
        }
        protected override Expression VisitParameter(System.Linq.Expressions.ParameterExpression node)
        {
            var ret = base.VisitParameter(node);
            _push(node, identifier(node, node.Name));
            return ret;
        }
        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            var ret = base.VisitMethodCall(node);
            var args = node.Object == null ?
                getVisitedReverseArray(node.Arguments) :
                getVisitedReverseArray(node.Arguments.Prepend(node.Object));
            ISqlExpression expression = _methodVisitor.Call(node, args);
            _push(node, expression);
            return ret;
        }
        protected override CatchBlock VisitCatchBlock(CatchBlock node)
        {
            return base.VisitCatchBlock(node);
        }
        protected override Expression VisitDebugInfo(DebugInfoExpression node)
        {
            return base.VisitDebugInfo(node);
        }
        protected override Expression VisitDefault(DefaultExpression node)
        {
            return base.VisitDefault(node);
        }
        protected override Expression VisitDynamic(DynamicExpression node)
        {
            return base.VisitDynamic(node);
        }
        protected override Expression VisitGoto(GotoExpression node)
        {
            return base.VisitGoto(node);
        }
        protected override Expression VisitIndex(IndexExpression node)
        {
            return base.VisitIndex(node);
        }
        protected override Expression VisitLabel(LabelExpression node)
        {
            return base.VisitLabel(node);
        }
        [return: NotNullIfNotNull("node")]
        protected override LabelTarget? VisitLabelTarget(LabelTarget? node)
        {
            return base.VisitLabelTarget(node);
        }
        protected override Expression VisitLoop(LoopExpression node)
        {
            return base.VisitLoop(node);
        }
        protected override Expression VisitRuntimeVariables(RuntimeVariablesExpression node)
        {
            return base.VisitRuntimeVariables(node);
        }
        protected override Expression VisitSwitch(SwitchExpression node)
        {
            return base.VisitSwitch(node);
        }
        protected override SwitchCase VisitSwitchCase(SwitchCase node)
        {
            return base.VisitSwitchCase(node);
        }
        protected override Expression VisitTry(TryExpression node)
        {
            return base.VisitTry(node);
        }
        [return: NotNullIfNotNull("node")]
        public override Expression? Visit(Expression? node)
        {
            if (node != null)
                _trace($"{node.NodeType}:{node}");
            else
                _trace($"NULL");

            return base.Visit(node);
        }
        #endregion

        public ISqlExpression BuildSql()
        {
            return _methodVisitor.Concretize(_pop());
        }
    }
}
