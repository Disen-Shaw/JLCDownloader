using Flurl.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JLC3dDownloader.Utils
{
    /// <summary>
    /// 嘉立创响应信息资源
    /// </summary>
    public static class JLCRequest
    {

        #region 类型定义

        /// <summary>
        /// 3D元件信息
        /// </summary>
        public class Module3DInfo
        {
            public string model;
            public string type;
            public string src;
            public string unit;
        }

        #endregion @类型定义

        #region 静态成员

        /// <summary>
        /// 网络地址补全认证
        /// </summary>
        private static string _path = "0819f05c4eef4c71ace90d822a990e87";
        private static JsonSerializerSettings _jsonSettings = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Include };
        #endregion @静态成员

        public static Action<string> MessageCallback;

        #region 静态方法
        public static async void Request(string objectCode, string savePath, string fileName)
        {
            try
            {
                // 查询并获取元件信息
                var productResp = await JLCProductResource.Url.PostMultipartAsync(mp => mp
                    .AddString("keyword", objectCode)
                    .AddString("needAggs", "true")
                    .AddString("url", "/ api / eda / product / list")
                    .AddString("currPage", "1")
                    .AddString("pageSize", "10")
                ).ReceiveString();
                var productObj = JsonConvert.DeserializeObject<JLCProductResource.ResponseInfo>(productResp, _jsonSettings);
                string hasDevice = productObj?.result?.productList?.FirstOrDefault()?.hasDevice;

                // 查询并获取 3D Model 信息
                var deviceResp = await JLCDeviceResource.Url.PostMultipartAsync(mp => mp
                    .AddString(" uuids[]", hasDevice)
                    .AddString("path", _path)
                ).ReceiveString();
                var deviceObj = JsonConvert.DeserializeObject<JLCDeviceResource.ResponseInfo>(deviceResp, _jsonSettings);
                string model = deviceObj?.result?.FirstOrDefault()?.attributes?.Model;

                // 检索 3D Model 的 dataStr
                var componentsResp = await JLCComponentsResource.Url.PostMultipartAsync(mp => mp
                    .AddString(" uuids[]", model)
                    .AddString("dataStr", "yes")
                    .AddString("path", _path)
                ).ReceiveString();
                var componentsObj = JsonConvert.DeserializeObject<JLCComponentsResource.ResponseInfo>(componentsResp, _jsonSettings);
                string dataStr = componentsObj?.result?.FirstOrDefault()?.dataStr;

                var modelInfo = JsonConvert.DeserializeObject<Module3DInfo>(dataStr, _jsonSettings);
                string downloadUrl = $"https://modules.lceda.cn/qAxj6KHrDKw4blvCG8QJPs7Y/{modelInfo.model}";
                string downloadData = await downloadUrl.GetStringAsync();
                // 保存文件
                File.WriteAllText($@"{savePath}\{fileName}.step", downloadData);

                MessageCallback?.Invoke($"下载成功: {fileName}.step");
            }
            catch (Exception ex)
            {
                MessageCallback?.Invoke($"下载失败: {fileName}.step {ex.Message}");
            }
        }

        #endregion @静态方法
    }
}
