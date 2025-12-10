/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │　描    述：图片信息的分页实体
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library
* │　类    名：PagedPictureDto
* └──────────────────────────────────────────────────────────────┘
*/
using Volo.Abp.Application.Dtos;

namespace Umbrella.Library
{
    /// <summary>
    /// 图片信息的分页实体
    /// </summary>
    public class PagedPictureDto : PagedResultRequestDto
    {
        /// <summary>
        /// 虚拟路径
        /// </summary>
        public string VirtualPath { get; set; }
    }
}
