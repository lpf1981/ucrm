using System;
using System.Threading.Tasks;
using System.Linq;
using Umbrella.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using Umbrella.Enums;
using System.Collections.Generic;
using Volo.Abp.MultiTenancy;
using System.Threading;
using Umbrella.Cache;
using System.Linq.Expressions;
using Umbrella.Directories;
using System.Xml.Linq;

namespace Umbrella.Systems
{
    public class EFCoreMenusRepository : EfCoreRepository<UmbrellaDbContext, Menus, Guid>, IMenusRepository
    {
        #region Fields
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        public EFCoreMenusRepository(ICurrentTenant currentTenant,IDbContextProvider<UmbrellaDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory) : base(dbContextProvider)
        {
            _cache = factory.Create(UmbrellaConst.CacheKey);
        }
        #endregion

        #region Methods

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<Menus> InsertAsync(Menus entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.MenusConst.TagList);
            return result;
        }
        #endregion

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task InsertManyAsync(IEnumerable<Menus> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.MenusConst.TagList);
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteAsync(Menus entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.MenusConst.TagList, UmbrellaConst.MenusConst.Tag(entity.Id)]);
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteAsync(Guid id, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(id, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.MenusConst.TagList, UmbrellaConst.MenusConst.Tag(id)]);
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteAsync(Expression<Func<Menus, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MenusConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MenusConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteDirectAsync(Expression<Func<Menus, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MenusConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MenusConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteManyAsync(IEnumerable<Menus> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MenusConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MenusConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task DeleteManyAsync(IEnumerable<Guid> ids, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteManyAsync(ids, autoSave, cancellationToken);

            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.MenusConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.MenusConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<Menus> UpdateAsync(Menus entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.MenusConst.TagList, UmbrellaConst.MenusConst.Tag(entity.Id)]);

            return result;
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="autoSave"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task UpdateManyAsync(IEnumerable<Menus> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaConst.MenusConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.MenusConst.TagList);
            await _cache.RemoveByTagAsync(updateTasks.ToArray());
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<Menus> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MenusConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MenusConst.Tag(id) }
                );
            return cacheValue;
        }
        #endregion

        #region 获取数据列表

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<List<Menus>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MenusConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MenusConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 获取数据列表

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public override async Task<List<Menus>> GetListAsync(Expression<Func<Menus, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MenusConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MenusConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 查询子菜单数量

        /// <summary>
        /// 查询子菜单数量
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        public async Task<int> SelectCountByParentId(Guid parentId)
        {
            var query = await GetQueryableAsync();
            return query.Count(c => c.ParentId == parentId);
        }
        #endregion

        #region 校验父菜单是否合法

        /// <summary>
        /// 校验父菜单是否合法
        /// </summary>
        /// <param name="parentId">父菜单编号</param>
        /// <param name="childId">当前菜单编号</param>
        /// <returns>1. 不能设置自己为父菜单  2. 父菜单不存在 3. 父菜单必须是 {@link MenuTypeEnum} 菜单类型</returns>
        public async Task<int> ValidateParentRoot(Guid? parentId, Guid? childId)
        {
            if (parentId == null || parentId == Guid.Empty)
            {
                return 0;
            }
            // 不能设置自己为父菜单
            if (parentId==childId)
            {
                return 1;
            }

            var query = await GetQueryableAsync();
            var menu =await query.Where(c=>c.Id == parentId).FirstOrDefaultAsync();
            // 父菜单不存在
            if (menu == null)
            {
                return 2;
            }
            // 父菜单必须是目录或者菜单类型
            if ((int)MenuTypes.Dir!=menu.MenuType
                    && (int)MenuTypes.Memu!=menu.MenuType)
            {
                return 3;
            }

            return 0;
        }
        #endregion

        #region 校验菜单是否合法
        /// <summary>
        /// 校验菜单是否合法
        /// </summary>
        /// <param name="parentId">父菜单编号</param>
        /// <param name="name">名称</param>
        /// <param name="id">当前菜单编号</param>
        /// <returns>1. 已经存在数据 2. ID不能为空</returns>
        public async Task<int> Validate(Guid? parentId, string name, Guid? id,int type)
        {
            var query = await GetQueryableAsync();
            var menu = await query.FirstOrDefaultAsync(c=>c.ParentId ==parentId&& c.Name== name&&c.MenuScopeType == type);
            if (menu == null)
            {
                return 0;
            }
            // 如果 id 为空，说明不用比较是否为相同 id 的菜单
            if (id == Guid.Empty)
            {
                return 2;
            }
            if (menu.Id!=id)
            {
                return 1;
            }
            return 0;
        }
        #endregion

        #region 判断ID是否有数据

        /// <summary>
        /// 判断ID是否有数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> IsExist(Guid id) {

            return (await GetQueryableAsync()).Any(c => c.Id == id);
        }
        #endregion

        #region 获取数据列表

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public async Task<List<Menus>> GetListAsync(string name, int? menuType, int? menuScopeType, int? status)
        {
            string cacheKey = UmbrellaConst.MenusConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(name, menuType, menuScopeType, status));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    query = query.WhereIf(!string.IsNullOrEmpty(name), c => c.Name.Contains(name))
                         .WhereIf(menuType.HasValue, c => c.MenuType == menuType)
                          .WhereIf(menuScopeType.HasValue, c => c.MenuScopeType == menuScopeType)
                        .WhereIf(status.HasValue, c => c.Status == status);
                    return query.ToList();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MenusConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 获取数据列表
        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<Menus>> GetListAsync(List<Guid> ids, MenuTypes? type, MenuScopeTypes? scopeType)
        {
            string cacheKey = UmbrellaConst.MenusConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(ids, type, scopeType));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    query = query.Where(c => ids.Contains(c.Id))
                            .WhereIf(type.HasValue, c => c.MenuType == (int)type)
                            .WhereIf(scopeType.HasValue, c => c.MenuScopeType == (int)scopeType);
                    return query.OrderBy(c => c.SortIndex).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MenusConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 获取数据列表
        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<Menus>> GetListAsync(MenuTypes? type, MenuScopeTypes? scopeType)
        {
            string cacheKey = UmbrellaConst.MenusConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(type, scopeType));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    query = query.WhereIf(type.HasValue, c => c.MenuType == (int)type)
                            .WhereIf(scopeType.HasValue, c => c.MenuScopeType == (int)scopeType);
                    return query.OrderBy(c => c.SortIndex).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MenusConst.TagList }
                );
            return cacheValue;

        }
        #endregion

        #region 分页获取数据
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="name"></param>
        /// <param name="menuType"></param>
        /// <param name="menuScopeType"></param>
        /// <param name="Sorting"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="skipCount"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<UmbrellaPagedResult<Menus>> GetPagedListAsync(string name, int? menuType, int? menuScopeType, int? status, string sorting, int maxResultCount = 10, int skipCount = 0, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.MenusConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(name, menuType, menuScopeType, status, sorting, skipCount, maxResultCount));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var queryable = includeDetails ? await WithDetailsAsync() : await GetDbSetAsync();

                    queryable = queryable
                        .WhereIf(!string.IsNullOrEmpty(name), t => t.Name.Contains(name))
                        .WhereIf(menuType.HasValue, t => t.MenuType == menuType)
                        .WhereIf(menuScopeType.HasValue, t => t.MenuScopeType == menuScopeType)
                        .WhereIf(status.HasValue, t => t.Status == status)
                        .OrderByIf<Menus, IQueryable<Menus>>(!sorting.IsNullOrWhiteSpace(), sorting);

                    var total = queryable.Count();

                    var list = await queryable.PageBy(skipCount, maxResultCount)
                        .ToListAsync(GetCancellationToken(cancellationToken));
                    return new UmbrellaPagedResult<Menus>(total, list);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.MenusConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #endregion
    }
}
