using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface ITemplatePageAppService : IApplicationService
    {
        /// <summary>
        /// 创建装修页面
        /// </summary>
        /// <param name="input">创建信息</param>
        /// <returns>编号</returns>
        Task<Guid> CreateAsync(CreateTemplatePageDto input);

        /// <summary>
        /// 更新装修页面
        /// </summary>
        /// <param name="input">更新信息</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateAsync(TemplatePageDto input);

        /// <summary>
        /// 删除装修页面
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获得装修页面
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>装修页面</returns>
        Task<TemplatePageDto> GetAsync(Guid id);

        /// <summary>
        /// 获得装修页面列表
        /// </summary>
        /// <param name="ids">编号</param>
        /// <returns>装修页面列表</returns>

        Task<List<TemplatePageDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 获得装修页面分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>装修页面分页</returns>
        Task<PagedResultDto<TemplatePageDto>> GetPagedListAsync(PagedTemplatePageDto input);

        /// <summary>
        /// 获得模板所属的页面列表
        /// </summary>
        /// <param name="templateId">模板编号</param>
        /// <returns>装修页面列表</returns>
        Task<List<TemplatePageDto>> GetPageByTemplateId(Guid templateId);

        /// <summary>
        /// 更新装修页面属性
        /// </summary>
        /// <param name="id">页面ID</param>
        /// <param name="property">属性</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdatePageProperty(Guid id, string property);
    }
}
