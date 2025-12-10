/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：项目任务分页的映射类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221116
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Projects
* │　类    名：PagedProjectItemsDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Projects
{
    public class PagedProjectItemsDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }

        /// <summary>
        /// 项目ID
        /// </summary>
        public Guid? ProjectId { get; set; }

    }
}
