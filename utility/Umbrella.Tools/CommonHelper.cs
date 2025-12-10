/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：通用工具类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200721
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Tools
* │　类    名：CommonHelper
* └──────────────────────────────────────────────────────────────┘
*/
using Microsoft.AspNetCore.Http;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Umbrella.Tools.Models;

namespace Umbrella.Tools
{
    /// <summary>
    /// 表示公共助手
    /// </summary>
    public partial class CommonHelper
    {
        #region Fields
        private static readonly IHttpContextAccessor _httpContextAccessor;
        /// <summary>
        /// 转发Http头
        /// </summary>
        public static string ForwardedHttpHeader { get; set; }
        #endregion

        #region Methods

        #region 将传入的字符串中间部分字符替换成特殊字符

        /// <summary>
        /// 将传入的字符串中间部分字符替换成特殊字符
        /// </summary>
        /// <param name="value">需要替换的字符串</param>
        /// <param name="startLen">前保留长度</param>
        /// <param name="endLen">尾保留长度</param>
        /// <param name="replaceChar">特殊字符</param>
        /// <returns>被特殊字符替换的字符串</returns>
        public static string BankCardNoFormat(string value, int startLen = 4, int endLen = 4, char specialChar = '*')
        {

            int lenth = value.Length - startLen - endLen;

            string replaceStr = value.Substring(startLen, lenth);

            string specialStr = string.Empty;

            for (int i = 0; i < replaceStr.Length; i++)
            {
                specialStr += specialChar;
            }

            value = value.Replace(replaceStr, specialStr);

            return value;
        }
        #endregion

        #region 验证字符串是否为有效的IP地址

        /// <summary>
        /// 验证字符串是否为有效的IP地址
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        /// <returns>如果字符串是有效的IP地址，则为true；如果不是，则为false</returns>
        public static bool IsValidIpAddress(string ipAddress)
        {
            return IPAddress.TryParse(ipAddress, out var _);
        }
        #endregion

        #region 生成随机数字代码

        /// <summary>
        /// 生成随机数字代码
        /// </summary>
        /// <param name="length">长度</param>
        /// <returns>结果</returns>
        public static string GenerateRandomDigitCode(int length)
        {
            using var random = new SecureRandomNumberGenerator();
            var str = string.Empty;
            for (var i = 0; i < length; i++)
            {
                str = string.Concat(str, random.Next(10).ToString());
            }

            return str;
        }
        #endregion

        public static string GenerateProductCode(string categoryCode, int randomLength)
        {
            // 1. 获取当前时间戳（精确到秒）
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");

            // 2. 生成指定长度的随机数
            string randomPart = GenerateRandomDigitCode(randomLength);

            // 3. 将类别代码、时间戳和随机数拼接成最终的商品编号
            string productCode = $"{categoryCode}-{timestamp}-{randomPart}";

            return productCode;
        }

        #region 返回指定范围内的随机整数

        /// <summary>
        /// 返回指定范围内的随机整数
        /// </summary>
        /// <param name="min">最小数</param>
        /// <param name="max">最大数</param>
        /// <returns>结果</returns>
        public static int GenerateRandomInteger(int min = 0, int max = int.MaxValue)
        {
            using var random = new SecureRandomNumberGenerator();
            return random.Next(min, max);
        }
        #endregion

        #region 确保字符串不超过允许的最大长度

        /// <summary>
        /// 确保字符串不超过允许的最大长度
        /// </summary>
        /// <param name="str">输入字符串</param>
        /// <param name="maxLength">最大长度</param>
        /// <param name="postfix">如果原始字符串被缩短，要添加到末尾的字符串</param>
        /// <returns>如果长度正常，则输入字符串；否则，将截断输入字符串</returns>
        public static string EnsureMaximumLength(string str, int maxLength, string? postfix = null)
        {
            if (string.IsNullOrEmpty(str))
            {
                return str;
            }

            if (str.Length <= maxLength)
            {
                return str;
            }

            var pLen = postfix?.Length ?? 0;

            var result = str.Substring(0, maxLength - pLen);
            if (!string.IsNullOrEmpty(postfix))
            {
                result += postfix;
            }

            return result;
        }
        #endregion

        #region 确保字符串只包含数值

        /// <summary>
        /// 确保字符串只包含数值
        /// </summary>
        /// <param name="str">输入字符串</param>
        /// <returns>包含数值的输入字符串，如果输入为null/empty，则为空字符串</returns>
        public static string EnsureNumericOnly(string str)
        {
            return string.IsNullOrEmpty(str) ? string.Empty : new string(str.Where(char.IsDigit).ToArray());
        }
        #endregion

        #region 确保字符串不为空

        /// <summary>
        /// 确保字符串不为空
        /// </summary>
        /// <param name="str">输入字符串</param>
        /// <returns>结果</returns>
        public static string EnsureNotNull(string str)
        {
            return str ?? string.Empty;
        }
        #endregion

        #region 指示指定的字符串是空字符串还是空字符串

        /// <summary>
        /// 指示指定的字符串是空字符串还是空字符串
        /// </summary>
        /// <param name="stringsToValidate">要验证的字符串数组</param>
        /// <returns>结果</returns>
        public static bool AreNullOrEmpty(params string[] stringsToValidate)
        {
            return stringsToValidate.Any(string.IsNullOrEmpty);
        }
        #endregion

        #region 比较两个数组

        /// <summary>
        /// 比较两个数组
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="a1">Array 1</param>
        /// <param name="a2">Array 2</param>
        /// <returns>Result</returns>
        public static bool ArraysEqual<T>(T[] a1, T[] a2)
        {
            if (ReferenceEquals(a1, a2))
            {
                return true;
            }

            if (a1 == null || a2 == null)
            {
                return false;
            }

            if (a1.Length != a2.Length)
            {
                return false;
            }

            var comparer = EqualityComparer<T>.Default;
            return !a1.Where((t, i) => !comparer.Equals(t, a2[i])).Any();
        }
        #endregion

        #region 将对象的属性设置为值。

        /// <summary>
        /// 将对象的属性设置为值。
        /// </summary>
        /// <param name="instance">要设置其属性的对象。</param>
        /// <param name="propertyName">要设置的属性的名称。</param>
        /// <param name="value">要将属性设置为的值。</param>
        public static void SetProperty(object instance, string propertyName, object value)
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            if (propertyName == null)
            {
                throw new ArgumentNullException(nameof(propertyName));
            }

            var instanceType = instance.GetType();
            var pi = instanceType.GetProperty(propertyName);
            if (pi == null)
            {
                throw new Exception(string.Format("No property '{0}' found on the instance of type '{1}'.", propertyName, instanceType));
            }

            if (!pi.CanWrite)
            {
                throw new Exception(string.Format("The property '{0}' on the instance of type '{1}' does not have a setter.", propertyName, instanceType));
            }

            if (value != null && !value.GetType().IsAssignableFrom(pi.PropertyType))
            {
                value = To(value, pi.PropertyType);
            }

            pi.SetValue(instance, value, Array.Empty<object>());
        }
        #endregion

        #region 将值转换为目标类型。

        /// <summary>
        /// 将值转换为目标类型。
        /// </summary>
        /// <param name="value">要转换的值。</param>
        /// <param name="destinationType">要将值转换为的类型。</param>
        /// <returns>转换后的值。</returns>
        public static object To(object value, Type destinationType)
        {
            return To(value, destinationType, CultureInfo.InvariantCulture);
        }
        #endregion

        #region 将值转换为目标类型。

