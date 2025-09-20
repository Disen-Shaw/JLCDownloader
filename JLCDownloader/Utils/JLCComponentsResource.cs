using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JLC3dDownloader.Utils
{
    public static class JLCComponentsResource
    {
        public static string Url = "https://pro.lceda.cn/api/components/searchByIds?forceOnline=1";

        public class ResponseInfo
        {
            public bool success;
            public int code;
            public List<ResultItem> result;
        }

        public class ResultItem
        {
            public string dataStr;
        }
    }
}
