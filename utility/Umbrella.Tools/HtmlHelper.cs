/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：Html工具类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200721
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Tools
* │　类    名：HtmlHelper
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Umbrella.Tools
{
    /// <summary>
    /// Html工具类
    /// </summary>
    public class HtmlHelper
    {
        #region Fields

        private static readonly Regex _paragraphStartRegex = new Regex("<p>", RegexOptions.IgnoreCase);
        private static readonly Regex _paragraphEndRegex = new Regex("</p>", RegexOptions.IgnoreCase);

        #endregion

        #region Utilities

        private static string EnsureOnlyAllowedHtml(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            const string allowedTags = "br,hr,b,i,u,a,div,ol,ul,li,blockquote,img,span,p,em,strong,font,pre,h1,h2,h3,h4,h5,h6,address,cite";

            var m = Regex.Matches(text, "<.*?>", RegexOptions.IgnoreCase);
            for (var i = m.Count - 1; i >= 0; i--)
            {
                var tag = text.Substring(m[i].Index + 1, m[i].Length - 1).Trim().ToLower();

                if (!IsValidTag(tag, allowedTags))
                {
                    text = text.Remove(m[i].Index, m[i].Length);
                }
            }

            return text;
        }

        private static bool IsValidTag(string tag, string tags)
        {
            var allowedTags = tags.Split(',');
            if (tag.IndexOf("javascript", StringComparison.InvariantCultureIgnoreCase) >= 0) return false;
            if (tag.IndexOf("vbscript", StringComparison.InvariantCultureIgnoreCase) >= 0) return false;
            if (tag.IndexOf("onclick", StringComparison.InvariantCultureIgnoreCase) >= 0) return false;

            var endchars = new[] { ' ', '>', '/', '\t' };

            var pos = tag.IndexOfAny(endchars, 1);
            if (pos > 0)
            {
                tag = tag.Substring(0, pos);
            }

            if (tag[0] == '/') tag = tag.Substring(1);

            foreach (var aTag in allowedTags)
            {
                if (tag == aTag) return true;
            }

            return false;
        }

        #endregion

        #region Methods

        #region 设置文本格式
        /// <summary>
        /// 设置文本格式
        /// </summary>
        /// <param name="text">文本</param>
        /// <param name="stripTags">指示是否删除标记的值</param>
        /// <param name="convertPlainTextToHtml">指示是否允许将纯文本转为HTML的值</param>
        /// <param name="allowHtml">指示是否允许使用HTML的值</param>
        /// <param name="allowBBCode">指示是否允许BBCode的值</param>
        /// <param name="resolveLinks">指示是否解析链接的值</param>
        /// <param name="addNoFollowTag">指示是否添加“noFollow”标记的值</param>
        /// <returns>格式化文本</returns>
        public static string FormatText(string text, bool stripTags,
            bool convertPlainTextToHtml, bool allowHtml,
            bool allowBBCode, bool resolveLinks, bool addNoFollowTag)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            try
            {
                if (stripTags)
                {
                    text = StripTags(text);
                }

                text = allowHtml ? EnsureOnlyAllowedHtml(text) : WebUtility.HtmlEncode(text);

                if (convertPlainTextToHtml)
                {
                    text = ConvertPlainTextToHtml(text);
                }

                //if (allowBBCode)
                //{
                //    text = BBCodeHelper.FormatText(text, true, true, true, true, true, true, true);
                //}

                //if (resolveLinks)
                //{
                //    text = ResolveLinksHelper.FormatText(text);
                //}

                if (addNoFollowTag)
                {
                    //add noFollow tag. not implemented
                }
            }
            catch (Exception exc)
            {
                text = $"Text cannot be formatted. Error: {exc.Message}";
            }

            return text;
        }
        #endregion

        #region  带格式标签
        /// <summary>
        /// 带格式标签
        /// </summary>
        /// <param name="text">文本</param>
        /// <returns>格式化文本</returns>
        public static string StripTags(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            text = Regex.Replace(text, @"(>)(\r|\n)*(<)", "><");
            text = Regex.Replace(text, "(<[^>]*>)([^<]*)", "$2");
            text = Regex.Replace(text, "(&#x?[0-9]{2,4};|&quot;|&amp;|&nbsp;|&lt;|&gt;|&euro;|&copy;|&reg;|&permil;|&Dagger;|&dagger;|&lsaquo;|&rsaquo;|&bdquo;|&rdquo;|&ldquo;|&sbquo;|&rsquo;|&lsquo;|&mdash;|&ndash;|&rlm;|&lrm;|&zwj;|&zwnj;|&thinsp;|&emsp;|&ensp;|&tilde;|&circ;|&Yuml;|&scaron;|&Scaron;)", "@");

            return text;
        }
        #endregion

        #region 替换定位文本
        /// <summary>
        /// 替换定位文本（从以下URL中删除标记<a href=“http://example.com“>Name</a>，只输出字符串“Name”）
        /// </summary>
        /// <param name="text">文本</param>
        /// <returns>格式化文本</returns>
        public static string ReplaceAnchorTags(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            text = Regex.Replace(text, @"<a\b[^>]+>([^<]*(?:(?!</a)<[^<]*)*)</a>", "$1", RegexOptions.IgnoreCase);
            return text;
        }
        #endregion

        #region 将纯文本转换为HTML
        /// <summary>
        /// 将纯文本转换为HTML
        /// </summary>
        /// <param name="text">文本</param>
        /// <returns>格式化文本</returns>
        public static string ConvertPlainTextToHtml(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            text = text.Replace("\r\n", "<br />");
            text = text.Replace("\r", "<br />");
            text = text.Replace("\n", "<br />");
            text = text.Replace("\t", "&nbsp;&nbsp;");
            text = text.Replace("  ", "&nbsp;&nbsp;");

            return text;
        }
        #endregion

        #region 将HTML转换为纯文本
        /// <summary>
        /// 将HTML转换为纯文本
        /// </summary>
        /// <param name="text">文本</param>
        /// <param name="decode">指示是否解码文本的值</param>
        /// <param name="replaceAnchorTags">一个值，指示是否替换定位文本（从URL中删除标记<A href=“http://example.com“>Name</a>，只输出字符串“Name”</param>
        /// <returns>格式化文本</returns>
        public static string ConvertHtmlToPlainText(string text,
            bool decode = false, bool replaceAnchorTags = false)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            if (decode)
                text = WebUtility.HtmlDecode(text);

            text = text.Replace("<br>", "\n");
            text = text.Replace("<br >", "\n");
            text = text.Replace("<br />", "\n");
            text = text.Replace("&nbsp;&nbsp;", "\t");
            text = text.Replace("&nbsp;&nbsp;", "  ");

            if (replaceAnchorTags)
                text = ReplaceAnchorTags(text);

            return text;
        }
        #endregion

        #region 将文本转换为段落
        /// <summary>
        /// 将文本转换为段落
        /// </summary>
        /// <param name="text">文本</param>
        /// <returns>格式化文本</returns>
        public static string ConvertPlainTextToParagraph(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            text = _paragraphStartRegex.Replace(text, string.Empty);
            text = _paragraphEndRegex.Replace(text, "\n");
            text = text.Replace("\r\n", "\n").Replace("\r", "\n");
            text = text + "\n\n";
            text = text.Replace("\n\n", "\n");
            var strArray = text.Split('\n');
            var builder = new StringBuilder();
            foreach (var str in strArray)
            {
                if (str != null && str.Trim().Length > 0)
                {
                    builder.AppendFormat("<p>{0}</p>\n", str);
                }
            }

            return builder.ToString();
        }
        #endregion

        #region 去除富文本中的HTML标签
        /// <summary>
        /// 去除富文本中的HTML标签
        /// </summary>
        /// <param name="html"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string ReplaceHtmlTag(string html, int length = 0)
        {
            string strText = System.Text.RegularExpressions.Regex.Replace(html, "<[^>]+>", "");
            strText = System.Text.RegularExpressions.Regex.Replace(strText, "&[^;]+;", "");

            if (length > 0 && strText.Length > length)
                return strText.Substring(0, length);

            return strText;
        }
        #endregion

        #region 截取字符长度

        /// <summary>
        /// 截取字符长度
        /// </summary>
        /// <param name="inputString">字符</param>
        /// <param name="len">长度</param>
        public static string CutString(string? inputString, int len)
        {
            if (inputString == null) return string.Empty;
            string newString = string.Empty;
            inputString = ReplaceHtmlTag(inputString);
            if (inputString.Length <= len)
            {
                newString = inputString;
            }
            else
            {
                if (inputString.Length > 3)
                {
                    newString = inputString.Substring(0, len - 3) + "...";
                }
                else
                {
                    newString = inputString.Substring(0, len);
                }

            }
            return newString;
        }
        #endregion

        #endregion
    }
}
