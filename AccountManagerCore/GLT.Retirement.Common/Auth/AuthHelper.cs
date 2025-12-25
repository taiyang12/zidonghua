using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;
using System.Text;
using Test.Retirement.Common.CfgHelper;

namespace Test.Retirement.Common.Auth
{
    /// <summary>
    /// 验签帮助类
    /// </summary>
    public class AuthHelper
    {
        #region 字典排序

        /// <summary>
        /// 字典序去掉空值的字典序
        /// </summary>
        /// <param name="ParaDict"> </param>
        /// <returns> </returns>
        public static string GetParamSrc(Dictionary<string, string> ParaDict)
        {
            string result = string.Empty;
            var Dict = from objDic in ParaDict orderby objDic.Key ascending select objDic;
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> kvp in Dict)
            {
                string key = kvp.Key?.ToLower();
                string val = kvp.Value?.ToLower();
                if (!string.IsNullOrWhiteSpace(val))
                {
                    sb.Append(key + "=" + val + "&");
                }
            }

            result = sb.ToString().Substring(0, sb.ToString().Length - 1);
            return result;
        }

        #endregion 字典排序

        #region 字段转换成字符串

        /// <summary>
        /// 字段转换成字符串
        /// </summary>
        /// <param name="dict"> </param>
        /// <returns> </returns>
        public static string ToDictString(Dictionary<string, string> dict)
        {
            if (dict == null || !dict.Any())
            {
                return "";
            }

            var parameters = dict.Select(x => $"{x.Key}={x.Value}");

            return string.Join("&", parameters);
        }

        #endregion 字段转换成字符串

        #region 获取API头部信息

        /// <summary>
        /// 获取头部信息 item1 = Code,item2 = Time,item3 = Auth
        /// </summary>
        /// <param name="httpContext"> </param>
        /// <returns> </returns>
        public static Tuple<string, string, string, string> GetHeardParam(HttpContext httpContext, out string Error)
        {
            string UserKey = string.Empty;
            string UserSecret = string.Empty;
            string Time = string.Empty;
            string Sign = string.Empty;
            string UserCode = string.Empty;
            Error = "";
            if (httpContext.Request.Headers.ContainsKey("Code"))
            {
                UserCode = httpContext.Request.Headers["Code"].ToString();
            }
            else
            {
                Error = "用户未传入Code";
                return new Tuple<string, string, string, string>(UserKey, UserCode, Time, Sign);
            }
            if (httpContext.Request.Headers.ContainsKey("Time"))
            {
                Time = httpContext.Request.Headers["Time"].ToString();
                string Num = DateTimeHelper.DateDiff(DateTime.Now, DateTimeHelper.ConvertIntDatetime(Time.FirstOrDefault().ToLong()));
                if (Num.ToInt() > 3)
                {
                    Error = "有效期已过";
                    return new Tuple<string, string, string, string>(UserKey, UserCode, Time, Sign);
                }
            }
            else
            {
                Error = "用户未传入有效时间";
                return new Tuple<string, string, string, string>(UserKey, UserCode, Time, Sign);
            }
            if (httpContext.Request.Headers.ContainsKey("Auth"))
            {
                Sign = httpContext.Request.Headers["Auth"].ToString();
            }
            else
            {
                Error = "用户未传入签名";
                return new Tuple<string, string, string, string>(UserKey, UserCode, Time, Sign);
            }
            var tuple = new Tuple<string, string, string, string>(UserKey, UserCode, Time, Sign);
            return tuple;
        }

        #endregion 获取API头部信息

        #region 获取Saas头部信息

        /// <summary>
        /// 获取头部信息 item1 = Code,item2 = TOKEN
        /// </summary>
        /// <param name="httpContext"> </param>
        /// <returns> </returns>
        public static Tuple<string, string> GetSaasHeardParam(HttpContext httpContext, out string Error)
        {
            string TOKEN = string.Empty;
            string UserCode = string.Empty;
            Error = "";
            if (httpContext.Request.Headers.ContainsKey("GLT_Code"))
            {
                UserCode = httpContext.Request.Headers["GLT_Code"].ToString();
            }
            else
            {
                Error = "请求头部参数GLT_Code不能为空";
                return new Tuple<string, string>(UserCode, TOKEN);
            }

            if (httpContext.Request.Headers.ContainsKey("GLT_ToKen"))
            {
                TOKEN = httpContext.Request.Headers["GLT_ToKen"].ToString();
            }
            else
            {
                Error = "请求头部参数GLT_ToKen不能为空";
                return new Tuple<string, string>(UserCode, TOKEN);
            }
            var tuple = new Tuple<string, string>(UserCode, TOKEN);
            return tuple;
        }

