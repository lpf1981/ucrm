namespace Umbrella.Social
{
    public class SocialWxQrcodeRequest
    {
        /// <summary>
        /// 页面路径不能携带参数（参数请放在scene字段里）
        /// </summary>
        public string Scene { get; set; }

        /// <summary>
        /// 默认是主页，页面 page，例如 pages/index/index，根路径前不要填加 /，不能携带参数（参数请放在scene字段里），
        /// 如果不填写这个字段，默认跳主页面。scancode_time为系统保留参数，不允许配置
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 二维码宽度
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// 是/否自动配置线条颜色
        /// </summary>
        public bool AutoColor { get; set; }

        /// <summary>
        /// 是/否检查 page 是否存在
        /// </summary>
        public bool CheckPath { get; set; }

        /// <summary>
        /// 是/否需要透明底色
        /// </summary>
        public bool Hyaline { get; set; }
    }
}
