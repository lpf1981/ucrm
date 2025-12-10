namespace Umbrella.Models.Social
{
    public class SocialWxaSubscribeMessageDto
    {
        public string AccessToken { get; set; }
        public string OpenId { get; set; }
        public string TemplateId { get; set; }
        public string Page { get; set; }
        public string FormId { get; set; }
        public object Data { get; set; }
    }
}
