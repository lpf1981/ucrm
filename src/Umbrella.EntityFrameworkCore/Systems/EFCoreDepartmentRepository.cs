using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Umbrella.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Systems
{
    public class EFCoreDepartmentRepository : EfCoreRepository<UmbrellaDbContext, Department, Guid>, IDepartmentRepository
    {
        #region Fields
        #endregion

        #region Constructor

        public EFCoreDepartmentRepository(IDbContextProvider<UmbrellaDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }
        #endregion

        #region Methods

        #region 
        public async Task<List<Department>> GetListAsync(string name, int? status)
        {
            var query = await GetQueryableAsync();
            return await query.WhereIf(!string.IsNullOrEmpty(name), c => c.DepartmentName.Contains(name))
                   .WhereIf(status.HasValue, c => c.Status == status).ToListAsync();
        }
        #endregion

        #region
        public async Task<Department?> GetByParentIdAndName(Guid parentId, string name)
        {
            return (await GetQueryableAsync()).FirstOrDefault(c => c.ParentId == parentId && c.DepartmentName == name);
        }
        #endregion

        #region
        public async Task<int> GetCountByParentId(Guid parentId)
        {
            return (await GetQueryableAsync()).Count(c => c.ParentId == parentId);
        }
        #endregion

        #region
        public async Task<List<Department>> GetListByParentId(List<Guid> parentIds)
        {
            return (await GetQueryableAsync()).Where(c => parentIds.Contains(c.ParentId.Value)).ToList();
        }
        #endregion

        #region
        public async Task<List<Department>> GetListAsync(List<Guid> ids)
        {
            return (await GetQueryableAsync()).Where(c => ids.Contains(c.Id)).ToList();
        }
        #endregion

        #region
        public async Task<List<Department>> GetListByLeaderUserId(Guid id)
        {
            return (await GetQueryableAsync()).Where(c => c.ParentId== id).ToList();
        }
        #endregion
        #endregion
    }
}
