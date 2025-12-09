using EosCore.Common.App;
using EosCore.Common.Caching;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;

namespace EosCore.Common.Dynamic
{
    using ObjectMember = KeyValuePair<string, object?>;
    using ObjectMembers = IEnumerable<KeyValuePair<string, object?>>;
    using ObjectMemberSet = IDictionary<string, object?>;

    public class DynamicInvoker
    {
        private InvokeCache<Type> _typeCache;// = new InvokeCache<Type>();
        private InvokeCache<MethodType> _methodInfoCache;// = new InvokeCache<MethodType>();
        private MethodType _loadTypeByFullTypeName(string assemblyQualifiedName, string methodName)
        {
            Type? type = _typeCache.Get(assemblyQualifiedName, (key) => Type.GetType(assemblyQualifiedName));
            if (type != null)
            {
                MethodType? mi = _methodInfoCache.Get($"{methodName}@{assemblyQualifiedName}", (key) => new MethodType(type.GetMethods().Where(t => t.Name == methodName).ToArray(), type));
                if (mi != null && mi.MethodsInfo.Any())
                    return mi;
                else
                    throw new MissingMethodException(string.Format(Resource.NotExistsMethod, assemblyQualifiedName, methodName));
            }
            else
                throw new TypeLoadException(string.Format(Resource.NotExsitsType, assemblyQualifiedName));
        }
        public DynamicInvoker(ICacheBuilder cache)
        {
            _typeCache = new InvokeCache<Type>(cache);
            _methodInfoCache = new InvokeCache<MethodType>(cache);
        }

        public MethodType GetMethodType(string? assemblyName, string typeName, string methodName)
        {
            var assemblyQualifiedName = $",{assemblyName}";
            if (!typeName.EndsWith(assemblyQualifiedName))
                return _loadTypeByFullTypeName($"{typeName}{assemblyQualifiedName}", methodName);
            return _loadTypeByFullTypeName(typeName, methodName);
        }

        private class ExclusiveSynchronizationContext : SynchronizationContext
        {
            private volatile bool done;
            public Exception? InnerException { get; set; }
            readonly AutoResetEvent workItemsWaiting = new AutoResetEvent(false);
            readonly System.Collections.Concurrent.ConcurrentQueue<(SendOrPostCallback Callback, object? Data)> items = new System.Collections.Concurrent.ConcurrentQueue<(SendOrPostCallback Callback, object? Data)>(); 

            public override void Send(SendOrPostCallback d, object? state)
            {
                d(state);
                //throw new NotSupportedException("We cannot send to our same thread");
            }
            public override void Post(SendOrPostCallback d, object? state)
            {
                items.Enqueue((d, state));
                workItemsWaiting.Set();
            }

            public override int Wait(IntPtr[] waitHandles, bool waitAll, int millisecondsTimeout)
            {
                return base.Wait(waitHandles, waitAll, millisecondsTimeout);
            }

            public override void OperationStarted()
            {
                base.OperationStarted();
            }
            public override void OperationCompleted()
            {
                base.OperationCompleted();
            }
            public void EndMessageLoop()
            {
                Post(_ => done = true, null);
            }
            public void BeginMessageLoop()
            {
                while (!done)
                {
                    (SendOrPostCallback Callback, object? Data) task;
                    if (items.TryDequeue(out task))
                    {
                        if (task.Callback != null)
                        {
                            task.Callback(task.Data);
                            if (InnerException != null) // the method threw an exeption
                            {
                                throw new AggregateException("AsyncInline.Run method threw an exception.", InnerException);
                            }
                        }
                    }
                    else
                    {
                        workItemsWaiting.WaitOne();
                    }
                }
            }
            public override SynchronizationContext CreateCopy()
            {
                return this;
            }
        }

        public object? DynamicRunSync(Func<dynamic> item)
        {
            var oldContext = SynchronizationContext.Current;
            var synch = new ExclusiveSynchronizationContext();
            SynchronizationContext.SetSynchronizationContext(synch);
            try
            {
                object? ret = default;
                synch.Post(async _ =>
                {
                    try
                    {
                        ret = await item();
                    }
                    catch (Exception e)
                    {
                        synch.InnerException = e;
                        //throw;
                    }
                    finally
                    {
                        synch.EndMessageLoop();
                    }
                }, null);
                synch.BeginMessageLoop();
                return ret;
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(oldContext);
            }
        }

