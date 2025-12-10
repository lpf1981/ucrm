using Volo.Abp.Application.Dtos;

namespace Umbrella.Social
{
    public class PagedSocialClientDto : PagedResultRequestDto
    {
        /// <summary>
        /// 应用名
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 社交平台的类型
        /// </summary>
        public int? SocialType { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public int? UserType { get; set; }

        /// <summary>
        /// 客户端编号
        /// </summary>
        public string? ClientId { get; set; }

        public string? Sorting { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }
    }
}
