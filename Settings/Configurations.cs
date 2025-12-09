using EosCore.Common.String;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.Settings
{
    public class Configurations
    {
        private object _appSettingsListLocker = new object();
        private object _connSettingsListLocker = new object();
        private ConcurrentBag<ISettings> _appSettingsList = new ConcurrentBag<ISettings>();
        private ConcurrentBag<IConnectionSettings> _connSettingsList = new ConcurrentBag<IConnectionSettings>();
        private ConcurrentDictionary<Type, IObjectSettings> _optionsList = new ConcurrentDictionary<Type, IObjectSettings>();
        /// <summary>
        /// 配置项是否存在
        /// </summary>
        /// <param name="appSettingKey"></param>
        /// <returns></returns>
        private bool _isExistConfig(string appSettingKey)
        {
            return _appSettingsList.Any(settings => settings.Exists(appSettingKey));
        }
        /// <summary>
        /// 获取配置文件中的appSettings节中的配置内容
        /// </summary>
        /// <param name="appSettingKey"></param>
        /// <returns></returns>
        private string? _getAppSettingValue(string appSettingKey)
        {
            if (_appSettingsList.Any())
            {
                StringBuilder sb = new StringBuilder();
                foreach (var settings in _appSettingsList)
                {
                    try
                    {
                        return settings.Get(appSettingKey, true, null);
                    }
                    catch (Exception e)
                    {
                        sb.AppendLine(e.Message);
                    }
                }
                throw new Exception(sb.Length > 0 ? sb.ToString() : $"未找到任何关键字为{appSettingKey}配置自定义配置项目，且未报错");
            }
            else
            {
                throw new Exception($"未注册配置源，请使用{nameof(Configurations)}.{nameof(Instance)}.{nameof(Add)}方法注册有效配置源");
            }
        }
        /// <summary>
        /// 获取配置文件中的appSettings节中的配置内容
        /// </summary>
        /// <param name="appSettingKey"></param>
        /// <param name="isThrowException"></param>
        /// <param name="defValue"></param>
        /// <returns></returns>
        private string? _getAppSettingValue(string appSettingKey, bool isThrowException, string? defValue = null)
        {
            if (_appSettingsList.Any())
            {
                if (isThrowException)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var settings in _appSettingsList)
                    {
                        try
                        {
                            return settings.Get(appSettingKey, isThrowException, defValue);
                        }
                        catch (Exception e)
                        {
                            sb.AppendLine(e.Message);
                        }
                    }
                    throw new Exception(sb.Length > 0 ? sb.ToString() : $"未找到任何关键字为{appSettingKey}配置自定义配置项目，且未报错");
                }
                else
                {
                    foreach (var settings in _appSettingsList)
                    {
                        try
                        {
                            return settings.Get(appSettingKey, isThrowException, defValue);
                        }
                        catch
                        {
                        }
                    }
                }
            }
            else if (isThrowException)
            {
                throw new Exception($"未注册配置源，请使用{nameof(Configurations)}.{nameof(Instance)}.{nameof(Add)}方法注册有效配置源");
            }
            return defValue;
        }
        private IEnumerable<string> _appSettingKeys
        {
            get
            {
                foreach (var settings in _appSettingsList)
                {
                    foreach (string key in settings.Keys)
                        yield return key;
                }
            }
        }
        private IConnectionStringSettingsCollection? _connectionStrings
        {
            get
            {
                foreach (var settings in _connSettingsList)
                {
                    if (settings.ConnectionStrings != null)
                        return settings.ConnectionStrings;
                }
                return default;
            }
        }
        private IConnectionStringSettingsCollection _doCreateConnectionStringsCollection()
        {
            foreach (var settings in _connSettingsList)
            {
                try
                {
                    return settings.CreateConnectionStringsCollection();
                }
                catch
                {
                }
            }
            throw new Exception(Resource.CreateConnectionStringSettingsCollectionFailt);
        }
        private IConnectionStringSettings _doCreateConnectionStrings()
        {
            foreach (var settings in _connSettingsList)
            {
                try
                {
                    return settings.CreateConnectionStrings();
                }
                catch
                {
                }
            }
            throw new Exception(Resource.CreateConnectionStringSettingsFailt);
        }
        private IConnectionStringSettings _doCreateConnectionStrings(string name, string properties, string? providerName)
        {
            foreach (var settings in _connSettingsList)
            {
                try
                {
                    return settings.CreateConnectionStrings(name, properties, providerName);
                }
                catch
                {
                }
            }
            throw new Exception(Resource.CreateConnectionStringSettingsFailt);
        }
        /// <summary>
        /// 注册配置源
        /// </summary>
        /// <param name="source">配置源</param>

        public bool NeedAuthentication
        {
            get
            {
                return GetAppSettingValue("NeedAuthentication", false).ToBoolean(false);
            }
        }

        //public delegate ICollection<KeyValuePair<string, object>> GetDBConfigHandler();
        //public event GetDBConfigHandler OnGetDBConfig;

        //private ICollection<KeyValuePair<string, object>> _getDBConfig()
        //{
        //    if (OnGetDBConfig != null)
        //      return OnGetDBConfig();
        //    return null;
        //}

        //private ICollection<KeyValuePair<string, object>> _getAllConfig()
        //{
        //    ICollection<KeyValuePair<string, object>> retVal = _getDBConfig();
        //    //EosCore.Common.Caching.Cache.Insert()
        //    if (retVal != null)
        //    {


        //    }
        //    return retVal;
        //}

        /// <summary>
        /// 配置项是否存在
        /// </summary>
        /// <param name="appSettingKey"></param>
        /// <returns></returns>
        public bool IsExistConfig(string appSettingKey)
        {
            return _isExistConfig(appSettingKey);
            //return !string.IsNullOrEmpty(ConfigurationManager.AppSettings[appSettingKey]);
        }
        /// <summary>
        /// 获取配置文件中的appSettings节中的配置内容
        /// </summary>
        /// <param name="appSettingKey"></param>
        /// <returns></returns>
        public string GetAppSettingValue(string appSettingKey)
        {
            return _getAppSettingValue(appSettingKey) ?? string.Empty;
        }
        /// <summary>
        /// 获取配置文件中的appSettings节中的配置内容
        /// </summary>
        /// <param name="appSettingKey"></param>
        /// <param name="isThrowException"></param>
        /// <param name="defValue"></param>
        /// <returns></returns>
        public string? GetAppSettingValue(string appSettingKey, bool isThrowException, string? defValue = null)
        {
            return _getAppSettingValue(appSettingKey, isThrowException, defValue);
            //string value = System.Configuration.ConfigurationManager.AppSettings[appSettingKey];
            //if (isThrowException && value == null)
            //    throw new System.Exception(string.Format("请在Web.Config或App.Config中的AppSettings段下配置Key={0}的节点。", appSettingKey));
            //if (value == null)
            //    value = defValue;
            //return value;
        }
        public IEnumerable<string> AppSettingKeys
        {
            get
            {
                return Instance._appSettingKeys;
                //foreach (string key in System.Configuration.ConfigurationManager.AppSettings.Keys)
                //    yield return key;
            }
        }
        public static Configurations Instance
        {
            get;
        } = new Configurations();
        public IConnectionStringSettingsCollection? ConnectionStrings
        {
            get
            {
                return Instance._connectionStrings;
            }
        }
        public IConnectionStringSettingsCollection CreateConnectionStringsCollection()
        {
            return _doCreateConnectionStringsCollection();
        }
        public IConnectionStringSettings CreateConnectionStrings()
        {
            return _doCreateConnectionStrings();
        }
        public IConnectionStringSettings CreateConnectionStrings(string name, string properties, string? providerName)
        {
            return _doCreateConnectionStrings(name, properties, providerName);
        }
        public void Add(ISettings source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            lock (_appSettingsListLocker)
            {
                if (!_appSettingsList.Any(settings => settings == source))
                    _appSettingsList.Add(source);
            }
        }
        public void Add(IConnectionSettings source)
        {
            if (source == null)
                throw new ArgumentNullException(nameof(source));
            lock (_connSettingsListLocker)
            {
                if (!_connSettingsList.Any(settings => settings == source))
                    _connSettingsList.Add(source);
            }
        }
        public void Set<T>(IObjectSettings<T> source)
            where T : class
        {
            _optionsList.AddOrUpdate(typeof(T), source, (type, dest) => source);
        }
        public IObjectSettings<T>? Get<T>()
            where T : class
        {
            if (_optionsList.TryGetValue(typeof(T), out var obj))
                return (IObjectSettings<T>)obj;
            return default;
        }
        public bool TryGet<T>([NotNullWhen(true)] out IObjectSettings<T>? ret)
            where T : class
        {
            if (_optionsList.TryGetValue(typeof(T), out var obj))
            {
                ret = (IObjectSettings<T>)obj;
                return true;
            }
            ret = default;
            return false;
        }
        private Configurations()
        {
            _connSettingsList.Add(new ConnectionSettings());
        }
    }
}