        /// <summary>
        /// 将值转换为目标类型。
        /// </summary>
        /// <param name="value">要转换的值。</param>
        /// <param name="destinationType">要将值转换为的类型。</param>
        /// <param name="culture">文化</param>
        /// <returns>转换后的值。</returns>
        public static object To(object value, Type destinationType, CultureInfo culture)
        {
            if (value == null)
            {
                return null;
            }

            var sourceType = value.GetType();

            var destinationConverter = TypeDescriptor.GetConverter(destinationType);
            if (destinationConverter.CanConvertFrom(value.GetType()))
            {
                return destinationConverter.ConvertFrom(null, culture, value);
            }

            var sourceConverter = TypeDescriptor.GetConverter(sourceType);
            if (sourceConverter.CanConvertTo(destinationType))
            {
                return sourceConverter.ConvertTo(null, culture, value, destinationType);
            }

            if (destinationType.IsEnum && value is int)
            {
                return Enum.ToObject(destinationType, (int)value);
            }

            if (!destinationType.IsInstanceOfType(value))
            {
                return Convert.ChangeType(value, destinationType, culture);
            }

            return value;
        }
        #endregion

        #region 将值转换为目标类型。

        /// <summary>
        /// 将值转换为目标类型。
        /// </summary>
        /// <param name="value">要转换的值。</param>
        /// <typeparam name="T">要将值转换为的类型。</typeparam>
        /// <returns>转换后的值。</returns>
        public static T To<T>(object value)
        {
            return (T)To(value, typeof(T));
        }
        #endregion

        #region 转换前端的枚举

        /// <summary>
        /// 转换前端的枚举
        /// </summary>
        /// <param name="str">输入字符串</param>
        /// <returns>转换后的字符串</returns>
        public static string ConvertEnum(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            var result = string.Empty;
            foreach (var c in str)
            {
                if (c.ToString() != c.ToString().ToLower())
                {
                    result += " " + c.ToString();
                }
                else
                {
                    result += c.ToString();
                }
            }

            // 确保没有空格（例如，当第一个字母是大写时）
            result = result.TrimStart();
            return result;
        }
        #endregion

        #region 得到不同的年份

        /// <summary>
        /// 得到不同的年份
        /// </summary>
        /// <param name="startDate">开始时间</param>
        /// <param name="endDate">结束时间</param>
        /// <returns>得到年份信息</returns>
        public static int GetDifferenceInYears(DateTime startDate, DateTime endDate)
        {
            var age = endDate.Year - startDate.Year;
            if (startDate > endDate.AddYears(-age))
            {
                age--;
            }

            return age;
        }
        #endregion

        #region 获取私有值属性

