using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Common.CfgHelper
{
    public class GetHostIP
    {
        public static string GetIP()
        {
            //内网(局域网)IP
            IPAddress LocalIP = Dns.GetHostAddresses(Dns.GetHostName()).Where(ip => ip.AddressFamily.ToString().Equals("InterNetwork")).FirstOrDefault();

            //外网(公网)IP
            Stream stream = null;
            StreamReader streamReader = null;
            IPAddress PublicIP = null;
            try
            {
                stream = WebRequest.Create("https://www.ipip5.com/").GetResponse().GetResponseStream();
                streamReader = new StreamReader(stream, Encoding.UTF8);
                var str = streamReader.ReadToEnd();
                int first = str.IndexOf("<span class=\"c-ip\">") + 19;
                int last = str.IndexOf("</span>", first);
                var ip = str.Substring(first, last - first);
                PublicIP = IPAddress.Parse(ip);     //这里就得到了
            }
            catch (Exception ex)
            {
                Console.WriteLine($"出错了，{ex.Message}。获取失败");
                return "";
            }
            finally
            {
                streamReader?.Dispose();
                stream?.Dispose();
            }
            return PublicIP.ToString();
        }
    }
}
