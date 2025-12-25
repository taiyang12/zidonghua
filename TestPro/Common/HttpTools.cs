using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using TestPro.Common;

namespace PosStationCommon.HttpEx
{
    public class HttpTools
    {
        private static readonly object LockObj = new object();

        private static readonly string BASE_ADDRESS = "http://localhost:1229/";

        private static HttpClient client = null;

        private static string Baseurl = ConfigurationManager.AppSettings["serverIp"].ToString();

        public HttpTools()

        {
            GetInstance();
        }

        /// <summary>
        /// 制造单例
        /// </summary>
        /// <returns> </returns>
        public static HttpClient GetInstance()
        {
            if (client == null)
            {
                lock (LockObj)
                {
                    if (client == null)
                    {
                        client = new HttpClient()
                        {
                            BaseAddress = new Uri(BASE_ADDRESS)
                        };
                    }
                }
            }
            return client;
        }

        public static string HttpPosyProxy(string url, string postData, string encoding = "utf-8", string contentType = "application/json", int timeOut = 30, Dictionary<string, string> headers = null)
        {
            //var _httpClient = _httpClientFactory.CreateClient();
            //client.Timeout = new TimeSpan(0, 0, timeOut);
            if (headers != null)
            {
                foreach (var header in headers)
                    client.DefaultRequestHeaders.Add(header.Key, header.Value);
            }
            using (HttpContent httpContent = new StringContent(postData, Encoding.GetEncoding(encoding)))
            {
                if (contentType != null)
                    httpContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);

                HttpResponseMessage response = client.PostAsync(Baseurl + url, httpContent).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }

        /// <summary>
        /// 异步Post请求
        /// </summary>
        /// <param name="url"> 请求地址 </param>
        /// <param name="strJson"> 传入的数据 </param>
        /// <returns> </returns>
        public async Task<string> PostAsync(string url, string postData, string encoding = "utf-8", string contentType = "application/json", int timeOut = 30, Dictionary<string, string> headers = null)
        {
            try
            {
                HttpContent content = new StringContent(postData, Encoding.GetEncoding(encoding));
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(contentType);

                //content.Headers.ContentLength = 0;
                if (headers != null && headers.Count > 0)
                {
                    foreach (var key in headers)
                        content.Headers.Add(key.Key, key.Value);
                }
                HttpResponseMessage res = await client.PostAsync(Baseurl + url, content);
                if (res.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    string resMsgStr = await res.Content.ReadAsStringAsync();
                    return resMsgStr;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 同步Get请求
        /// </summary>
        /// <param name="url"> 请求地址 </param>
        /// <returns> </returns>
        public string Get(string url)
        {
            try
            {
                var responseString = client.GetStringAsync(Baseurl + url);
                return responseString.Result;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        /// <summary>
        /// 异步Get请求
        /// </summary>
        /// <param name="url"> 请求地址 </param>
        /// <returns> </returns>
        public async Task<string> GetAsync(string url)
        {
            try
            {
                var responseString = await client.GetStringAsync(Baseurl + url);
                return responseString;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}