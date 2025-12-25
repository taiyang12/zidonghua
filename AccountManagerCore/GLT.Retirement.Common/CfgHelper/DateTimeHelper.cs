using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Common.CfgHelper
{
    public class DateTimeHelper
    {
        public static long GetDateLong(DateTime time)
        {
            DateTime epoc = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            TimeSpan delta = new TimeSpan();

            delta = time.Subtract(epoc);

            if (delta.TotalMilliseconds < 0)
                throw new ArgumentOutOfRangeException("时间格式错误.2");

            long ticks = (long)delta.TotalMilliseconds;
            return ticks;
        }
        public static DateTime GetDateFromLong(long ticks)
        {
            var date = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            date = date.AddMilliseconds(ticks);
            return date;
        }

        /// <summary>
        /// 时间对比,返回差距的分钟数
        /// </summary>
        /// <param name="DateTime1"></param>
        /// <param name="DateTime2"></param>
        /// <returns></returns>
        public static string DateDiff(DateTime DateTime1, DateTime DateTime2)
        {
            string dateDiff = null;
            TimeSpan ts1 = new TimeSpan(DateTime1.Ticks);
            TimeSpan ts2 = new TimeSpan(DateTime2.Ticks);
            TimeSpan ts = ts1.Subtract(ts2).Duration();
            dateDiff = ts.Minutes.ToString();
            return dateDiff;
        }
        /// <summary>
        /// 时间对比,返回差距的分钟数
        /// </summary>
        /// <param name="DateTime1">开始时间</param>
        /// <param name="DateTime2">结束时间</param>
        /// <returns></returns>
        public static bool DateCompare(DateTime DateTime1, DateTime DateTime2)
        {
            // 使用 DateTime.Compare 方法比较日期
            int result = DateTime.Compare(DateTime1, DateTime2);
            if (result > 0)
            {
                return false;
            }
            return true;
        }
        /// <summary>
        /// 时间戳换算成时间
        /// </summary>
        /// <param name="utc"></param>
        /// <returns></returns>
        public static DateTime ConvertIntDatetime(long utc)
        {
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
            startTime = startTime.AddSeconds(utc);
            return startTime;
        }

        /// <summary>
        /// 是否在两个日期范围内
        /// </summary>
        /// <param name="dateToCheck">需要判断的时间</param>
        /// <param name="startDate">开始时间</param>
        /// <param name="endDate">结束时间</param>
        /// <returns></returns>
        public static bool IsDateInRange(DateTime dateToCheck, DateTime startDate, DateTime endDate)
        {
            return dateToCheck >= startDate && dateToCheck <= endDate;
        }

        /// <summary>
        /// 获取当前时间戳
        /// </summary>
        /// <returns></returns>
        public static long GetTimestamp()
        {
            // 获取当前时间
            DateTimeOffset now = DateTimeOffset.Now;
            // 将当前时间转换为 Unix 时间戳（以秒为单位）
            long timestampInSeconds = now.ToUnixTimeSeconds();
            return timestampInSeconds;
        }




    }
}
