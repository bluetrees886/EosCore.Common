using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace EosCore.Common.Data.SqlBuilder.Expressions
{
    public class SqlExpression : ISqlExpression
    {
        public virtual bool IsEmpty
        {
            get;
            protected set;
        } = false;
        public virtual bool IsComplex => false;
        public static readonly string[] SqlSqlOperatorNames = new []
        {
            "",
            "JOIN",
            "LEFT JOIN",
            "RIGHT JOIN",
            "FULL JOIN",
            "CROSS JOIN",
            "AND",
            "OR",
            "=",
            ">",
            "<",
            ">=",
            "<=",
            "IN",
            "LIKE",
            "<>",
            "NOT IN",
            "NOT LIKE",
            "IS",
            "IS NOT",
            "=",
            "+",
            "-",
            "*",
            "/",
            "%",
            "^",
            "-",
            "NOT",
            "LOWER",
            "UPPER",
            "COUNT",
            "MIN",
            "MAX",
            "SUM",
            "AVG",
        };
        public static SqlExpression Empty { get; private set; } = new SqlExpression() { IsEmpty = true };
        public static string GetOperatorName(SqlOperator op)
        {
            int iop = (int)op;
            if (iop < SqlSqlOperatorNames.Length)
                return SqlSqlOperatorNames[iop];
            return string.Empty;
        }
        public static string GetOperatorPrefix(SqlOperator op)
        {
            //if (op == SqlOperator.In ||
            //    op == SqlOperator.NotIn)
            //    return "(";
            return string.Empty;
        }
        public static string GetOperatorSuffix(SqlOperator op)
        {
            //if (op == SqlOperator.In ||
            //    op == SqlOperator.NotIn)
            //    return ")";
            return string.Empty;
        }
        public static string GetFullDbName(string dbSchema, string dbObjectName)
        {
            if (string.IsNullOrEmpty(dbSchema))
            {
                return dbObjectName;
            }
            else
            {
                return $"{dbSchema}.{dbObjectName}";
            }
        }

        public override string? ToString()
        {
            var context = new SqlBuilderContext(true);
            SqlBuilderFactories.Instance.Default.BuildSql(this, context);
            return string.Join("\r", context.GetSqlList(TextDbProviderFactory.Instance).Select(sql => sql.Sql));
        }
        public static ConstExpression Const(object? value, bool isDirect = false)
        {
            return new ConstExpression(value, isDirect);
        }
        public static HavingFilter HavingFilter()
        {
            return new HavingFilter();
        }
        public static ParameterExpression Parameter(string name)
        {
            return new ParameterExpression(name);
        }
        public static TableSourceExpression TableSource(IdentifierExpression source, params string[] hints)
        {
            return new TableSourceExpression(source).Hint(hints);
        }
        public static TableSourceExpression TableSource(string name, params string[] hints)
        {
            return new TableSourceExpression(name).Hint(hints);
        }
        public static TableSourceExpression DirectTableSource(string name, params string[] hints)
        {
            return new TableSourceExpression(name, true).Hint(hints);
        }
        public static NamedExpression NamedIdentifier(string identifier, ConstraintDirection direction = ConstraintDirection.Source, string? name = default, int? offset = default, bool isDirect = false)
        {
            return Named(name, new IdentifierExpression(identifier, direction, offset));
        }
        public static IdentifierExpression Identifier(string identifier,  ConstraintDirection direction = ConstraintDirection.Source, int? offset = default, bool isDirect = false)
        {
            return new IdentifierExpression(identifier, direction, offset);
        }
        public static IdentifierExpression EmptyIdentifier(string identifier, ConstraintDirection direction = ConstraintDirection.Source, int? offset = default)
        {
            return new IdentifierExpression(identifier, direction, offset, true, true);
        }
        public static NamedExpression Named(object? value)
        {
            return Named(string.Empty, value);
        }
        public static NamedExpression Named(string name, object? value)
        {
            return Named(name, Const(value));
        }
        public static NamedExpression Named<T>(T value)
            where T : ISqlExpression
        {
            return Named(default, value);
        }
        public static NamedExpression Named<T>(string? name, T value)
            where T : ISqlExpression
        {
            return new NamedExpression<T>(name, value);
        }
        public static BinaryExpression Quote(ISqlExpression left)
        {
            return new BinaryExpression(left, null, SqlOperator.None);
        }
        public static BinaryExpression Operate(SqlOperator sqlOperator, ISqlExpression left, ISqlExpression right)
        {
            return new BinaryExpression(left, right, sqlOperator);
        }
        public static BinaryExpression Operate(string sqlOperator, ISqlExpression left, ISqlExpression right, string? sqlOperatorPrefix = default, string? sqlOperatorSuffix = default)
        {
            return new BinaryExpression(left, right, sqlOperator, sqlOperatorPrefix, sqlOperatorSuffix);
        }
        public static BinaryExpression Operate(SqlOperator sqlOperator, string left, object? right)
        {
            if (right is ISqlExpression sright)
                return Operate(sqlOperator, Identifier(left), sright);
            else
                return Operate(sqlOperator, Identifier(left), Const(right));
        }
        public static BinaryExpression Operate(string sqlOperator, string left, object? right, string? sqlOperatorPrefix = default, string? sqlOperatorSuffix = default)
        {
            if (right is ISqlExpression sright)
                return Operate(sqlOperator, Identifier(left), sright, sqlOperatorPrefix, sqlOperatorSuffix);
            else
                return Operate(sqlOperator, Identifier(left), Const(right), sqlOperatorPrefix, sqlOperatorSuffix);
        }
        public static SetsExpression Sets(params object?[] items)
        {
            return new SetsExpression(items.Select(r => Const(r)).ToArray());
        }
        public static SetsExpression Sets<T>(params T?[] items)
        {
            return new SetsExpression(items.Select(r => Const(r)).ToArray());
        }
        public static BinaryExpression In(ISqlExpression left, ISqlExpression right)
        {
            return Operate(SqlOperator.In, left, right);
        }
        public static BinaryExpression In(string left, ISqlExpression right)
        {
            return Operate(SqlOperator.In, Identifier(left), right);
        }
        public static BinaryExpression In(string left, params object?[] right)
        {
            return Operate(SqlOperator.In, Identifier(left), Sets(right));
        }
        public static BinaryExpression In<T>(string left, params T[] right)
        {
            return Operate(SqlOperator.In, Identifier(left), Sets(right));
        }
        public static BinaryExpression NotIn(string left, params object?[] right)
        {
            return Operate(SqlOperator.NotIn, Identifier(left), Sets(right));
        }
        public static BinaryExpression NotIn<T>(string left, params T[] right)
        {
            return Operate(SqlOperator.NotIn, Identifier(left), Sets(right));
        }
        public static BinaryExpression IsNull(string left)
        {
            return Operate(SqlOperator.Is, Identifier(left), SysIdentifierExpression.Null);
        }
        public static BinaryExpression IsNotNull(string left)
        {
            return Operate(SqlOperator.NotIs, Identifier(left), SysIdentifierExpression.Null);
        }

        public static DeclareExpression Declare(string name, string dbType, object? value)
        {
            return new DeclareExpression(name, dbType, Const(value));
        }
        public static DeclareExpression Declare(string name, string dbType, ISqlExpression? value)
        {
            return new DeclareExpression(name, dbType, value);
        }
        public static UserQueryExpression Query(string sql, params object?[] value)
        {
            return new UserQueryExpression(sql, value);
        }
        public static SelectStatement Statement(SelectExpression source)
        {
            return new SelectStatement(source);
        }
        public static SelectExpression SelectVariable(params (string Variable, string? Alias)[] fields)
        {
            return new SelectExpression(null, null, fields.Select(f => NamedIdentifier(f.Variable, ConstraintDirection.None, f.Alias)).ToArray());
        }
        public static SelectExpression SelectConst(params (string Name, object? Value)[] fields)
        {
            return new SelectExpression(null, null, fields.Select(f => Named(f.Name, f.Value)).ToArray());
        }
        public static SelectExpression Select(string name, params string[] fields)
        {
            return new SelectExpression(TableSource(name), null, fields.Select(f => NamedIdentifier(f)).ToArray());
        }
        public static SelectExpression Select(ISqlExpression source, params ISqlExpression[] fields)
        {
            return new SelectExpression(source, null, fields);
        }
        public static SelectExpression Select(ISqlExpression source)
        {
            return new SelectExpression(source, null);
        }
        public static SelectExpression Select(ISqlExpression source, params string[] fields)
        {
            return new SelectExpression(source, null, fields.Select(f => NamedIdentifier(f)).ToArray());
        }
        public static SelectExpression SelectWithOffset(string name, params (string Name, int Offset)[] fields)
        {
            return new SelectExpression(TableSource(name), null, fields.Select(f => NamedIdentifier(f.Name, offset: f.Offset)).ToArray());
        }
        public static SelectExpression SelectWithOffset(ISqlExpression source, params (string Name, int Offset)[] fields)
        {
            return new SelectExpression(source, null, fields.Select(f => NamedIdentifier(f.Name, offset: f.Offset)).ToArray());
        }
        public static SelectExpression SelectNamed(ISqlExpression source, params NamedExpression[] fields)
        {
            return new SelectExpression(source, null, fields);
        }
        public static SelectExpression SelectNamed(string name, params NamedExpression[] fields)
        {
            return new SelectExpression(TableSource(name), null, fields);
        }
        public static SelectExpression SelectWith(string name, params string[] hints)
        {
            return new SelectExpression(TableSource(name, hints));
        }
        public static SelectExpression SelectInto(string name, string into, params string[] fields)
        {
            return new SelectExpression(TableSource(name), Identifier(into), fields.Select(f => NamedIdentifier(f)).ToArray());
        }
        public static SelectExpression SelectInto(ISqlExpression? source, IdentifierExpression? into, params ISqlExpression[] fields)
        {
            return new SelectExpression(source, into, fields);
        }
        public static MergeExpression Merge(TableSourceExpression target, SelectStatement source)
        {
            return new MergeExpression(target, source);
        }
        public static MergeExpression Merge(string target, SelectStatement source, params string[] hints)
        {
            return Merge(TableSource(target, hints), source);
        }
        public static InsertExpression Insert()
        {
            return new InsertExpression(default);
        }
        public static InsertExpression Insert(TableSourceExpression target)
        {
            return new InsertExpression(target);
        }
        public static InsertExpression Insert(string target, params string[] hints)
        {
            return Insert(TableSource(target, hints));
        }
        public static DeleteExpression Delete()
        {
            return new DeleteExpression(default);
        }
        public static DeleteExpression Delete(TableSourceExpression target)
        {
            return new DeleteExpression(target);
        }
        public static DeleteExpression Delete(string target, params string[] hints)
        {
            return Delete(TableSource(target, hints));
        }
        public static UpdateExpression Update()
        {
            return new UpdateExpression(default);
        }
        public static UpdateExpression Update(TableSourceExpression target)
        {
            return new UpdateExpression(target);
        }
        public static UpdateExpression Update(string target, params string[] hints)
        {
            return Update(TableSource(target, hints));
        }
        public static FuncExpression Func(string name, params ISqlExpression[] paras)
        {
            return new FuncExpression(name, paras);
        }
        public static FuncExpression Func(SqlOperator oper, params ISqlExpression[] paras)
        {
            return new FuncExpression(GetOperatorName(oper), paras);
        }
        public static BlockExpression Block(params ISqlExpression[] expressions)
        {
            return new BlockExpression(expressions);
        }
        public static EnumerableExpression Collect(params ISqlExpression[] expressions)
        {
            return new EnumerableExpression(expressions);
        }
        public static OutputExpression Output()
        {
            return new OutputExpression();
        }
        public static UnionExpression Union(UnionType type = UnionType.Default, params ISqlExpression[] expressions)
        {
            return new UnionExpression(type, expressions);
        }
        public static JoinExpression Join(ISqlExpression source, int offset, JoinType type = JoinType.Left)
        {
            return new JoinExpression(source, offset, type);
        }
        public static GroupJoinExpression JoinGroup(ISqlExpression source)
        {
            return new GroupJoinExpression(source);
        }
        public static OrderByExpression Order()
        {
            return new OrderByExpression();
        }
        public static GroupByExpression Group()
        {
            return new GroupByExpression();
        }
        public static GroupByExpression Group(params BinaryExpression[] conditions)
        {
            var exp = new GroupByExpression()
            {
                Having = new HavingFilter()
            };
            foreach (var condition in conditions)
                exp.Having.AddCondition(condition);
            return exp;
        }
        public static OrderItemExpression OrderItem(ISqlExpression? item, OrderType type = OrderType.Asc)
        {
            return new OrderItemExpression()
            {
                Item = item,
                Type = type
            };
        }
        public static OrderItemExpression OrderItem(string item, OrderType type = OrderType.Asc)
        {
            return new OrderItemExpression()
            {
                Item = Identifier(item),
                Type = type
            };
        }
        public static CastExpression Cast(ISqlExpression expression, string type)
        {
            return new CastExpression()
            {
                Expression = expression,
                Type = type
            };
        }
        protected internal SqlExpression()
        {
        }
    }
}