        /// <summary>
        /// 获取私有值属性
        /// </summary>
        /// <param name="target">目标对象</param>
        /// <param name="fieldName">字段名称</param>
        /// <returns>Value</returns>
        public static object GetPrivateFieldValue(object target, string fieldName)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target), "The assignment target cannot be null.");
            }

            if (string.IsNullOrEmpty(fieldName))
            {
                throw new ArgumentException("fieldName", "The field name cannot be null or empty.");
            }

            var t = target.GetType();
            FieldInfo fi = null;

            while (t != null)
            {
                fi = t.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

                if (fi != null)
                {
                    break;
                }

                t = t.BaseType;
            }

            if (fi == null)
            {
                throw new Exception($"Field '{fieldName}' not found in type hierarchy.");
            }

            return fi.GetValue(target);
        }
        #endregion

        #region 从HTTP上下文获取IP地址

        /// <summary>
        /// 从HTTP上下文获取IP地址
        /// </summary>
        /// <returns>IP地址字符串</returns>
        public static string GetCurrentIpAddress()
        {
            if (!IsRequestAvailable())
            {
                return string.Empty;
            }

            var result = string.Empty;
            try
            {
                // 首先尝试从转发头获取IP地址
                if (_httpContextAccessor.HttpContext.Request.Headers != null)
                {
                    // X-Forwarded-For（XFF）HTTP头字段是标识客户机的起始IP地址的事实上的标准
                    // 通过HTTP代理或负载平衡器连接到web服务器
                    var forwardedHttpHeaderKey = "X-FORWARDED-FOR";
                    if (!string.IsNullOrEmpty(ForwardedHttpHeader))
                    {
                        // 某些情况下，服务器使用其他HTTP头
                        // 在这些情况下，管理员可以指定一个自定义的转发HTTP报头（例如CF Connecting IP，X-Forwarded-PROTO等）
                        forwardedHttpHeaderKey = ForwardedHttpHeader;
                    }

                    var forwardedHeader = _httpContextAccessor.HttpContext.Request.Headers[forwardedHttpHeaderKey];
                    if (!string.IsNullOrEmpty(forwardedHeader))
                    {
                        result = forwardedHeader.FirstOrDefault();
                    }
                }

                // 如果此标头不存在，请尝试获取连接远程IP地址
                if (string.IsNullOrEmpty(result) && _httpContextAccessor.HttpContext.Connection.RemoteIpAddress != null)
                {
                    result = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
                }
            }
            catch
            {
                return string.Empty;
            }

            // 验证
            if (result != null && result.Equals(IPAddress.IPv6Loopback.ToString(), StringComparison.InvariantCultureIgnoreCase))
            {
                result = IPAddress.Loopback.ToString();
            }

            // “TryParse”不支持IPv4的端口号
            if (IPAddress.TryParse(result ?? string.Empty, out var ip))
            {
                // IP地址有效
                result = ip.ToString();
            }
            else if (!string.IsNullOrEmpty(result))
            {
                // 移除端口
                result = result.Split(':').FirstOrDefault();
            }

            return result;
        }

        #endregion
        #region  基于MD5的自定义加密字符串方法(不可逆)（非MD5）

        /// <summary>
        /// 基于MD5的自定义加密字符串方法(不可逆)（非MD5）
        /// </summary>
        /// <remarks>
        ///  2013-11-18 18:53 Created By iceStone
        /// </remarks>
        /// <param name="str">要加密的字符串</param>
        /// <param name="key">加密密钥</param>
        /// <returns>加密后的字符串</returns>
        public static string Encrypt(string str, string key = "iceStone")
        {
            var md5 = System.Security.Cryptography.MD5.Create();

            // 计算字符串的散列值
            var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(str));
            var eKey = new StringBuilder();
            foreach (var item in bytes)
            {
                eKey.Append(item.ToString("x"));
            }

            // 字符串散列值+密钥再次计算散列值
            bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(key + eKey));
            var pwd = new StringBuilder();
            foreach (var item in bytes)
            {
                pwd.Append(item.ToString("x"));
            }

            return pwd.ToString();
        }
        #endregion

        #region 获取本地话的枚举信息

        /// <summary>
        /// 获取本地话的枚举信息
        /// </summary>
        /// <param name="em">枚举类型</param>
        /// <returns>返回枚举的本地化字符串</returns>
        public static string EnumLocal(Enum em)
        {
            Type ts = em.GetType();
            var dict = Enum.GetValues(ts)
               .Cast<object>().Select(c => string.Format("{0}.{1}", c.GetType().Name, c.ToString()));

            return dict.ToString();
        }
        #endregion

        #region 产品序列号

        /// <summary>
        /// 产品序列号
        /// </summary>
        /// <returns>返回当前时间的格式数据</returns>
        public static string ProductSerialNumber()
        {
            string time = DateTime.Now.ToString("yyyyMMddHHmmssff");
            return time;
        }
        #endregion

        #region 返回当前的毫秒时间戳

        /// <summary>
        /// 返回当前的毫秒时间戳
        /// </summary>
        public static string Msectime()
        {
            long timeTicks = (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000) / 10000;
            return timeTicks.ToString();
        }

        #endregion

        #region 获取多种数据编号

        /// <summary>
        /// 获取多种数据编号
        /// </summary>
        /// <param name="type">类型</param>
        /// <returns>返回编码</returns>
        public static string GetSerialNumberType(int type)
        {
            var str = string.Empty;
            Random rand = new Random();

            switch (type)
            {
                case 1: // 订单编号
                    str = type + Msectime() + rand.Next(0, 9);
                    break;
                case 2: // 支付单编号
                    str = type + Msectime() + rand.Next(0, 9);
                    break;
                case 3: // 商品编号
                    str = 'G' + Msectime() + rand.Next(0, 5);
                    break;
                case 4: // 货品编号
                    str = 'P' + Msectime() + rand.Next(0, 5);
                    break;
                case 5: // 售后单编号
                    str = type + Msectime() + rand.Next(0, 9);
                    break;
                case 6: // 退款单编号
                    str = type + Msectime() + rand.Next(0, 9);
                    break;
                case 7: // 退货单编号
                    str = type + Msectime() + rand.Next(0, 9);
                    break;
                case 8: // 发货单编号
                    str = type + Msectime() + rand.Next(0, 9);
                    break;
                case 9: // 服务订单编号
                    str = type + Msectime() + rand.Next(0, 9);
                    break;
                case 10: // 提货单号
                    var charsStr = new[] { 'Q', 'W', 'E', 'R', 'T', 'Y', 'U', 'P', 'A', 'S', 'D', 'F', 'G', 'H', 'J', 'K', 'L', 'Z', 'X', 'C', 'V', 'B', 'N', 'M', '2', '3', '4', '5', '6', '7', '8', '9' };
                    var charsLen = charsStr.Length - 1;
                    str = string.Empty;
                    for (int i = 0; i < 6; i++)
                    {
                        str += charsStr[rand.Next(0, charsLen)];
                    }

                    break;
                case 11: // 服务券兑换码
                    var charsStr2 = new[] { 'Q', 'W', 'E', 'R', 'T', 'Y', 'U', 'P', 'A', 'S', 'D', 'F', 'G', 'H', 'J', 'K', 'L', 'Z', 'X', 'C', 'V', 'B', 'N', 'M', '2', '3', '4', '5', '6', '7', '8', '9' };
                    var charsLen2 = charsStr2.Length - 1;
                    str = string.Empty;
                    for (int i = 0; i < 6; i++)
                    {
                        str += charsStr2[rand.Next(0, charsLen2)];
                    }

                    break;
                default:
                    str = 'T' + Msectime() + rand.Next(0, 9);
                    break;
            }

            return str;
        }

        #endregion

        #region 获取32位md5加密

        /// <summary>
        /// 通过创建哈希字符串适用于任何 MD5 哈希函数 （在任何平台） 上创建 32 个字符的十六进制格式哈希字符串
        /// </summary>
        /// <param name="source">要加密的字段</param>
        /// <returns>32位md5加密字符串</returns>
        public static string Md5For32(string source)
        {
            using (MD5 md5Hash = System.Security.Cryptography.MD5.Create())
            {
                byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(source));
                StringBuilder sBuilder = new StringBuilder();
                for (int i = 0; i < data.Length; i++)
                {
                    sBuilder.Append(data[i].ToString("x2"));
                }

                string hash = sBuilder.ToString();
                return hash.ToUpper();
            }
        }
        #endregion

        #region MD5加密

        /// <summary>
        /// MD5加密.
        /// </summary>
        /// <param name="pwd">要加密的字段.</param>
        /// <returns>加密后内容.</returns>
        public static string MD5(string pwd)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] data = System.Text.Encoding.Default.GetBytes(pwd);
            byte[] md5data = md5.ComputeHash(data);
            md5.Clear();
            string str = string.Empty;
            for (int i = 0; i < md5data.Length; i++)
            {
                str += md5data[i].ToString("x").PadLeft(2, '0');
            }

            return str;
        }
        #endregion

        #region 对象转换处理

        #region 判断字符串是否为手机号码

        /// <summary>
        /// 判断字符串是否为手机号码
        /// </summary>
        /// <param name="mobilePhoneNumber"></param>
        /// <returns></returns>
        public static bool IsMobile(string mobilePhoneNumber)
        {
            if (mobilePhoneNumber.Length < 11)
            {
                return false;
            }

            //电信手机号码正则
            string dianxin = @"^1[345789][01379]\d{8}$";
            Regex regexDx = new Regex(dianxin);
            //联通手机号码正则
            string liantong = @"^1[345678][01256]\d{8}$";
            Regex regexLt = new Regex(liantong);
            //移动手机号码正则
            string yidong = @"^1[345789][0123456789]\d{8}$";
            Regex regexYd = new Regex(yidong);
            if (regexDx.IsMatch(mobilePhoneNumber) || regexLt.IsMatch(mobilePhoneNumber) || regexYd.IsMatch(mobilePhoneNumber))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region 是否为Int32类型的数字.

        /// <summary>
        /// 判断对象是否为Int32类型的数字.
        /// </summary>
        /// <param name="expression">要验证的对象.</param>
        /// <returns>验证通过为true,否则false.</returns>
        public static bool IsNumeric(string expression)
        {
            if (expression != null)
            {
                string str = expression;
                if (str.Length > 0 && str.Length <= 11 && Regex.IsMatch(str, @"^[-]?[0-9]*[.]?[0-9]*$"))
                {
                    if ((str.Length < 10) || (str.Length == 10 && str[0] == '1') || (str.Length == 11 && str[0] == '-' && str[1] == '1'))
                    {
                        return true;
                    }
                }
            }

            return false;
        }
        #endregion

        /// <summary>
        /// 截取字符串长度，超出部分使用后缀suffix代替，比如abcdevfddd取前3位，后面使用...代替.
        /// </summary>
        /// <param name="orginStr">原字符串.</param>
        /// <param name="length">长度.</param>
        /// <param name="suffix">补位.</param>
        /// <returns>返回截取后的字符串.</returns>
        public static string SubStrAddSuffix(string orginStr, int length, string suffix)
        {
            string ret = orginStr;
            if (orginStr.Length > length)
            {
                ret = orginStr.Substring(0, length) + suffix;
            }

            return ret;
        }

        /// <summary>
        /// 是否为Double类型.
        /// </summary>
        /// <param name="expression">要验证的对象.</param>
        /// <returns>验证通过为true,否则false.</returns>
        public static bool IsDouble(object expression)
        {
            if (expression != null)
            {
                return Regex.IsMatch(expression.ToString(), @"^([0-9])[0-9]*(\.\w*)?$");
            }

            return false;
        }

        /// <summary>
        /// 检测是否符合email格式.
        /// </summary>
        /// <param name="strEmail">要判断的email字符串.</param>
        /// <returns>判断结果.</returns>
        public static bool IsValidEmail(string strEmail)
        {
            return Regex.IsMatch(strEmail, @"^[\w\.]+([-]\w+)*@[A-Za-z0-9-_]+[\.][A-Za-z0-9-_]");
        }

        /// <summary>
        /// 验证是否是邮箱后缀格式.
        /// </summary>
        /// <param name="strEmail">要验证的对象.</param>
        /// <returns>验证通过为true,否则false.</returns>
        public static bool IsValidDoEmail(string strEmail)
        {
            return Regex.IsMatch(strEmail, @"^@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$");
        }

        /// <summary>
        /// 检测是否是正确的Url.
        /// </summary>
        /// <param name="strUrl">要验证的Url.</param>
        /// <returns>判断结果.</returns>
        public static bool IsURL(string strUrl)
        {
            return Regex.IsMatch(strUrl, @"^(http|https)\://([a-zA-Z0-9\.\-]+(\:[a-zA-Z0-9\.&%\$\-]+)*@)*((25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9])\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[1-9]|0)\.(25[0-5]|2[0-4][0-9]|[0-1]{1}[0-9]{2}|[1-9]{1}[0-9]{1}|[0-9])|localhost|([a-zA-Z0-9\-]+\.)*[a-zA-Z0-9\-]+\.(com|edu|gov|int|mil|net|org|biz|arpa|info|name|pro|aero|coop|museum|[a-zA-Z]{1,10}))(\:[0-9]+)*(/($|[a-zA-Z0-9\.\,\?\'\\\+&%\$#\=~_\-]+))*$");
        }

        /// <summary>
        /// 将字符串转换为数组.
        /// </summary>
        /// <param name="str">字符串.</param>
        /// <returns>字符串数组.</returns>
        public static string[] GetStrArray(string str)
        {
            return str.Split(new char[',']);
        }

        /// <summary>
        /// 将数组转换为字符串.
        /// </summary>
        /// <param name="list">要转换的数组.</param>
        /// <param name="speater">分隔符.</param>
        /// <returns>转换后的字符串.</returns>
        public static string GetArrayStr(List<string> list, string speater)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < list.Count; i++)
            {
                if (i == list.Count - 1)
                {
                    sb.Append(list[i]);
                }
                else
                {
                    sb.Append(list[i]);
                    sb.Append(speater);
                }
            }

            return sb.ToString();
        }

        /// <summary>
        /// object型转换为bool型.
        /// </summary>
        /// <param name="expression">要转换的字符串.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的bool类型结果.</returns>
        public static bool StrToBool(object expression, bool defValue)
        {
            if (expression != null)
            {
                return StrToBool(expression, defValue);
            }

            return defValue;
        }

        /// <summary>
        /// string型转换为bool型.
        /// </summary>
        /// <param name="expression">要转换的字符串.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的bool类型结果.</returns>
        public static bool StrToBool(string expression, bool defValue)
        {
            if (expression != null)
            {
                if (string.Compare(expression, "true", true) == 0)
                {
                    return true;
                }
                else if (string.Compare(expression, "false", true) == 0)
                {
                    return false;
                }
            }

            return defValue;
        }

        /// <summary>
        /// 将对象转换为Int32类型.
        /// </summary>
        /// <param name="expression">要转换的字符串.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static int ObjToInt(object expression, int defValue)
        {
            if (expression != null)
            {
                return StrToInt(expression.ToString(), defValue);
            }

            return defValue;
        }

        /// <summary>
        /// 将字符串转换为Int32类型.
        /// </summary>
        /// <param name="expression">要转换的字符串.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static int StrToInt(string expression, int defValue)
        {
            if (string.IsNullOrEmpty(expression) || expression.Trim().Length >= 11 || !Regex.IsMatch(expression.Trim(), @"^([-]|[0-9])[0-9]*(\.\w*)?$"))
            {
                return defValue;
            }

            int rv;
            if (int.TryParse(expression, out rv))
            {
                return rv;
            }

            return Convert.ToInt32(StrToFloat(expression, defValue));
        }

        /// <summary>
        /// Object型转换为int型.
        /// </summary>
        /// <param name="expression">要转换的字符串.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static int ObjToint(object expression, int defValue)
        {
            if (expression != null)
            {
                return StrToint(expression.ToString(), defValue);
            }

            return defValue;
        }

        /// <summary>
        /// string型转换为int型.
        /// </summary>
        /// <param name="expression">要转换的字符串.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static int StrToint(string expression, int defValue)
        {
            if ((expression == null) || (expression.Length > 10))
            {
                return defValue;
            }

            int intValue = defValue;
            if (expression != null)
            {
                bool Isint = Regex.IsMatch(expression, @"^([-]|[0-9])[0-9]*(\.\w*)?$");
                if (Isint)
                {
                    int.TryParse(expression, out intValue);
                }
            }

            return intValue;
        }

        /// <summary>
        /// Object型转换为float型.
        /// </summary>
        /// <param name="expression">要转换的字符串.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static float ObjToFloat(object expression, float defValue)
        {
            if (expression != null)
            {
                return StrToFloat(expression.ToString(), defValue);
            }

            return defValue;
        }

        /// <summary>
        /// string型转换为float型.
        /// </summary>
        /// <param name="expression">要转换的字符串.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static float StrToFloat(string expression, float defValue)
        {
            if ((expression == null) || (expression.Length > 10))
            {
                return defValue;
            }

            float intValue = defValue;
            if (expression != null)
            {
                bool IsFloat = Regex.IsMatch(expression, @"^([-]|[0-9])[0-9]*(\.\w*)?$");
                if (IsFloat)
                {
                    float.TryParse(expression, out intValue);
                }
            }

            return intValue;
        }

        /// <summary>
        /// 将对象转换为日期时间类型.
        /// </summary>
        /// <param name="str">要转换的字符串.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static DateTime StrToDateTime(string str, DateTime defValue)
        {
            if (!string.IsNullOrEmpty(str))
            {
                DateTime dateTime;
                if (DateTime.TryParse(str, out dateTime))
                {
                    return dateTime;
                }
            }

            return defValue;
        }

        /// <summary>
        /// 将对象转换为日期时间类型.
        /// </summary>
        /// <param name="str">要转换的字符串.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static DateTime StrToDateTime(string str)
        {
            return StrToDateTime(str, DateTime.Now);
        }

        /// <summary>
        /// 将对象转换为日期时间类型.
        /// </summary>
        /// <param name="obj">要转换的对象.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static DateTime ObjectToDateTime(object obj)
        {
            return StrToDateTime(obj.ToString());
        }

        /// <summary>
        /// 将对象转换为日期时间类型.
        /// </summary>
        /// <param name="obj">要转换的对象.</param>
        /// <param name="defValue">缺省值.</param>
        /// <returns>转换后的int类型结果.</returns>
        public static DateTime ObjectToDateTime(object obj, DateTime defValue)
        {
            return StrToDateTime(obj.ToString(), defValue);
        }

        /// <summary>
        /// 将对象转换为字符串.
        /// </summary>
        /// <param name="obj">要转换的对象.</param>
        /// <returns>转换后的string类型结果.</returns>
        public static string ObjectToStr(object obj)
        {
            if (obj == null)
            {
                return string.Empty;
            }

            return obj.ToString().Trim();
        }

        /// <summary>
        /// 将对象转换为Int类型.
        /// </summary>
        /// <param name="obj">要转换的对象.</param>
        /// <returns>转换的结果.</returns>
        public static int ObjToInt(object obj)
        {
            if (IsNumber(obj))
            {
                return int.Parse(obj.ToString());
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// 判断对象是否可以转成int型.
        /// </summary>
        /// <param name="obj">要转换的对象.</param>
        /// <returns>转换的结果.</returns>
        public static bool IsNumber(object obj)
        {
            int tmpInt;
            if (obj == null)
            {
                return false;
            }

            if (obj.ToString().Trim().Length == 0)
            {
                return false;
            }

            if (!int.TryParse(obj.ToString(), out tmpInt))
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        #endregion

        #region 分割字符串

        /// <summary>
        /// 分割字符串.
        /// </summary>
        /// <param name="strContent">要转换的对象.</param>
        /// <param name="strSplit">用作分割的字符串.</param>
        /// <returns>转换的结果.</returns>
        public static string[] SplitString(string strContent, string strSplit)
        {
            if (!string.IsNullOrEmpty(strContent))
            {
                if (strContent.IndexOf(strSplit) < 0)
                {
                    return new string[] { strContent };
                }

                return Regex.Split(strContent, Regex.Escape(strSplit), RegexOptions.IgnoreCase);
            }
            else
            {
                return Array.Empty<string>();
            }
        }

        /// <summary>
        /// 分割字符串.
        /// </summary>
        /// <param name="strContent">要转换的对象.</param>
        /// <param name="strSplit">用作分割的字符串.</param>
        /// <param name="count">获取数量.</param>
        /// <returns>转换的结果.</returns>
        public static string[] SplitString(string strContent, string strSplit, int count)
        {
            string[] result = new string[count];
            string[] splited = SplitString(strContent, strSplit);

            for (int i = 0; i < count; i++)
            {
                if (i < splited.Length)
                {
                    result[i] = splited[i];
                }
                else
                {
                    result[i] = string.Empty;
                }
            }

            return result;
        }
        #endregion

        #region 删除最后结尾的一个逗号

        /// <summary>
        /// 删除最后结尾的一个逗号.
        /// </summary>
        /// <param name="str">要处理的字符串.</param>
        /// <returns>转换的结果.</returns>
        public static string DelLastComma(string str)
        {
            if (str.Length < 1)
            {
                return string.Empty;
            }

            return str.Substring(0, str.LastIndexOf(","));
        }
        #endregion

        #region 删除最后结尾的指定字符后的字符

        /// <summary>
        /// 删除最后结尾的指定字符后的字符.
        /// </summary>
        /// <param name="str">要处理的字符串.</param>
        /// <param name="strchar">指定的字符串.</param>
        /// <returns>转换的结果.</returns>
        public static string DelLastChar(string str, string strchar)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            if (str.LastIndexOf(strchar) >= 0 && str.LastIndexOf(strchar) == str.Length - 1)
            {
                return str.Substring(0, str.LastIndexOf(strchar));
            }

            return str;
        }
        #endregion

        #region 生成指定长度的字符串

        /// <summary>
        /// 生成指定长度的字符串,即生成strLong个str字符串.
        /// </summary>
        /// <param name="strLong">生成的长度.</param>
        /// <param name="str">以str生成字符串.</param>
        /// <returns>返回生成的字符串.</returns>
        public static string StringOfChar(int strLong, string str)
        {
            string ReturnStr = string.Empty;
            for (int i = 0; i < strLong; i++)
            {
                ReturnStr += str;
            }

            return ReturnStr;
        }
        #endregion

        #region 生成日期随机码

        /// <summary>
        /// 生成日期随机码.
        /// </summary>
        /// <returns>生成随机数.</returns>
        public static string GetRamCode()
        {
            #region
            return DateTime.Now.ToString("yyyyMMddHHmmssffff");
            #endregion
        }
        #endregion

        #region 生成随机字母或数字

        /// <summary>
        /// 生成随机数字.
        /// </summary>
        /// <param name="length">生成长度</param>
        /// <returns>生成随机数.</returns>
        public static string Number(int length)
        {
            return Number(length, false);
        }

        /// <summary>
        /// 生成随机数字
        /// </summary>
        /// <param name="length">生成长度</param>
        /// <param name="sleep">是否要在生成前将当前线程阻止以避免重复</param>
        /// <returns>生成随机数.</returns>
        public static string Number(int length, bool sleep)
        {
            if (sleep)
            {
                System.Threading.Thread.Sleep(3);
            }

            string result = string.Empty;
            System.Random random = new Random();
            for (int i = 0; i < length; i++)
            {
                result += random.Next(10).ToString();
            }

            return result;
        }

        /// <summary>
        /// 生成随机字母字符串(数字字母混和).
        /// </summary>
        /// <param name="codeCount">待生成的位数.</param>
        /// <returns>生成随机数.</returns>
        public static string GetCheckCode(int codeCount)
        {
            string str = string.Empty;
            int rep = 0;
            long num2 = DateTime.Now.Ticks + rep;
            rep++;
            Random random = new Random(((int)(((ulong)num2) & 0xffffffffL)) | ((int)(num2 >> rep)));
            for (int i = 0; i < codeCount; i++)
            {
                char ch;
                int num = random.Next();
                if ((num % 2) == 0)
                {
                    ch = (char)(0x30 + ((ushort)(num % 10)));
                }
                else
                {
                    ch = (char)(0x41 + ((ushort)(num % 0x1a)));
                }

                str = str + ch.ToString();
            }

            return str;
        }

        /// <summary>
        /// 根据日期和随机码生成订单号.
        /// </summary>
        /// <returns>生成随机数</returns>
        public static string GetOrderNumber(string prefix)
        {
            string num = DateTime.Now.ToString("yyMMddHHmmss"); // yyyyMMddHHmmssms
            return prefix+num + Number(2, true).ToString();
        }
        #endregion

        #region 截取字符长度

        /// <summary>
        /// 截取字符长度
        /// </summary>
        /// <param name="inputString">字符</param>
        /// <param name="len">长度</param>
        /// <returns>生成随机数</returns>
        public static string CutString(string inputString, int len)
        {
            if (string.IsNullOrEmpty(inputString))
            {
                return string.Empty;
            }

            inputString = DropHTML(inputString);
            ASCIIEncoding ascii = new ASCIIEncoding();
            int tempLen = 0;
            string tempString = string.Empty;
            byte[] s = ascii.GetBytes(inputString);
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == 63)
                {
                    tempLen += 2;
                }
                else
                {
                    tempLen += 1;
                }

                try
                {
                    tempString += inputString.Substring(i, 1);
                }
                catch
                {
                    break;
                }

                if (tempLen > len)
                {
                    break;
                }
            }

            // 如果截过则加上半个省略号
            byte[] mybyte = Encoding.Default.GetBytes(inputString);
            if (mybyte.Length > len)
            {
                tempString += "…";
            }

            return tempString;
        }
        #endregion

        #region 清除HTML标记

        /// <summary>
        /// 清除HTML标记
        /// </summary>
        /// <param name="htmlstring">要处理的内容.</param>
        /// <returns>处理后的内容.</returns>
        public static string DropHTML(string htmlstring)
        {
            if (string.IsNullOrEmpty(htmlstring))
            {
                return string.Empty;
            }

            // 删除脚本
            htmlstring = Regex.Replace(htmlstring, @"<script[^>]*?>.*?</script>", string.Empty, RegexOptions.IgnoreCase);

            // 删除HTML
            htmlstring = Regex.Replace(htmlstring, @"<(.[^>]*)>", string.Empty, RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"([\r\n])[\s]+", string.Empty, RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"-->", string.Empty, RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"<!--.*", string.Empty, RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"&(quot|#34);", "\"", RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"&(amp|#38);", "&", RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"&(lt|#60);", "<", RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"&(gt|#62);", ">", RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"&(nbsp|#160);", " ", RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"&(iexcl|#161);", "\xa1", RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"&(cent|#162);", "\xa2", RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"&(pound|#163);", "\xa3", RegexOptions.IgnoreCase);
            htmlstring = Regex.Replace(htmlstring, @"&(copy|#169);", "\xa9", RegexOptions.IgnoreCase);

            htmlstring = Regex.Replace(htmlstring, @"&#(\d+);", string.Empty, RegexOptions.IgnoreCase);
            htmlstring.Replace("<", string.Empty);
            htmlstring.Replace(">", string.Empty);
            htmlstring.Replace("\r\n", string.Empty);
            htmlstring.Replace("&emsp;", string.Empty);
            htmlstring = WebUtility.HtmlEncode(htmlstring).Trim();
            return htmlstring;
        }
        #endregion

        #region 清除HTML标记且返回相应的长度

        /// <summary>
        /// 清除HTML标记且返回相应的长度.
        /// </summary>
        /// <param name="htmlstring">要处理的内容</param>
        /// <param name="strLen">要截取的长度.</param>
        /// <returns>返回处理的结果.</returns>
        public static string DropHTML(string htmlstring, int strLen)
        {
            return CutString(DropHTML(htmlstring), strLen);
        }
        #endregion

        #region TXT代码转换成HTML格式

        /// <summary>
        /// 字符串字符处理.
        /// </summary>
        /// <param name="input">等待处理的字符串.</param>
        /// <returns>处理后的字符串.</returns>
        public static string ToHtml(string input)
        {
            StringBuilder sb = new StringBuilder(input);
            sb.Replace("'", "&apos;");
            sb.Replace("&", "&amp;");
            sb.Replace("<", "&lt;");
            sb.Replace(">", "&gt;");
            sb.Replace("\r\n", "<br />");
            sb.Replace("\n", "<br />");
            sb.Replace("\t", " ");
            sb.Replace(" ", "&nbsp;");
            return sb.ToString();
        }
        #endregion

        #region HTML代码转换成TXT格式

        /// <summary>
        /// HTML代码转换成TXT格式
        /// </summary>
        /// <param name="input">等待处理的字符串</param>
        /// <returns>处理后的字符串</returns>
        public static string ToTxt(string input)
        {
            StringBuilder sb = new StringBuilder(input);
            sb.Replace("&nbsp;", " ");
            sb.Replace("<br>", "\r\n");
            sb.Replace("<br>", "\n");
            sb.Replace("<br />", "\n");
            sb.Replace("<br />", "\r\n");
            sb.Replace("&lt;", "<");
            sb.Replace("&gt;", ">");
            sb.Replace("&amp;", "&");
            return sb.ToString();
        }
        #endregion

        #region 检测是否有Sql危险字符

        /// <summary>
        /// 检测是否有Sql危险字符
        /// </summary>
        /// <param name="str">要判断字符串</param>
        /// <returns>判断结果</returns>
        public static bool IsSafeSqlString(string str)
        {
            return !Regex.IsMatch(str, @"[-|;|,|\/|\(|\)|\[|\]|\}|\{|%|@|\*|!|\']");
        }

        /// <summary>
        /// 检查危险字符
        /// </summary>
        /// <param name="input">要检测的字符串</param>
        /// <returns>处理后的结果</returns>
        public static string Filter(string input)
        {
            if (input == null || input == string.Empty)
            {
                return null;
            }

            string sInput1 = input.ToLower();
            string output = input;
            string pattern = @"*|and|exec|insert|select|delete|update|count|master|truncate|declare|char(|mid(|chr(|'";
            if (Regex.Match(sInput1, Regex.Escape(pattern), RegexOptions.Compiled | RegexOptions.IgnoreCase).Success)
            {
                throw new Exception("字符串中含有非法字符!");
            }
            else
            {
                output = output.Replace("'", "''");
            }

            return output;
        }

        /// <summary>
        /// 检查过滤设定的危险字符.
        /// </summary>
        /// <param name="word">SQL语句 .</param>
        /// <param name="inText">要过滤的字符串.</param>
        /// <returns>如果参数存在不安全字符，则返回true.</returns>
        public static bool SqlFilter(string word, string inText)
        {
            if (inText == null)
            {
                return false;
            }

            foreach (string i in word.Split('|'))
            {
                if ((inText.ToLower().IndexOf(i + " ") > -1) || (inText.ToLower().IndexOf(" " + i) > -1))
                {
                    return true;
                }
            }

            return false;
        }
        #endregion

        #region 过滤特殊字符

        /// <summary>
        /// 过滤特殊字符.
        /// </summary>
        /// <param name="input">要处理的字符串.</param>
        /// <returns>处理后的字符串.</returns>
        public static string Htmls(string input)
        {
            if (input != string.Empty && input != null)
            {
                string ihtml = input.ToLower();
                ihtml = ihtml.Replace("<script", "&lt;script");
                ihtml = ihtml.Replace("script>", "script&gt;");
                ihtml = ihtml.Replace("<%", "&lt;%");
                ihtml = ihtml.Replace("%>", "%&gt;");
                ihtml = ihtml.Replace("<$", "&lt;$");
                ihtml = ihtml.Replace("$>", "$&gt;");
                return ihtml;
            }
            else
            {
                return string.Empty;
            }
        }
        #endregion

        #region 检查是否为IP地址

        /// <summary>
        /// 是否为ip.
        /// </summary>
        /// <param name="ip">要检测的IP地址字段</param>
        /// <returns>检测通过为true,否则false.</returns>
        public static bool IsIP(string ip)
        {
            return Regex.IsMatch(ip, @"^((2[0-4]\d|25[0-5]|[01]?\d\d?)\.){3}(2[0-4]\d|25[0-5]|[01]?\d\d?)$");
        }
        #endregion

        #region 替换指定的字符串

        /// <summary>
        /// 替换指定的字符串
        /// </summary>
        /// <param name="originalStr">原字符串</param>
        /// <param name="oldStr">旧字符串</param>
        /// <param name="newStr">新字符串</param>
        /// <returns>返回处理后的字符串.</returns>
        public static string ReplaceStr(string originalStr, string oldStr, string newStr)
        {
            if (string.IsNullOrEmpty(oldStr))
            {
                return string.Empty;
            }

            return originalStr.Replace(oldStr, newStr);
        }
        #endregion

        #region 显示分页

        /// <summary>
        /// 返回分页页码
        /// </summary>
        /// <param name="pageSize">页面大小</param>
        /// <param name="pageIndex">当前页</param>
        /// <param name="totalCount">总记录数</param>
        /// <param name="linkUrl">链接地址，__id__代表页码</param>
        /// <param name="centSize">中间页码数量</param>
        /// <returns>分页显示数据.</returns>
        public static string OutPageList(int pageSize, int pageIndex, int totalCount, string linkUrl, int centSize)
        {
            // 计算页数
            if (totalCount < 1 || pageSize < 1)
            {
                return string.Empty;
            }

            int pageCount = totalCount / pageSize;
            if (pageCount < 1)
            {
                return string.Empty;
            }

            if (totalCount % pageSize > 0)
            {
                pageCount += 1;
            }

            if (pageCount <= 1)
            {
                return string.Empty;
            }

            StringBuilder pageStr = new StringBuilder();
            string pageId = "__id__";
            string firstBtn = "<a href=\"" + ReplaceStr(linkUrl, pageId, (pageIndex - 1).ToString()) + "\">«上一页</a>";
            string lastBtn = "<a href=\"" + ReplaceStr(linkUrl, pageId, (pageIndex + 1).ToString()) + "\">下一页»</a>";
            string firstStr = "<a href=\"" + ReplaceStr(linkUrl, pageId, "1") + "\">1</a>";
            string lastStr = "<a href=\"" + ReplaceStr(linkUrl, pageId, pageCount.ToString()) + "\">" + pageCount.ToString() + "</a>";

            if (pageIndex <= 1)
            {
                firstBtn = "<span class=\"disabled\">«上一页</span>";
            }

            if (pageIndex >= pageCount)
            {
                lastBtn = "<span class=\"disabled\">下一页»</span>";
            }

            if (pageIndex == 1)
            {
                firstStr = "<span class=\"current\">1</span>";
            }

            if (pageIndex == pageCount)
            {
                lastStr = "<span class=\"current\">" + pageCount.ToString() + "</span>";
            }

            int firstNum = pageIndex - (centSize / 2); // 中间开始的页码
            if (pageIndex < centSize)
            {
                firstNum = 2;
            }

            int lastNum = pageIndex + centSize - ((centSize / 2) + 1); // 中间结束的页码
            if (lastNum >= pageCount)
            {
                lastNum = pageCount - 1;
            }

            pageStr.Append("<span>共" + totalCount + "记录</span>");
            pageStr.Append(firstBtn + firstStr);
            if (pageIndex >= centSize)
            {
                pageStr.Append("<span>...</span>\n");
            }

            for (int i = firstNum; i <= lastNum; i++)
            {
                if (i == pageIndex)
                {
                    pageStr.Append("<span class=\"current\">" + i + "</span>");
                }
                else
                {
                    pageStr.Append("<a href=\"" + ReplaceStr(linkUrl, pageId, i.ToString()) + "\">" + i + "</a>");
                }
            }

            if (pageCount - pageIndex > centSize - (centSize / 2))
            {
                pageStr.Append("<span>...</span>");
            }

            pageStr.Append(lastStr + lastBtn);
            return pageStr.ToString();
        }
        #endregion

        #region URL处理

        /// <summary>
        /// URL字符编码
        /// </summary>
        /// <param name="str">中间页码数量</param>
        /// <returns>分页显示数据.</returns>
        public static string UrlEncode(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            str = str.Replace("'", string.Empty);
            return WebUtility.UrlEncode(str);
        }

        /// <summary>
        /// URL字符解码
        /// </summary>
        /// <param name="str">URL字符.</param>
        /// <returns>分页显示数据.</returns>
        public static string UrlDecode(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            return WebUtility.UrlDecode(str);
        }

        /// <summary>
        /// 组合URL参数
        /// </summary>
        /// <param name="url">页面地址</param>
        /// <param name="keys">参数名称</param>
        /// <param name="values">参数值</param>
        /// <returns>String</returns>
        public static string CombUrlTxt(string url, string keys, params string[] values)
        {
            StringBuilder urlParams = new StringBuilder();
            try
            {
                string[] keyArr = keys.Split(new char[] { '&' });
                for (int i = 0; i < keyArr.Length; i++)
                {
                    if (!string.IsNullOrEmpty(values[i]) && values[i] != "0")
                    {
                        values[i] = UrlEncode(values[i]);
                        urlParams.Append(string.Format(keyArr[i], values) + "&");
                    }
                }

                if (!string.IsNullOrEmpty(urlParams.ToString()) && url.IndexOf("?") == -1)
                {
                    urlParams.Insert(0, "?");
                }
            }
            catch
            {
                return url;
            }

            return url + DelLastChar(urlParams.ToString(), "&");
        }
        #endregion

        #region URL请求数据

        /// <summary>
        /// HTTP POST方式请求数据
        /// </summary>
        /// <param name="url">URL.</param>
        /// <param name="param">POST的数据</param>
        /// <returns>返回请求结果.</returns>
        public static string HttpPost(string url, string param)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.Accept = "*/*";
            request.Timeout = 15000;
            request.AllowAutoRedirect = false;

            StreamWriter requestStream = null;
            WebResponse response = null;
            string responseStr = null;

            try
            {
                requestStream = new StreamWriter(request.GetRequestStream());
                requestStream.Write(param);
                requestStream.Close();

                response = request.GetResponse();
                if (response != null)
                {
                    StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                    responseStr = reader.ReadToEnd();
                    reader.Close();
                }
            }
            finally
            {
                requestStream = null;
                response = null;
            }

            return responseStr;
        }

        /// <summary>
        /// HTTP GET方式请求数据.
        /// </summary>
        /// <param name="url">URL.</param>
        /// <returns>返回请求结果.</returns>
        public static string HttpGet(string url)
        {
            HttpWebRequest request = (HttpWebRequest)HttpWebRequest.Create(url);
            request.Method = "GET";

            // request.ContentType = "application/x-www-form-urlencoded";
            request.Accept = "*/*";
            request.Timeout = 15000;
            request.AllowAutoRedirect = false;

            WebResponse response = null;
            string responseStr = null;

            try
            {
                response = request.GetResponse();

                if (response != null)
                {
                    StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                    responseStr = reader.ReadToEnd();
                    reader.Close();
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                request = null;
                response = null;
            }

            return responseStr;
        }
        #endregion

        #region 操作权限菜单

        /// <summary>
        /// 获取操作权限
        /// </summary>
        /// <returns>权限字典.</returns>
        public static Dictionary<string, string> ActionType()
        {
            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add("Show", "显示");
            dic.Add("View", "查看");
            dic.Add("Add", "添加");
            dic.Add("Edit", "修改");
            dic.Add("Delete", "删除");
            dic.Add("Audit", "审核");
            dic.Add("Reply", "回复");
            dic.Add("Confirm", "确认");
            dic.Add("Cancel", "取消");
            dic.Add("Invalid", "作废");
            dic.Add("Build", "生成");
            dic.Add("Instal", "安装");
            dic.Add("Unload", "卸载");
            dic.Add("Back", "备份");
            dic.Add("Restore", "还原");
            dic.Add("Replace", "替换");
            return dic;
        }
        #endregion

        #region 替换URL

        /// <summary>
        /// 替换扩展名
        /// </summary>
        /// <param name="urlPage">URL.</param>
        /// <param name="staticExtension">扩展名.</param>
        /// <returns>返回处理结果.</returns>
        public static string GetUrlExtension(string urlPage, string staticExtension)
        {
            int indexNum = urlPage.LastIndexOf('.');
            if (indexNum > 0)
            {
                return urlPage.Replace(urlPage.Substring(indexNum), "." + staticExtension);
            }

            return urlPage;
        }

        /// <summary>
        /// 替换扩展名，如没有扩展名替换默认首页
        /// </summary>
        /// <param name="urlPage">URL.</param>
        /// <param name="staticExtension">扩展名.</param>
        /// <param name="defaultVal">默认值.</param>
        /// <returns>返回处理结果.</returns>
        public static string GetUrlExtension(string urlPage, string staticExtension, bool defaultVal)
        {
            int indexNum = urlPage.LastIndexOf('.');
            if (indexNum > 0)
            {
                return urlPage.Replace(urlPage.Substring(indexNum), "." + staticExtension);
            }

            if (defaultVal)
            {
                if (urlPage.EndsWith("/"))
                {
                    return urlPage + "index." + staticExtension;
                }
                else
                {
                    return urlPage + "/index." + staticExtension;
                }
            }

            return urlPage;
        }
        #endregion

        #region  字符串转List<int>

        /// <summary>
        /// 字符串转List
        /// </summary>
        /// <param name="datas">默认值.</param>
        /// <returns>返回处理结果.</returns>
        public static List<int> GetIds(string datas)
        {
            List<int> ids = new List<int>();
            try
            {
                if (!string.IsNullOrWhiteSpace(datas))
                {
                    // 字符串转 List<string>
                    List<string> list = new List<string>(datas.Split(','));

                    // List<string>转换为List<int>
                    ids = list.Select(x => int.Parse(x)).ToList();
                }
            }
            catch (Exception)
            {
                return null;
            }

            return ids;
        }

        #endregion

        #region 获取修改时整合所需的集合

        /// <summary>
        /// 获取修改时整合所需的集合
        /// </summary>
        /// <param name="mapIds">id集合.</param>
        /// <param name="dtoIds">dto集合</param>
        /// <returns>返回需要修改的数据集合</returns>
        public static (List<int> update, List<int> delete) GetExceptList(List<int> mapIds, List<int> dtoIds)
        {
            // 先取交集
            var intersectList = mapIds.Intersect(dtoIds).ToList();

            // 再取差集
            var exceptList = dtoIds.Except(mapIds).ToList();

            // 所需修改id集合
            exceptList.AddRange(intersectList);

            // 取出多余的商品信息
            var mapDeletes = mapIds.Except(exceptList).ToList();
            return (exceptList, mapDeletes);
        }

        #endregion

        #region 根据枚举值来获取单个枚举实体
        /// <summary>
        /// 根据枚举值来获取单个枚举实体
        /// </summary>
        /// <typeparam name="T">枚举</typeparam>
        /// <param name="value">value</param>
        /// <returns></returns>
        public static EnumEntityModel GetEnumberEntity<T>(int value)
        {
            foreach (var e in Enum.GetValues(typeof(T)))
            {
                EnumEntityModel m = new EnumEntityModel();
                object[] objArr = e.GetType().GetField(e.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), true);
                if (objArr != null && objArr.Length > 0)
                {
                    DescriptionAttribute da = objArr[0] as DescriptionAttribute;
                    m.Description = da.Description;
                }
                m.Value = Convert.ToInt32(e);
                m.Title = e.ToString();
                if (value == m.Value)
                {
                    return m;
                }
            }

            return null;
        }
        #endregion

        #region 反射获取枚举的属性注释

        /// <summary>
        /// 反射获取枚举的属性注释.
        /// </summary>
        /// <typeparam name="T">泛型对象.</typeparam>
        /// <param name="value">枚举的值</param>
        /// <returns>结果</returns>
        public static string GetEnumDescription<T>(int value)
            where T : new()
        {
            Type t = typeof(T);
            foreach (var mInfo in t.GetMembers())
            {
                if (mInfo.Name == t.GetEnumName(value))
                {
                    foreach (Attribute attr in Attribute.GetCustomAttributes(mInfo))
                    {
                        if (attr.GetType() == typeof(DescriptionAttribute))
                        {
                            return ((DescriptionAttribute)attr).Description;
                        }
                    }
                }
            }

            return string.Empty;
        }


        /// <summary>
        /// 根据枚举key来获取单个枚举实体的文字描述内容
        /// </summary>
        /// <typeparam name="T">枚举</typeparam>
        /// <param name="key">value</param>
        /// <returns></returns>
        public static string GetEnumDescription<T>(string key)
        {
            Type t = typeof(T);
            foreach (var mInfo in t.GetMembers())
            {
                if (mInfo.Name == key)
                {
                    foreach (Attribute attr in Attribute.GetCustomAttributes(mInfo))
                    {
                        if (attr.GetType() == typeof(DescriptionAttribute))
                        {
                            return ((DescriptionAttribute)attr).Description;
                        }
                    }
                }
            }

            return string.Empty;
        }

        #endregion

        #region 反射获取枚举的属性注释

        /// <summary>
        /// 反射获取枚举的属性注释,
        /// </summary>
        /// <typeparam name="T">泛型对象,</typeparam>
        /// <param name="tField">类型.</param>
        /// <returns>属性注释</returns>
        public static string GetEnumDescription<T>(T tField)
            where T : new()
        {
            var description = string.Empty;

            // 输入的类型
            var inputType = tField.GetType();

            // 目标查找的描述类型
            var descType = typeof(DescriptionAttribute);

            // 输入的字段字符串
            var fieldStr = tField.ToString();

            // 目标字段
            var field = inputType.GetField(fieldStr);

            // 判断描述是否在字段的特性
            var isDefined = field.IsDefined(descType, false);
            if (isDefined)
            {
                // 得到特性信息
                var EnumAttributes = (DescriptionAttribute[])field
                    .GetCustomAttributes(descType, false);
                description = EnumAttributes.FirstOrDefault()?.Description ?? string.Empty;
            }

            return description;
        }

        #endregion

        #region 获取本地话的枚举信息

        /// <summary>
        /// 获取本地话的枚举信息.
        /// </summary>
        /// <param name="em">枚举对象.</param>
        /// <returns>枚举名.枚举类型 </returns>
        public static string SingleEnumLocal(Enum em)
        {
            string name = em.GetType().Name;
            return string.Format("{0}.{1}", name, em.ToString());
        }
        #endregion

        #region 截前后字符(串)

        /// <summary>
        /// 截前后字符(串)
        /// </summary>
        /// <param name="val">原字符串</param>
        /// <param name="str">要截掉的字符串</param>
        /// <param name="all">是否贪婪</param>
        /// <returns>返回处理后的字符串</returns>
        public static string GetCaptureInterceptedText(string val, string str, bool all = false)
        {
            return Regex.Replace(val, @"(^(" + str + ")" + (all ? "*" : string.Empty) + "|(" + str + ")" + (all ? "*" : string.Empty) + "$)", string.Empty);
        }
        #endregion

        #region string 转int数组

        public static long[] StringToLongArray(string str)
        {
            try
            {
                if (string.IsNullOrEmpty(str)) return new long[0];
                if (str.EndsWith(","))
                {
                    str = str.Remove(str.Length - 1, 1);
                }

                var idstrarr = str.Split(',');
                var idintarr = new long[idstrarr.Length];

                for (int i = 0; i < idstrarr.Length; i++)
                {
                    idintarr[i] = Convert.ToInt32(idstrarr[i]);
                }

                return idintarr;
            }
            catch
            {
                return new long[0];
            }
        }
        #endregion

        #region string 转int数组

        public static Guid[] StringToGuidArray(string str)
        {
            try
            {
                if (string.IsNullOrEmpty(str)) return new Guid[0];
                if (str.EndsWith(","))
                {
                    str = str.Remove(str.Length - 1, 1);
                }

                var idstrarr = str.Split(',');
                var idintarr = new Guid[idstrarr.Length];

                for (int i = 0; i < idstrarr.Length; i++)
                {
                    idintarr[i] = Guid.Parse(idstrarr[i]);
                }

                return idintarr;
            }
            catch
            {
                return new Guid[0];
            }
        }
        #endregion

        #region 转换为字节数组
        /// <summary>
        /// 转换为字节数组
        /// </summary>
        /// <param name="fullName">文件物理路径含文件名</param>
        /// <returns>字节数组</returns>
        public static byte[] GetBinaryFile(string? fullName)
        {
            if (File.Exists(fullName))
            {
                FileStream? Fsm = null;
                try
                {
                    Fsm = File.OpenRead(fullName);
                    return ConvertStreamToByteBuffer(Fsm);
                }
                catch
                {
                    return new byte[0];
                }
                finally
                {
                    Fsm?.Close();
                }
            }
            else
            {
                return Array.Empty<byte>();
            }
        }
        #endregion

        #region 流转化为字节数组
        /// <summary>
        /// 流转化为字节数组
        /// </summary>
        /// <param name="theStream">流</param>
        /// <returns>字节数组</returns>
        public static byte[] ConvertStreamToByteBuffer(Stream theStream)
        {
            int bi;
            MemoryStream tempStream = new System.IO.MemoryStream();
            try
            {
                while ((bi = theStream.ReadByte()) != -1)
                {
                    tempStream.WriteByte(((byte)bi));
                }
                return tempStream.ToArray();
            }
            catch
            {
                return new byte[0];
            }
            finally
            {
                tempStream.Close();
            }
        }
        #endregion

        public static Dictionary<K, T> ConvertMap<T, K>(IEnumerable<T> from, Func<T, K> keyFunc)
        {
            if (from == null || !from.Any())
            {
                return new Dictionary<K, T>();
            }
            return from.ToDictionary(keyFunc, x => x);
        }

        #endregion

        #region Utity

        #region 检查当前HTTP请求是否可用

        /// <summary>
        /// 检查当前HTTP请求是否可用
        /// </summary>
        /// <returns>如果可用，则为真；否则为假</returns>
        protected static bool IsRequestAvailable()
        {
            if (_httpContextAccessor?.HttpContext == null)
            {
                return false;
            }

            try
            {
                if (_httpContextAccessor.HttpContext.Request == null)
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }
        #endregion

        #endregion

    }
}