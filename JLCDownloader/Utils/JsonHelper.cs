using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JLC3dDownloader.Utils
{
    /// <summary>
    /// Json 文件读写
    /// </summary>
    public static class JsonHelper
    {
        /// <summary>
        /// 将目标 Json 文件信息转化为对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static T ReadJsonFile<T>(string filePath) where T : class {
            try
            {
                if (!System.IO.File.Exists(filePath))
                {
                    return default; 
                }

                string json = System.IO.File.ReadAllText(filePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return default;
                }
                return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
            }
            catch
            {
                return default;
            }
        }

        /// <summary>
        /// 将对象写入目标 Json 文件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="obj"></param>
        public static void WriteJsonFile<T>(string filePath, T obj) where T : class
        {
            try
            {
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(obj, Newtonsoft.Json.Formatting.Indented);
                System.IO.File.WriteAllText(filePath, json, Encoding.UTF8);
            }
            catch
            {
                throw new Exception(filePath + " 写入失败");
            }
        }

        /// <summary>
        /// 将对象转化为 Json 字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static string ToJsonString<T>(T obj) where T : class
        {
            try
            {
                return Newtonsoft.Json.JsonConvert.SerializeObject(obj, Newtonsoft.Json.Formatting.Indented);
            }
            catch
            {
                return string.Empty;
            }
        }
    }
}

