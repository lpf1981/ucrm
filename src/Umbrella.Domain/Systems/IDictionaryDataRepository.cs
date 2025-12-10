using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Systems
{
    public interface IDictionaryDataRepository : IRepository<DictionaryData, Guid>
    {
        Task<DictionaryData?> GetAsync(Guid id,bool includeDetails = true,CancellationToken cancellationToken = default);

        Task<DictionaryData?> FindByCodeAsync(string code,bool includeDetails = true,CancellationToken cancellationToken = default);

        Task<DictionaryData?> FindByDisplayTextAsync(string displayText,bool includeDetails = true,CancellationToken cancellationToken = default);

        Task<UmbrellaPagedResult<DictionaryData>> GetPagedListAsync(string? displayText, string? dicType, int? status, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        Task<long> GetPagingCountAsync(string filter = null, CancellationToken cancellationToken = default);

        Task<List<DictionaryData>> GetListAsync(int? status, bool includeDetails = false, CancellationToken cancellationToken = default);
        //Task Init();
    }
}
