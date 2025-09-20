using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JLC3dDownloader.Utils
{
    /// <summary>
    /// Product 相关信息和资源
    /// </summary>
    public static class JLCProductResource
    {
        /// <summary>
        /// 请求产品信息的 URL
        /// </summary>
        public static string Url = "https://pro.lceda.cn/api/eda/product/search";

        /// <summary>
        /// 请求反馈信息
        /// </summary>
        public class ResponseInfo
        {
            public int code;
            public string msg;
            public bool ok;
            public bool success;
            public Result result;
        }

        /// <summary>
        /// 请求结果信息
        /// </summary>
        public class Result
        {
            public int total;
            public List<ProductListItem> productList;
        }

        /// <summary>
        /// productList 成员
        /// </summary>
        public class ProductListItem
        {
            public string hasDevice;
        }
    }
}
