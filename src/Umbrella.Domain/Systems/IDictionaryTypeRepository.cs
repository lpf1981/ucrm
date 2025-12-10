using System;
using System.Threading.Tasks;
using System.Threading;
using Volo.Abp.Domain.Repositories;
using System.Collections.Generic;

namespace Umbrella.Systems
{
    public interface IDictionaryTypeRepository : IRepository<DictionaryType, Guid>
    {
        Task<UmbrellaPagedResult<DictionaryType>> GetPagedListAsync(string keyword, string dicType, int? status, DateTime? startTime, DateTime? endTime, int skipCount, int maxResultCount, string sorting = "", bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获得字典类型详情
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        Task<DictionaryType?> GetAsync(string type);

        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        Task<int> IsExist(Guid? id, string? name,string? type);

    }
}
