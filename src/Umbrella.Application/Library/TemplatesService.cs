/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │　描    述：模板的业务逻辑类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200428
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library.Services
* │　类    名：TemplatesService
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Library
{
    /// <summary>
    /// 模板的业务逻辑类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class TemplatesService : CrudAppService<LibraryTemplates, TemplatesDto, Guid, PagedTemplatesDto,
        CreateTemplatesDto, TemplatesDto>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">模板</param>
        public TemplatesService(IRepository<LibraryTemplates, Guid> repository)
            : base(repository)
        {
        }
    }
}