        public static T? RunSync<T>(Func<Task<T>> item)
        {
            var oldContext = SynchronizationContext.Current;
            var synch = new ExclusiveSynchronizationContext();
            SynchronizationContext.SetSynchronizationContext(synch);
            try
            {
                T? ret = default;
                synch.Post(async _ =>
                {
                    try
                    {
                        ret = await item();
                    }
                    catch (Exception e)
                    {
                        synch.InnerException = e;
                        throw;
                    }
                    finally
                    {
                        synch.EndMessageLoop();
                    }
                }, null);
                synch.BeginMessageLoop();
                return ret;
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(oldContext);
            }
        }

        public static void RunSync(Func<Task> item)
        {
            var oldContext = SynchronizationContext.Current;
            var synch = new ExclusiveSynchronizationContext();
            SynchronizationContext.SetSynchronizationContext(synch);
            try
            {
                synch.Post(async _ =>
                {
                    try
                    {
                        await item();
                    }
                    catch (Exception e)
                    {
                        synch.InnerException = e;
                        throw;
                    }
                    finally
                    {
                        synch.EndMessageLoop();
                    }
                }, null);
                synch.BeginMessageLoop();
            }
            finally
            {
                SynchronizationContext.SetSynchronizationContext(oldContext);
            }
        }

