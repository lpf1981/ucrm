/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：电话记录的分页实体
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：PagedCommunicationRecordDto
* └──────────────────────────────────────────────────────────────┘
*/
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 电话记录的分页实体
    /// </summary>
    public class PagedCommunicationRecordDto : PagedResultRequestDto
    {
        public string Keyword { get; set; } = string.Empty;
    }
}
