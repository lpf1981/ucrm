using System;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface ITemplateAppService : IApplicationService
    {
        /// <summary>
        /// 创建装修模板
        /// </summary>
        /// <param name="input">创建信息</param>
        /// <returns>编号</returns>
        Task<Guid> CreateAsync(CreateTemplateDto input);

        /// <summary>
        /// 更新装修模板
        /// </summary>
        /// <param name="input">更新信息</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateAsync(TemplateDto input);

        /// <summary>
        /// 删除装修模板
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获得装修模板
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>装修模板</returns>
        Task<TemplateDto> GetAsync(Guid id);

        /// <summary>
        /// 获得装修模板分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>装修模板分页</returns>
        Task<PagedResultDto<TemplateDto>> GetPagedListAsync(PagedTemplateDto input);

        /// <summary>
        /// 使用装修模板
        /// </summary>
        /// <param name="id">编号</param>
        Task<bool> UseTemplate(Guid id);

        /// <summary>
        /// 更新装修模板属性
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="property">属性</param>
        /// <returns>成功返回True,否则False</returns>
        Task<bool> UpdateTemplateProperty(Guid id, string property);

        /// <summary>
        /// 获取第一条使用过的记录
        /// </summary>
        /// <returns>返回记录</returns>
        Task<TemplateDto> GetUsedTemplate(SystemTypes type);
    }
}
