using System;
using System.Collections.Generic;

namespace Umbrella.Models
{
    public class CaptchaRequest
    {
        public string CaptchaId { get; set; }
        public string ProjectCode { get; set; }
        public string CaptchaType { get; set; }
        public string CaptchaOriginalPath { get; set; }
        public string CaptchaFontType { get; set; }
        public int CaptchaFontSize { get; set; }
        public string SecretKey { get; set; }
        public string OriginalImageBase64 { get; set; }
        public PointVO point { get; set; }
        public string SawImageBase64 { get; set; }
        public List<string> WordList { get; set; }
        //public List<Point> PointList { get; set; }
        public string PointJson { get; set; }
        public string Token { get; set; }
        public Boolean result = false;
        public string CaptchaVerification { get; set; }
        public string ClientUid { get; set; }
        public long Ts { get; set; }
        public string BrowserInfo { get; set; }
    }
}
