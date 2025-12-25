using System.Text;
using NPinyin;

namespace Test.Retirement.Common.CfgHelper
{
    public static class PinYin
    {
        public static string PY(string Value)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);//注册编码对象
            Encoding gb2312 = Encoding.GetEncoding("GB2312");
            string strA = Pinyin.ConvertEncoding(Value, Encoding.UTF8, gb2312);
            //首字母
            string strB = Pinyin.GetInitials(strA, gb2312);
            //拼音
            string strC = Pinyin.GetPinyin(Value);

            return strB;
        }
    }
}