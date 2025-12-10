using System.Collections.Generic;

namespace Umbrella.Social
{
    public class WxTemplateInfo
    {
        /// <summary>
        ///  模板id，发送小程序模板消息时所需
        /// </summary>
        public string Template_id { get; set; }

        /// <summary>
        ///  模板标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 模板内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 模板内容示例
        /// </summary>
        public string Example { get; set; }
    }

    public class TemplateListResponse
    {
        public int errcode { get; set; }
        public string errmsg { get; set; }
        public List<WxTemplateInfo> template_list { get; set; }
    }
}
