using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public interface IDictionaryTypeAppService
    {
        /// <summary>
        /// 分页查询字典项明细
        /// </summary>
        Task<PagedResultDto<DictionaryTypeDto>> GetPagedListAsync(
            PagedDictionaryTypeDto input);

        /// <summary>
        /// 新增字典明细
        /// </summary>
        Task<Guid?> CreateAsync(CreateDictionaryTypeDto input);

        /// <summary>
        /// 更新字典明细
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(DictionaryTypeDto input);

        /// <summary>
        /// 删除字典明细
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid input);

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<DictionaryTypeDto> GetAsync(Guid input);

        Task<List<DictionaryTypeDto>> GetListAsync();
    }
}
