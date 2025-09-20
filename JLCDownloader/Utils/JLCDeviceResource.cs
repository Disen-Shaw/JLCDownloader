using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JLC3dDownloader.Utils
{
    /// <summary>
    /// 元器件信息相关资源
    /// </summary>
    public static class JLCDeviceResource
    {
        /// <summary>
        /// 请求目标 URL
        /// </summary>
        public static string Url = "https://pro.lceda.cn/api/devices/searchByIds";

        /// <summary>
        /// 元件请求反馈信息
        /// </summary>
        public class ResponseInfo
        {
            public bool success;
            public int code;
            public List<ResultItem> result;
        }

        public class ResultItem
        {
            public Attributes attributes;
        }

        public class Attributes
        {
            [JsonProperty("3D Model")]
            public string Model;
        }
    }
}
