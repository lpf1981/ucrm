namespace Umbrella.Enums
{
    public enum SocialTypes
    {
        /// <summary>
        /// Gitee
        /// <a href="https://gitee.com/api/v5/oauth_doc#/">接入文档</a>
        /// </summary>

        GITEE =10,

        /// <summary>
        /// 钉钉
        /// <a href="https://developers.dingtalk.com/document/app/obtain-identity-credentials">接入文档</a>
        /// </summary>
        DINGTALK=20,

        /// <summary>
        /// 企业微信
        /// <a href="https://xkcoding.com/2019/08/06/use-justauth-integration-wechat-enterprise.html">接入文档</a>
        /// </summary>
        WECHAT_ENTERPRISE =30,

        /// <summary>
        /// 微信公众平台 - 移动端 H5
        /// <a href="https://www.cnblogs.com/juewuzhe/p/11905461.html">接入文档</a>
        /// </summary>
        WECHAT_MP =31,

        /// <summary>
        /// 微信开放平台 - 网站应用 PC 端扫码授权登录
        /// <a href="https://justauth.wiki/guide/oauth/wechat_open/#_2-申请开发者资质认证">接入文档</a>
        /// </summary>
        WECHAT_OPEN =32,

        /// <summary>
        /// 微信小程序
        /// <a href="https://developers.weixin.qq.com/miniprogram/dev/framework/open-ability/login.html">接入文档</a>
        /// </summary>
        WECHAT_MINI_APP=34,
    }
}
