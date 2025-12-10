/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │　描    述：多媒体类型的枚举
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20210619
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Enums
* │　类    名：MimeTypes
* └──────────────────────────────────────────────────────────────┘
*/
namespace Umbrella.Enums
{
    /// <summary>
    /// 用于避免输入错误的MimeType常量集合
    /// 如果需要，Mimetype缺失，请随意添加
    /// </summary>
    public static class MimeTypes
    {
        #region application/*

        /// <summary>
        /// 申请强制下载
        /// </summary>
        public const string ApplicationForceDownload = "application/force-download";

        /// <summary>
        /// Json的应用
        /// </summary>
        public const string ApplicationJson = "application/json";

        /// <summary>
        /// 应用程序清单的json
        /// </summary>
        public const string ApplicationManifestJson = "application/manifest+json";

        /// <summary>
        /// 程序字节流
        /// </summary>
        public const string ApplicationOctetStream = "application/octet-stream";

        /// <summary>
        /// PDF
        /// </summary>
        public const string ApplicationPdf = "application/pdf";

        /// <summary>
        /// RSS xml
        /// </summary>
        public const string ApplicationRssXml = "application/rss+xml";

        /// <summary>
        /// xml
        /// </summary>
        public const string ApplicationXml = "application/xml";

        /// <summary>
        /// application/x-www-form-urlencoded
        /// </summary>
        public const string ApplicationXWwwFormUrlencoded = "application/x-www-form-urlencoded";

        /// <summary>
        /// application/x-zip-co
        /// </summary>
        public const string ApplicationXZipCo = "application/x-zip-co";

        #endregion

        #region image/*

        /// <summary>
        /// image/bmp
        /// </summary>
        public const string ImageBmp = "image/bmp";

        /// <summary>
        /// image/gif
        /// </summary>
        public const string ImageGif = "image/gif";

        /// <summary>
        /// image/jpeg
        /// </summary>
        public const string ImageJpeg = "image/jpeg";

        /// <summary>
        /// image/pjpeg
        /// </summary>
        public const string ImagePJpeg = "image/pjpeg";

        /// <summary>
        /// image/png
        /// </summary>
        public const string ImagePng = "image/png";

        /// <summary>
        /// image/tiff
        /// </summary>
        public const string ImageTiff = "image/tiff";

        #endregion

        #region text/*

        /// <summary>
        /// text/css
        /// </summary>
        public const string TextCss = "text/css";

        /// <summary>
        /// text/csv
        /// </summary>
        public const string TextCsv = "text/csv";

        /// <summary>
        /// text/javascript
        /// </summary>
        public const string TextJavascript = "text/javascript";

        /// <summary>
        /// text/plain
        /// </summary>
        public const string TextPlain = "text/plain";

        /// <summary>
        /// application/vnd.openxmlformats-officedocument.spreadsheetml.sheet
        /// </summary>
        public const string TextXlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        #endregion

        #region

        #endregion
    }
}
