using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface IDictionaryDataAppService : IApplicationService
    {
        /// <summary>
        /// 分页查询字典项
        /// </summary>
        Task<PagedResultDto<DictionaryDataDto>> GetPagedListAsync(PagedDictionaryDataDto input);

        /// <summary>
        /// 获取全部的字典项
        /// </summary>
        /// <returns></returns>
        Task<List<DictionaryDataDto>> GetListAsync();

        Task<List<DictionaryDataDto>> GetListAsync(int? status,bool includeDetails = false, CancellationToken cancellationToken = default);
        /// <summary>
        /// 创建字典类型
        /// </summary>
        Task<Guid> CreateAsync(CreateDictionaryDataDto input);

        ///// <summary>
        ///// 设置字典明细状态
        ///// </summary>
        //Task SetStatus(Guid dataId, Guid detailId, bool isEnabled);

        /// <summary>
        /// 删除字典
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid input);

        /// <summary>
        /// 更新字典
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(DictionaryDataDto input);

        /// <summary>
        /// 获取字典详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<DictionaryDataDto> GetAsync(Guid id);

        Task<long> GetCountAsync(string keyword);
    }
}