        #endregion 获取Saas头部信息

        #region 检验TOKEN

        /// <summary>
        /// 检验TOKEN
        /// </summary>
        /// <param name="TOKEN"> </param>
        /// <param name="apikey"> </param>
        /// <param name="msg"> </param>
        /// <returns> </returns>
        public static string CheckTOKEN(string TOKEN, string apikey)
        {
            string res = string.Empty;
            string info = string.Empty;

            //验证TOKEN是否可以用
            try
            {
                var tokeninfo = AesDecryptor_Hex(TOKEN, apikey);
                if (!string.IsNullOrWhiteSpace(tokeninfo))
                {
                    //$"{UserID}-{Mobile}-{RoleID}-{RoleName}-{用户名称}-{租户ID}-{DateTimeHelper.GetTimestamp()}-{Guid.NewGuid():N};
                    //说名解密成功
                    var data = tokeninfo.Split('-');

                    //取出手机号
                    res = data[1];
                }
                return res;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static string CheckTOKEN(string TOKEN, string code, out string Msg)
        {
            string res = string.Empty;
            Msg = string.Empty;
            try
            {
                var tokeninfo = AesDecryptor_Hex(TOKEN, code);
                if (!string.IsNullOrWhiteSpace(tokeninfo))
                {
                    if (tokeninfo.Split('-').Length != 8)
                    {
                        Msg = "无效TOKEN";
                        return "";
                    }
                    return tokeninfo;
                }
                else
                {
                    Msg = "无效TOKEN";
                    return string.Empty;
                }
            }
            catch (Exception ex)
            {
                Msg = "无效TOKEN";
                return "";
            }
        }

        #endregion 检验TOKEN

        #region aes加解密

        /// <summary>
        ///AES 算法解密(ECB模式) 将密文Hex解码后进行解密，返回明文
        /// </summary>
        /// <param name="str">密文</param>
        /// <param name="key">密钥</param>
        /// <returns>明文</returns>
        public static string AesDecryptor_Hex(string str, string key)
        {
            if (string.IsNullOrEmpty(str)) return null;
            byte[] toEncryptArray = StrToHexByte(str);
            byte[] keyArray = Encoding.UTF8.GetBytes(key);
            Aes aes = Aes.Create();
            aes.Key = keyArray;
            aes.Mode = CipherMode.ECB;
            aes.Padding = PaddingMode.PKCS7;
            ICryptoTransform cTransform = aes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);
            return Encoding.UTF8.GetString(resultArray);
        }

        /// <summary>
        /// 字符串进行Hex解码(Hex.decodeHex())
        /// </summary>
        /// <param name="hexString"> 需要进行解码的字符串 </param>
        /// <returns> </returns>
        public static byte[] StrToHexByte(string hexString)
        {
            hexString = hexString.Replace(" ", "");
            if (hexString.Length % 2 != 0)
                hexString += " ";
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            return returnBytes;
        }

        /// <summary>
        /// </summary>
        /// <param name="str"> </param>
        /// <param name="aeskey"> </param>
        /// <returns> </returns>
        public static string AESEncrypt(string str, string aeskey)
        {
            if (string.IsNullOrWhiteSpace(str)) { return null; }
            byte[] Keysrray = Encoding.UTF8.GetBytes(aeskey);
            byte[] toEncrypyArray = Encoding.UTF8.GetBytes(str);
            Aes aes = Aes.Create();
            aes.Key = Keysrray;
            aes.Mode = CipherMode.ECB;
            aes.Padding = PaddingMode.PKCS7;
            ICryptoTransform cryptoTransform = aes.CreateEncryptor();
            byte[] res = cryptoTransform.TransformFinalBlock(toEncrypyArray, 0, toEncrypyArray.Length);
            return Convert.ToHexString(res);
        }

        #endregion aes加解密

        /// <summary>
        /// 使用GUID生成一个32位无符号的字符串
        /// </summary>
        /// <returns> </returns>
        public static string GenerateRawGuid()
        {
            return Guid.NewGuid().ToString("N"); // 32位无符号Guid
        }

        public static string GenerateToken(string UserID, string Mobile, string UserName)
        {
            string token = string.Empty;
            try
            {
                string Key = AppSettings.Configuration["LogSetting:LogIsWrite"] ?? "E97E2424855755B89DC01F1CC75003";
                string rawGuid = GenerateRawGuid();
                string timestamp = DateTimeHelper.GetTimestamp().ToString();
                string data = $"{UserID}-{Mobile}-{UserName}-{timestamp}-{rawGuid}";
                token = AESEncrypt(data, Key);
            }
            catch (Exception ex)
            {
                token = string.Empty;
            }
            return token;
        }
    }
}