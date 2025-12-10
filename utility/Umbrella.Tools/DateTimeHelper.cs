/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：日期工具类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200721
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Tools
* │　类    名：DateTimeHelper
* └──────────────────────────────────────────────────────────────┘
*/
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;

namespace Umbrella.Tools
{
    /// <summary>
    /// 日期工具类
    /// </summary>
    public class DateTimeHelper
    {
        #region Fields

        /// <summary>
        /// 允许用户设置时区
        /// </summary>
        public static bool AllowCustomerToSetTimeZone { get; set; }

        /// <summary>
        /// 默认时区
        /// </summary>
        public static string DefaultStoreTimeZoneId { get; set; }

        /// <summary>
        /// 获取或设置当前用户时区
        /// </summary>
        public static TimeZoneInfo CurrentTimeZone
        {
            get => GetCustomerTimeZone(AllowCustomerToSetTimeZone,null);
            set
            {
                if (!AllowCustomerToSetTimeZone)
                {
                    return;
                }

                var timeZoneId = string.Empty;
                if (value != null)
                {
                    timeZoneId = value.Id;
                }
            }
        }

        #endregion

        #region Methods

        #region 检索System.TimeZoneInfo从注册表中基于其标识符的。
        /// <summary>
        /// 检索System.TimeZoneInfo从注册表中基于其标识符的。
        /// </summary>
        /// <param name="id">时区标识符，它对应于System.TimeZoneInfo.ID.</param>
        /// <returns>ASystem.TimeZoneInfo对象，其标识符是id参数的值.</returns>
        public static TimeZoneInfo FindTimeZoneById(string id)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id);
        }
        #endregion

        #region 返回所有时区的已排序集合
        /// <summary>
        /// 返回所有时区的已排序集合
        /// </summary>
        /// <returns>System.TimeZoneInfo 对象的只读集合.</returns>
        public static ReadOnlyCollection<TimeZoneInfo> GetSystemTimeZones()
        {
            return TimeZoneInfo.GetSystemTimeZones();
        }
        #endregion

        #region 将日期和时间转换为当前用户的日期和时间
        /// <summary>
        /// 将日期和时间转换为当前用户的日期和时间
        /// </summary>
        /// <param name="dt">要转换的日期和时间（表示本地系统时间或UTC时间.</param>
        /// <returns>表示与客户时区中的DateTime参数相对应的时间的DateTime值.</returns>
        public static DateTime ConvertToUserTime(DateTime dt)
        {
            return ConvertToUserTime(dt, dt.Kind);
        }
        #endregion

        #region  将日期和时间转换为当前用户的日期和时间
        /// <summary>
        /// 将日期和时间转换为当前用户的日期和时间
        /// </summary>
        /// <param name="dt">要转换的日期和时间（表示本地系统时间或UTC时间）。</param>
        /// <param name="sourceDateTimeKind">源日期时间种类</param>
        /// <returns>
        /// 表示异步操作的任务
        /// 任务结果包含一个DateTime值，该值表示与客户时区中的DateTime参数相对应的时间。
        /// </returns>
        public static DateTime ConvertToUserTime(DateTime dt, DateTimeKind sourceDateTimeKind)
        {
            dt = DateTime.SpecifyKind(dt, sourceDateTimeKind);
            if (sourceDateTimeKind == DateTimeKind.Local && TimeZoneInfo.Local.IsInvalidTime(dt))
                return dt;

            var currentUserTimeZoneInfo = GetCurrentTimeZone();
            return TimeZoneInfo.ConvertTime(dt, currentUserTimeZoneInfo);
        }
        #endregion

        #region 将日期和时间转换为当前用户日期和时间
        /// <summary>
        /// 将日期和时间转换为当前用户日期和时间
        /// </summary>
        /// <param name="dt">要转换的日期和时间.</param>
        /// <param name="sourceTimeZone">日期时间的时区.</param>
        /// <param name="destinationTimeZone">要将日期时间转换为的时区.</param>
        /// <returns>表示与客户时区中的DateTime参数相对应的时间的DateTime值.</returns>
        public static DateTime ConvertToUserTime(DateTime dt, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone)
        {
            if (sourceTimeZone.IsInvalidTime(dt))
            {
                return dt;
            }

            return TimeZoneInfo.ConvertTime(dt, sourceTimeZone, destinationTimeZone);
        }
        #endregion

        #region 将日期和时间转换为协调世界时（UTC）
        /// <summary>
        /// 将日期和时间转换为协调世界时（UTC）
        /// </summary>
        /// <param name="dt">要转换的日期和时间（表示本地系统时间或UTC时间）.</param>
        /// <returns>表示与DateTime参数对应的协调世界时（UTC）的日期时间值。时间类型属性始终设置为日期时间类型 .Utc.</returns>
        public static DateTime ConvertToUtcTime(DateTime dt)
        {
            return ConvertToUtcTime(dt, dt.Kind);
        }
        #endregion

        #region 将日期和时间转换为协调世界时间（UTC）
        /// <summary>
        /// 将日期和时间转换为协调世界时间（UTC）
        /// </summary>
        /// <param name="dt">要转换的日期和时间（表示本地系统时间或UTC时间）.</param>
        /// <param name="sourceDateTimeKind">源日期时间类型</param>
        /// <returns>表示与DateTime参数对应的协调世界时间（UTC）的日期时间值。日期时间类型属性始终设置为日期时间种类.Utc.</returns>
        public static DateTime ConvertToUtcTime(DateTime dt, DateTimeKind sourceDateTimeKind)
        {
            dt = DateTime.SpecifyKind(dt, sourceDateTimeKind);
            if (sourceDateTimeKind == DateTimeKind.Local && TimeZoneInfo.Local.IsInvalidTime(dt))
            {
                return dt;
            }

            return TimeZoneInfo.ConvertTimeToUtc(dt);
        }
        #endregion

        #region 将日期和时间转换为协调世界时间（UTC）
        /// <summary>
        /// 将日期和时间转换为协调世界时间（UTC）
        /// </summary>
        /// <param name="dt">要转换的日期和时间.</param>
        /// <param name="sourceTimeZone">日期时间的时区.</param>
        /// <returns>表示与DateTime参数对应的协调世界时间（UTC）的日期时间值。日期时间类型属性始终设置为日期时间种类.Utc.</returns>
        public static DateTime ConvertToUtcTime(DateTime dt, TimeZoneInfo sourceTimeZone)
        {
            if (sourceTimeZone.IsInvalidTime(dt))
            {
                return dt;
            }

            return TimeZoneInfo.ConvertTimeToUtc(dt, sourceTimeZone);
        }
        #endregion

        #region  获取客户时区
        /// <summary>
        /// 获取客户时区
        /// </summary>
        /// <param name="allowCustomerToSetTimeZone">是否允许用户设置时区</param>
        /// <returns>客户时区</returns>
        public static TimeZoneInfo GetCustomerTimeZone(bool allowCustomersToSetTimeZone, string timeZoneId)
        {
            if (!allowCustomersToSetTimeZone)
                return DefaultStoreTimeZone;

            TimeZoneInfo timeZoneInfo = null;

            try
            {
                if (!string.IsNullOrEmpty(timeZoneId))
                    timeZoneInfo = FindTimeZoneById(timeZoneId);
            }
            catch (Exception exc)
            {
                Debug.Write(exc.ToString());
            }

            return timeZoneInfo ?? DefaultStoreTimeZone;
        }
        #endregion

        #region 获取或设置默认存储时区
        /// <summary>
        /// 获取或设置默认存储时区
        /// </summary>
        public static TimeZoneInfo DefaultStoreTimeZone
        {
            get
            {
                TimeZoneInfo? timeZoneInfo = null;
                try
                {
                    if (!string.IsNullOrEmpty(DefaultStoreTimeZoneId))
                    {
                        timeZoneInfo = FindTimeZoneById(DefaultStoreTimeZoneId);
                    }
                }
                catch (Exception exc)
                {
                    Debug.Write(exc.ToString());
                }

                return timeZoneInfo ?? TimeZoneInfo.Local;
            }

            set
            {
                var defaultTimeZoneId = string.Empty;
                if (value != null)
                {
                    defaultTimeZoneId = value.Id;
                }

                DefaultStoreTimeZoneId = defaultTimeZoneId;
            }
        }
        #endregion

        #region 判断是不是周末/节假日
        /// <summary>
        /// 判断是不是周末/节假日
        /// </summary>
        /// <param name="date">日期</param>
        /// <returns>周末和节假日返回true，工作日返回false</returns>
        public static bool IsHolidayByDate(DateTime date)
        {
            var isHoliday = false;

            try
            {
                var day = date.DayOfWeek;

                // 判断是否为周末
                if (day == DayOfWeek.Sunday || day == DayOfWeek.Saturday)
                {
                    return true;
                }

                var dayNum = date.Day;
                var monNum = date.Month;

                // 法定节日
                if ((monNum == 1 && (dayNum == 1 || dayNum == 2 || dayNum == 3)) ||
                    (monNum == 5 && (dayNum == 1 || dayNum == 2 || dayNum == 3)) ||
                    (monNum == 10 && (dayNum == 1 || dayNum == 2 || dayNum == 3 || dayNum == 4 || dayNum == 5 || dayNum == 6 || dayNum == 7)))
                {
                    return true;
                }

                var lunarDate = SolarToLunar(date);
                var lunarMon = lunarDate.Month;
                var lunarDay = lunarDate.Day;

                // 传统节日
                if ((monNum == 1 && (dayNum == 1 || dayNum == 2 || dayNum == 3 || dayNum == 4 || dayNum == 5 || dayNum == 6 || dayNum == 7)) ||
                    (monNum == 5 && (dayNum == 5 || dayNum == 6 || dayNum == 7)) ||
                    (monNum == 4 && (dayNum == 4 || dayNum == 5 || dayNum == 6)) ||
                    (monNum == 8 && (dayNum == 15 || dayNum == 16 || dayNum == 17)))
                {
                    return true;
                }
            }
            catch
            {
                isHoliday = false;
            }

            return isHoliday;
        }
        #endregion

        #region 阳历转阴历
        /// <summary>
        /// 阳历转阴历
        /// </summary>
        /// <param name="date">阳历时间</param>
        /// <returns>返回阴历时间</returns>
        public static DateTime SolarToLunar(DateTime date)
        {
            ChineseLunisolarCalendar cnld = new ChineseLunisolarCalendar();
            int year = cnld.GetYear(date);
            int flag = cnld.GetLeapMonth(year);
            int month = flag > 0 ? cnld.GetMonth(date) - 1 : cnld.GetMonth(date);
            int day = cnld.GetDayOfMonth(date);

            string dateStr = $"{year}-{(month.ToString().Length == 1 ? "0" + month : month + string.Empty)}-{(day.ToString().Length == 1 ? "0" + day : day + string.Empty)}";
            return DateTime.Parse(dateStr);
        }
        #endregion

        #region 阴历转阳历
        /// <summary>
        /// 阴历转阳历
        /// </summary>
        /// <param name="date">阴历时间</param>
        /// <returns>返回阳历时间</returns>
        public static DateTime LunarToSolar(DateTime date)
        {
            ChineseLunisolarCalendar cnld = new ChineseLunisolarCalendar();
            int year = date.Year;
            int month = date.Month;
            int day = date.Day;
            int flag = cnld.GetLeapMonth(year);

            DateTime dtnl = cnld.ToDateTime(year, month, day, 0, 0, 0, 0);

            dtnl = flag > 0 ? dtnl.AddMonths(1) : dtnl;

            return dtnl;
        }
        #endregion

        #region 计算两个日期间的节假日日期
        /// <summary>
        /// 计算两个日期间的节假日日期
        /// </summary>
        /// <param name="fromDate">开始时间</param>
        /// <param name="toFrom">结束时间</param>
        /// <returns>返回统计数据</returns>
        public static int HolidayCalculation(DateTime fromDate, DateTime toFrom)
        {
            int total = 0;

            for (DateTime currenDate = fromDate; currenDate <= toFrom; currenDate.AddDays(1))
            {
                if (IsHolidayByDate(currenDate))
                {
                    total++;
                }
            }
            return total;
        }
        #endregion

        #region 获取客户时区

        /// <summary>
        /// Gets the current user time zone
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the current user time zone
        /// </returns>
        public static TimeZoneInfo GetCurrentTimeZone()
        {
            TimeZone localZone = TimeZone.CurrentTimeZone;
            return GetCustomerTimeZone(true, localZone.DaylightName);
        }
        #endregion

        #region 获取开始时间

        /// <summary>
        /// 获取开始时间
        /// </summary>
        /// <param name="now"></param>
        /// <returns></returns>
        public static DateTime BeginOfDay(DateTime now)
        {
            // 创建一个新的DateTime实例，表示当前日期的午夜时间  
            DateTime todayMidnight = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
            return todayMidnight;
        }
        #endregion

        #region 获取结束时间
        /// <summary>
        /// 获取结束时间
        /// </summary>
        /// <param name="now"></param>
        /// <returns></returns>
        public static DateTime EndOfDay(DateTime now)
        {
            // 创建一个新的DateTime实例，表示当前日期的午夜时间  
            DateTime todayMidnight = new DateTime(now.Year, now.Month, now.Day, 23, 59, 59);
            return todayMidnight;
        }
        #endregion

        #region 时间转时间戳
        /// <summary>
        /// 将 DateTime 转换为时间戳（毫秒）
        /// </summary>
        /// <param name="dateTime">需要转换的时间</param>
        /// <returns>返回时间戳（毫秒）</returns>
        public static long ConvertDateTimeToTimestamp(DateTime? dateTime)
        {
            if (!dateTime.HasValue)
            {
                // 如果 dateTime 为 null，返回 0 或其他你认为合适的值
                return 0;
            }
            // 获取 Unix 纪元时间（1970年1月1日）
            DateTime unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // 计算时间差，得到时间戳（单位：毫秒）
            return (long)(dateTime.Value.ToUniversalTime() - unixEpoch).TotalMilliseconds;
        }
        #endregion

        #region 时间戳转时间
        /// <summary>
        /// 将时间戳（毫秒）转换为 DateTime
        /// </summary>
        /// <param name="timestamp">需要转换的时间戳（毫秒）</param>
        /// <returns>返回 DateTime 对象</returns>
        public static DateTime ConvertTimestampToDateTime(long timestamp)
        {
            // Unix 纪元时间（1970年1月1日）
            DateTime unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            // 计算时间，转换为 DateTime 对象
            return unixEpoch.AddMilliseconds(timestamp).ToLocalTime();  // 可根据需要使用 .ToUniversalTime()
        }
        #endregion

        #endregion
    }
}