using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common
{
    public class LimitServices
    {
        public IEnumerable<string>? dbs
        {
            get;
            set;
        }

        public IEnumerable<string>? websites
        {
            get;
            set;
        }
    }

    public  class LimitServicesManager
    {
        private static LimitServices _limitServices;
        public static  LimitServices LimitServices
        {
            get
            {
                //if (_limitServices == null)
                //{
                    //string configLimitServices = EosCore.Common.Settings.ConfigUtility.GetAppSettingValue("LimitServices", false);
                    //_limitServices = new LimitServices();
                    //if (!string.IsNullOrWhiteSpace(configLimitServices))
                    //{
                    //    try
                    //    {
                    //        _limitServices = Newtonsoft.Json.JsonConvert.DeserializeObject<LimitServices>(configLimitServices);
                    //    }
                    //    catch(Exception ex)
                    //    {
                    //        //如果发生了异常，则限制任何的数据库和站点的访问
                    //        _limitServices.dbs = new string[] { "" };
                    //        _limitServices.websites = new string[] { ""};
                    //        LogHelper.DefaultLogger.Error(string.Format("实例化LimitServices发生异常,configLimitServices={0}", configLimitServices), ex);
                    //    }
                    //}
                //}
                return _limitServices;
            }
            set
            {
                if (value != null)
                {
                    if (value.dbs != null)
                        _limitServices.dbs = value.dbs;
                    else
                        _limitServices.dbs = Enumerable.Empty<string>();
                    if (value.websites != null)
                        _limitServices.websites = value.websites;
                    else
                        _limitServices.websites = Enumerable.Empty<string>();
                }
                else
                {
                    _limitServices.dbs = Enumerable.Empty<string>();
                    _limitServices.websites = Enumerable.Empty<string>();
                }
            }
        }

        public static void DecideDBsLimit(string dataSource)
        {
            if (_limitServices.dbs != null && !_limitServices.dbs.Contains(dataSource))
                throw new Exception(string.Format("由于设置了数据库访问限制，当前要访问的数据库服务器地址为：{0}，未添加到可访问列表中。", dataSource));
        }

        static LimitServicesManager()
        {
            _limitServices = new LimitServices();
        }
    }
}