        //private static MethodInfo _nonAsyncContextGenericTaskType;
        private static async Task<object?> _invokActionTaskMethodAsync(Func<object?> func, bool isGenericType)
        {
            var result = func();
            if (result != null)
            {
                if (isGenericType)
                {
                    return await (dynamic)result;
                }
                else
                {
                    await (Task)result;
                }
            }
            return result;
        }
        private static bool _compareTypes(IEnumerable<Type> source, IEnumerable<Type> dest)
        {
            using (var esource = source.GetEnumerator())
            {
                using (var edest = dest.GetEnumerator())
                {
                    while (esource.MoveNext())
                    {
                        if (!edest.MoveNext() || !esource.Current.IsAssignableFrom(edest.Current))
                        {
                            return false;
                        }
                    }

                    if (edest.MoveNext())
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        public object? InvokInstanceMethod(string assemblyName, string typeName, string methodName, params object[] paras)
        {
            MethodType temp = GetMethodType(assemblyName, typeName, methodName);
            if (temp != null)
            {
                Type? ctrlType = temp.Type;
                if (ctrlType != null)
                {
                    object? ctrl = Activator.CreateInstance(ctrlType);
                    var methodInfo = temp.MethodsInfo?.FirstOrDefault(m => _compareTypes(
                        m.GetParameters().Select(p => p.ParameterType),
                        paras.Select(p => p != null ? p.GetType() : typeof(object))));
                    //MethodInfo is not valid
                    //object ret = temp.MethodInfo.Invoke(ctrl, paras);
                    if (methodInfo == null)
                        throw new InvalidOperationException($"未找到匹配的方法，{methodName}");
                    if (methodInfo.ReturnType != null && typeof(Task).IsAssignableFrom(methodInfo.ReturnType))
                    {
                        //throw new SynchronizationLockException("在同步调用中无法调用异步方法！");
                        //这里使用Task.Run将任务调度到默认的SynchronizationContext上下文中去处理，避免当前同步上下文并发度不足导致死锁问题
                        //必须要在Run内部调用InvokeMember，否则创建的Task依然在当前同步上下文中
                        var hostContext = CallContext.HostContext;
                        return Task.Run(async () =>
                        {
                            CallContext.HostContext = hostContext;
                            return await _invokActionTaskMethodAsync(
                                () => methodInfo.Invoke(ctrl, paras),
                                //ctrlType.InvokeMember(methodName, BindingFlags.InvokeMethod, null, ctrl, p),
                                methodInfo.ReturnType.IsGenericType);
                        }).Result;
                    }
                    else
                    {
                        return ctrlType.InvokeMember(methodName, BindingFlags.InvokeMethod, null, ctrl, paras);
                    }
                }
            }
            return null;
        }
        public async Task<dynamic?> InvokInstanceMethodAsync(string assemblyName, string typeName, string methodName, params object[] paras)
        {
            MethodType temp = GetMethodType(assemblyName, typeName, methodName);
            if (temp != null)
            {
                Type ctrlType = temp.Type;
                object? ctrl = Activator.CreateInstance(ctrlType);

                //MethodInfo is not valid
                //object ret = temp.MethodInfo.Invoke(ctrl, paras);
                object? ret = ctrlType.InvokeMember(methodName, System.Reflection.BindingFlags.InvokeMethod, null, ctrl, paras);

                if (ret != null)
                {
                    Type taskType = ret.GetType();
                    if (typeof(Task).IsAssignableFrom(taskType))
                    {
                        Task task = (Task)ret;
                        using (task)
                        {
                            if (taskType.IsGenericType)
                            {
                                return await (dynamic)task;
                            }
                            else
                            {
                                ret = null;
                                await task;
                            }
                        }
                    }
                }
                return ret;
            }
            return null;
        }

        public static Task _continuExecutionTask(Task task, ExecutionContext ec)
        {
            return Task.Run(() => ExecutionContext.Run(ec, (state) => task.Wait(), null));
        }

        public static async Task _nonAsyncContextTask(Task task)
        {
            await task.ConfigureAwait(false);
        }
        public static async Task<TResult> _nonAsyncContextGenericTask<TResult>(Task<TResult> task)
        {
            return await task.ConfigureAwait(false);
        }

        public MethodInfo? GetMethodInfo(string? assemblyName, string typeName, string methodName)
        {
            return GetMethodType(assemblyName, typeName, methodName).MethodsInfo.FirstOrDefault();
        }
        public IEnumerable<MethodInfo> GetMethodsInfo(string? assemblyName, string typeName, string methodName)
        {
            return GetMethodType(assemblyName, typeName, methodName).MethodsInfo;
        }
        private static Dictionary<string, CallSite<Func<CallSite, object, object>>> _getMemberFuncCache = new Dictionary<string, CallSite<Func<CallSite, object, object>>>();
        private static Dictionary<string, object> _setMemberFuncCache = new Dictionary<string, object>();
        private static Dictionary<string, object> _invokeMemberFuncCache = new Dictionary<string, object>();
        private static Dictionary<string, object> _getIndexFuncCache = new Dictionary<string, object>();
        private static Dictionary<string, object> _setIndexFuncCache = new Dictionary<string, object>();

        public static dynamic InvokeCallMember(object target, string name, params object[] parameters)
        {
            Type type = target.GetType();
            string key = $"{type.AssemblyQualifiedName}.invoke_{name}_{(string.Join(",", parameters.Select(p => p == null ? typeof(object).AssemblyQualifiedName : p.GetType().AssemblyQualifiedName)))}";
            object? funcObj;
            lock (_invokeMemberFuncCache)
            {
                if (!_invokeMemberFuncCache.TryGetValue(key, out funcObj))
                {
                    Type[] paraTypes = new Type[parameters.Length + 3];
                    CSharpArgumentInfo[] arguments = new CSharpArgumentInfo[parameters.Length + 1];
                    arguments[0] = (CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null));
                    paraTypes[0] = (typeof(CallSite));
                    paraTypes[1] = (typeof(object));
                    for (var i = 0; i < parameters.Length; i++)
                    {
                        paraTypes[i + 2] = (typeof(object));
                        arguments[i + 1] = (CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null));
                    }
                    paraTypes[paraTypes.Length - 1] = (typeof(object));
                    CallSiteBinder csb = Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(
                    CSharpBinderFlags.None,
                        name,
                        Type.EmptyTypes,
                        type,
                        arguments);
                    Type? funcType = null;
                    switch (paraTypes.Length)
                    {
                        case 1:
                            funcType = typeof(Func<>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 2:
                            funcType = typeof(Func<,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 3:
                            funcType = typeof(Func<,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 4:
                            funcType = typeof(Func<,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 5:
                            funcType = typeof(Func<,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 6:
                            funcType = typeof(Func<,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 7:
                            funcType = typeof(Func<,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 8:
                            funcType = typeof(Func<,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 9:
                            funcType = typeof(Func<,,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 10:
                            funcType = typeof(Func<,,,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 11:
                            funcType = typeof(Func<,,,,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 12:
                            funcType = typeof(Func<,,,,,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 13:
                            funcType = typeof(Func<,,,,,,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 14:
                            funcType = typeof(Func<,,,,,,,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 15:
                            funcType = typeof(Func<,,,,,,,,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 16:
                            funcType = typeof(Func<,,,,,,,,,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                        case 17:
                            funcType = typeof(Func<,,,,,,,,,,,,,,,,>).MakeGenericType(paraTypes.ToArray());
                            break;
                    }
                    if (funcType == null)
                        throw new NotSupportedException("泛型类型参数过多，超过18个！");
                    funcObj = CallSite.Create(funcType, csb);
                    _invokeMemberFuncCache[key] = funcObj;
                }
            }
            dynamic func = funcObj;
            switch (parameters.Length)
            {
                case 0:
                    return func.Target(func, target);
                case 1:
                    return func.Target(func, target, parameters[0]);
                case 2:
                    return func.Target(func, target, parameters[0], parameters[1]);
                case 3:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2]);
                case 4:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3]);
                case 5:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4]);
                case 6:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4], parameters[5]);
                case 7:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4], parameters[5], parameters[6]);
                case 8:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4], parameters[5], parameters[6], parameters[7]);
                case 9:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4], parameters[5], parameters[6], parameters[7], parameters[8]);
                case 10:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4], parameters[5], parameters[6], parameters[7], parameters[8], parameters[9]);
                case 11:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4], parameters[5], parameters[6], parameters[7], parameters[8], parameters[9], parameters[10]);
                case 12:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4], parameters[5], parameters[6], parameters[7], parameters[8], parameters[9], parameters[10], parameters[11]);
                case 13:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4], parameters[5], parameters[6], parameters[7], parameters[8], parameters[9], parameters[10], parameters[11], parameters[12]);
                case 14:
                    return func.Target(func, target, parameters[0], parameters[1], parameters[2], parameters[3], parameters[4], parameters[5], parameters[6], parameters[7], parameters[8], parameters[9], parameters[10], parameters[11], parameters[12], parameters[13]);
                default:
                    throw new NotSupportedException("最多支持14个参数");
            }
        }
        public static dynamic InvokeGetMember(object target, string name)
        {
            Type type = target.GetType();
            string key = $"{type.AssemblyQualifiedName}.get_{name}";
            CallSite<Func<CallSite, object, object>>? func;
            lock (_getMemberFuncCache)
            {
                if (!_getMemberFuncCache.TryGetValue(key, out func))
                {
                    CallSiteBinder csb = Microsoft.CSharp.RuntimeBinder.Binder.GetMember(
                    CSharpBinderFlags.None,
                    name,
                    type,
                    new CSharpArgumentInfo[]
                    {
                        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
                    });
                    func = CallSite<Func<CallSite, object, object>>.Create(csb);
                    _getMemberFuncCache[key] = func;
                }
            }
            return func.Target(func, target);
        }
        public static Type? InvokeGetMemberType(object target, string name)
        {
            object? obj = InvokeGetMember(target,name);
            return obj?.GetType();
        }
        public static void InvokeSetMember<T>(object target, string name, T value)
        {
            Type type = target.GetType();
            string key = $"{type.AssemblyQualifiedName}.set_{name}_{typeof(T).AssemblyQualifiedName}";
            object? funcObj;
            lock (_setMemberFuncCache)
            {
                if (!_setMemberFuncCache.TryGetValue(key, out funcObj))
                {
                    CallSiteBinder csb = Microsoft.CSharp.RuntimeBinder.Binder.SetMember(
                    CSharpBinderFlags.None,
                    name,
                    target.GetType(),
                    new CSharpArgumentInfo[]
                    {
                        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
                    });
                    funcObj = CallSite<Func<CallSite, object, T, object>>.Create(csb);
                    _setMemberFuncCache[key] = funcObj;
                }
            }
            var func = (CallSite<Func<CallSite, object, T, object>>)funcObj;
            func.Target(func, target, value);
        }
        public static dynamic InvokeGetIndex<T>(object target, T name)
        {
            Type type = target.GetType();
            string key = string.Format("{0}.get_{1}", type.AssemblyQualifiedName, typeof(T).AssemblyQualifiedName);
            object? funcObj;
            lock (_getIndexFuncCache)
            {
                if (!_getIndexFuncCache.TryGetValue(key, out funcObj))
                {
                    CallSiteBinder csb = Microsoft.CSharp.RuntimeBinder.Binder.GetIndex(
                    CSharpBinderFlags.None,
                    type,
                    new CSharpArgumentInfo[]
                    {
                        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
                    });
                    funcObj = CallSite<Func<CallSite, object, T, object>>.Create(csb);
                    _getIndexFuncCache[key] = funcObj;
                }
            }
            var func = (CallSite<Func<CallSite, object, T, object>>)funcObj;
            return func.Target(func, target, name);
        }
        public static void InvokeSetIndex<T, K>(object target, T name, K value)
        {
            Type type = target.GetType();
            string key = $"{type.AssemblyQualifiedName}.set_{typeof(T).AssemblyQualifiedName}_{typeof(K).AssemblyQualifiedName}";
            object? funcObj;
            lock (_setIndexFuncCache)
            {
                if (!_setIndexFuncCache.TryGetValue(key, out funcObj))
                {
                    CallSiteBinder csb = Microsoft.CSharp.RuntimeBinder.Binder.SetIndex(
                    CSharpBinderFlags.None,
                    target.GetType(),
                    new CSharpArgumentInfo[]
                    {
                        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
                        CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
                    });
                    funcObj = CallSite<Func<CallSite, object, T, object>>.Create(csb);
                    _setIndexFuncCache[key] = funcObj;
                }
            }
            var func = (CallSite<Func<CallSite, object, T, K, object>>)funcObj;
            func.Target(func, target, name, value);
        }
        //public static void InvokeRemoveMember(object target, string name)
        //{
        //    var metaObjProvider = target as IDynamicMetaObjectProvider;

        //    if (null == metaObjProvider) throw new InvalidOperationException(
        //        "The supplied object must be a dynamic object " +
        //        "(i.e. it must implement IDynamicMetaObjectProvider)"
        //    );
        //    var metaObj = metaObjProvider.GetMetaObject(
        //        Expression.Constant(metaObjProvider)
        //    );
        //    metaObj.BindDeleteMember(name);
        //    var restricted = new DynamicMetaObject(
        //    result.Expression,
        //    BindingRestrictions.GetTypeRestriction(Expression, Value.GetType()).Merge(result.Restrictions),
        //    _metaForwardee.Value
        //    );
        //    DeleteMemberBinder binder;
        //    var memberNames = metaObj.GetDynamicMemberNames();

        //    return memberNames;
        //}
        private static string[] _emptyNames = new string[0];
        private static ObjectMember[] _emptyValues = new ObjectMember[0];
        private static string _getKey(dynamic item)
        {
            if (item != null)
            {
                try
                {
                    return $"{item.Key}";
                }
                catch
                {

                }
            }
            return $"{item}";
        }
        private static ObjectMember _getKeyValue(dynamic item)
        {
            if (item != null)
            {
                try
                {
                    return new ObjectMember($"{item.Key}", item.Value);
                }
                catch
                {

                }
            }
            return new ObjectMember($"{item}", null);
        }
        private static IEnumerable<string> _getKeys(System.Collections.IEnumerable list)
        {
            foreach (dynamic item in list)
                yield return _getKey(item);
        }
        private static ObjectMembers _getKeyValues(System.Collections.IEnumerable list)
        {
            foreach (dynamic item in list)
                yield return _getKeyValue(item);
        }
        private static ObjectMember _getMemberValue(object target, MemberInfo mi)
        {
            if (mi is PropertyInfo pi && pi.CanRead)
                return new ObjectMember(mi.Name, pi.GetValue(target));
            else if (mi is FieldInfo fi)
                return new ObjectMember(mi.Name, fi.GetValue(target));
            else
                return new ObjectMember(mi.Name, null);
        }
        public static ObjectMembers GetAllMembers(object target, MemberTypes memberTypes, BindingFlags bindingFlags)
        {
            if (target != null)
            {
                if (target is IDynamicMetaObjectProvider metaObjProvider)
                {
                    var metaObj = metaObjProvider.GetMetaObject(
                        Expression.Constant(metaObjProvider)
                    );

                    return metaObj.GetDynamicMemberNames().Select(n => new ObjectMember(n, InvokeGetMember(target, n)));
                }
                else if (target is ObjectMembers targetDic)
                {
                    return targetDic;
                }
                else if (target is System.Collections.IEnumerable targetList)
                {
                    return _getKeyValues(targetList);
                }
                else
                {
                    var type = target.GetType();
                    IEnumerable<MemberInfo> members = type.GetMembers(bindingFlags);
                    if (memberTypes != MemberTypes.All)
                        members = members.Where(m => m.MemberType.HasFlag(memberTypes));
                    return members.Select(m => _getMemberValue(target, m)).ToArray();
                }
            }
            return _emptyValues;
        }
        public static ObjectMember GetMember(object target, MemberTypes memberTypes, BindingFlags bindingFlags, int index = 0)
        {
            if (target != null)
            {
                if (target is IDynamicMetaObjectProvider metaObjProvider)
                {
                    var metaObj = metaObjProvider.GetMetaObject(
                        Expression.Constant(metaObjProvider)
                    );

                    var name = metaObj.GetDynamicMemberNames().Skip(index).FirstOrDefault();
                    if (name != null)
                        return new ObjectMember(name, InvokeGetMember(target, name));
                }
                else if (target is ObjectMembers targetDic)
                {
                    return targetDic.FirstOrDefault();
                }
                else if (target is System.Collections.IEnumerable targetList)
                {
                    return _getKeyValues(targetList).FirstOrDefault();
                }
                else
                {
                    var type = target.GetType();
                    IEnumerable<MemberInfo> members = type.GetMembers(bindingFlags);
                    if (memberTypes != MemberTypes.All)
                        members = members.Where(m => m.MemberType.HasFlag(memberTypes));
                    var name = members.Skip(index).FirstOrDefault();
                    if (name != null)
                        return _getMemberValue(target, name);
                }
            }
            return default;
        }
        public static ObjectMembers GetAllMembers(object target)
        {
            return GetAllMembers(target, MemberTypes.Property | MemberTypes.Field, BindingFlags.Instance | BindingFlags.Public);
        }
        public static ObjectMember GetFirstMember(object target)
        {
            return GetMember(target, MemberTypes.Property | MemberTypes.Field, BindingFlags.Instance | BindingFlags.Public);
        }
        public static IEnumerable<string> GetMemberNames(object target, MemberTypes memberTypes, BindingFlags bindingFlags)
        {
            if (target != null)
            {
                if (target is IDynamicMetaObjectProvider metaObjProvider)
                {
                    var metaObj = metaObjProvider.GetMetaObject(
                        Expression.Constant(metaObjProvider)
                    );

                    return metaObj.GetDynamicMemberNames();
                }
                else if (target is ObjectMembers targetDic)
                {
                    return targetDic.Select(d => d.Key).ToArray();
                }
                else if (target is System.Collections.IEnumerable targetList)
                {
                    return _getKeys(targetList);
                }
                else
                {
                    var type = target.GetType();
                    IEnumerable<MemberInfo> members = type.GetMembers(bindingFlags);
                    if (memberTypes != MemberTypes.All)
                        members = members.Where(m => m.MemberType.HasFlag(memberTypes));
                    return members.Select(m => m.Name).ToArray();
                }
            }
            return _emptyNames;
        }
        public static IEnumerable<string> GetMemberNames(object target)
        {
            return GetMemberNames(target, MemberTypes.Property | MemberTypes.Field, BindingFlags.Instance | BindingFlags.Public);
        }
        public static bool HasMember(object target, string name)
        {
            if (target != null)
            {
                if (target is IDynamicMetaObjectProvider metaObjProvider)
                {
                    var metaObj = metaObjProvider.GetMetaObject(
                        Expression.Constant(metaObjProvider)
                    );

                    return metaObj.GetDynamicMemberNames().Contains(name);
                }
                else if (target is ObjectMembers targetDic)
                {
                    return targetDic.Any(d => d.Key == name);
                }
                else if (target is System.Collections.IEnumerable targetList)
                {
                    return _getKeys(targetList).Any(k => k == name);
                }
                else
                {
                    var type = target.GetType();
                    return type.GetMembers().Any(m => m.Name == name);
                }
            }
            return false;
        }
    }
}
