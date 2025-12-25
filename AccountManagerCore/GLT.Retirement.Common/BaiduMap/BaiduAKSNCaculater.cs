using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

/*
个人认为百度地图开放平台确实很好用但就是C#的SN校验会出现以下几个问题

一、官方的示例代码说的不清不楚
获取SN函数的Uri应该使用不带域名的Uri

比如：最终请求地址为https://api.map.baidu.com/location/ip?ip=119.126.10.15&coor=gcj02&ak=123456&sn=654321时
AKSNCaculater.CaculateAKSN中的uri参数应该使用https://api.map.baidu.com/location/ip?ip=119.126.10.15&coor=gcj02&ak=123456&sn=654321，
而不可以是https://api.map.baidu.com/location/ip?coor=gcj02&ip=119.126.10.15&ak=123456&sn=654321

获取SN的时候参数的顺序是怎么样的，发送请求的时候参数的顺序就必须是怎么样

比如：获取SN的时候参数顺序是ip=119.126.10.15&coor=gcj02&ak=123456，那么最终请求地址就应该是https://api.map.baidu.com/location/ip?ip=119.126.10.15&coor=gcj02&ak=123456&sn=654321，而不可以是https://aspi.map.baidu.com/location/ip?coor=gcj02&ip=119.126.10.15&ak=123456&sn=654321

无论如何SN必须在最终请求地址的最后！

比如以上情况下：https://api.map.baidu.com/location/ip?ip=119.126.10.15&coor=gcj02&sn=654321&ak=123456就是一个错误的地址

官方MD5加密是错的！
 */






namespace Test.Retirement.Common.BaiduMap
{
    /// <summary>
    /// 百度地图访问API进行转换
    /// </summary>
    public class BaiduAKSNCaculater
    {
        /// <summary>
        /// MD5加密
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        private static string MD5(string password)
        {
            try
            {
                System.Security.Cryptography.HashAlgorithm hash = System.Security.Cryptography.MD5.Create();
                byte[] hash_out = hash.ComputeHash(Encoding.UTF8.GetBytes(password));

                var md5_str = BitConverter.ToString(hash_out).Replace("-", "");
                return md5_str.ToLower();

            }
            catch
            {

                throw;
            }
        }
        /// <summary>
        /// 编码
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private static string UrlEncode(string str)
        {
            str = System.Web.HttpUtility.UrlEncode(str);
            byte[] buf = Encoding.ASCII.GetBytes(str);//等同于Encoding.ASCII.GetBytes(str)
            for (int i = 0; i < buf.Length; i++)
                if (buf[i] == '%')
                {
                    if (buf[i + 1] >= 'a') buf[i + 1] -= 32;
                    if (buf[i + 2] >= 'a') buf[i + 2] -= 32;
                    i += 2;
                }
            return Encoding.ASCII.GetString(buf);//同上，等同于Encoding.ASCII.GetString(buf)
        }
        /// <summary>
        /// 转换请求地址
        /// </summary>
        /// <param name="querystring_arrays"></param>
        /// <returns></returns>
        private static string HttpBuildQuery(IDictionary<string, string> querystring_arrays)
        {

            StringBuilder sb = new StringBuilder();
            foreach (var item in querystring_arrays)
            {
                sb.Append(UrlEncode(item.Key));
                sb.Append("=");
                sb.Append(UrlEncode(item.Value));
                sb.Append("&");
            }
            sb.Remove(sb.Length - 1, 1);
            return sb.ToString();
        }
        /// <summary>
        /// 根据SK加密
        /// </summary>
        /// <param name="ak"></param>
        /// <param name="sk"></param>
        /// <param name="url"></param>
        /// <param name="querystring_arrays"></param>
        /// <returns></returns>
        private static string CaculateAKSN(string ak, string sk, string url, IDictionary<string, string> querystring_arrays)
        {
            var queryString = HttpBuildQuery(querystring_arrays);

            var str = UrlEncode(url + "?" + queryString + sk);

            return MD5(str);
        }
        /// <summary>
        /// 根据参数返回最终请求的URL
        /// 前提是试用百度是试用SN加密的
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="ak"></param>
        /// <param name="sk"></param>
        /// <param name="uri"></param>
        /// <param name="path"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public static string GetIPAreas(string ip,string ak,string sk,string uri, string path,Dictionary<string,string> param)
        {
            ////var ip = "你要查询的ip地址";
            //var ak = "fRUCIzVz6kGxBjSuA2lR1ABxrvWGRomx";
            //var sk = "0GUW3EohMScrvdGLmOftIojItvn4IWFo";
            //var uri = "http://api.map.baidu.com";
            //var path = "/location/ip";
            //var param = new Dictionary<string, string>();
            //param.Add("ip", ip);
            //param.Add("ak", ak);

            //注意：签名的url参数，并非完整地址
            var sn = CaculateAKSN(ak, sk, path, param);
            var url = string.Format("{0}{1}?ip={2}&ak={3}&sn={4}", uri, path, ip, ak, sn);
            return url;
        }
    }



}
