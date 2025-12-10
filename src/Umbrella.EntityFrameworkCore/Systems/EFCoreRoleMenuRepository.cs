using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Systems
{
    public class EFCoreRoleMenuRepository : EfCoreRepository<UmbrellaDbContext, RoleMenu, Guid>, IRoleMenuRepository
    {
        #region Fields
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        public EFCoreRoleMenuRepository(
            IDbContextProvider<UmbrellaDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory) : base(dbContextProvider)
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
        public override async Task<RoleMenu> InsertAsync(RoleMenu entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.RoleMenuConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<RoleMenu> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.RoleMenuConst.TagList);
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
        public override async Task DeleteAsync(RoleMenu entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.RoleMenuConst.TagList, UmbrellaConst.RoleMenuConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaConst.RoleMenuConst.TagList, UmbrellaConst.RoleMenuConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<RoleMenu, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.RoleMenuConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.RoleMenuConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<RoleMenu, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.RoleMenuConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.RoleMenuConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<RoleMenu> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.RoleMenuConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.RoleMenuConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.RoleMenuConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.RoleMenuConst.TagList);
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
        public override async Task<RoleMenu> UpdateAsync(RoleMenu entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.RoleMenuConst.TagList, UmbrellaConst.RoleMenuConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<RoleMenu> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaConst.RoleMenuConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.RoleMenuConst.TagList);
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
        public override async Task<RoleMenu> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.RoleMenuConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.RoleMenuConst.Tag(id) }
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
        public override async Task<List<RoleMenu>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.RoleMenuConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.RoleMenuConst.TagList }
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
        public override async Task<List<RoleMenu>> GetListAsync(Expression<Func<RoleMenu, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.RoleMenuConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.RoleMenuConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 获取用户组菜单

        /// <summary>
        /// 获取用户组菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<List<RoleMenu>> GetListByRoleId(Guid roleId)
        {
            string cacheKey = UmbrellaConst.RoleMenuConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(roleId));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    return query.Where(c => c.RoleId == roleId).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.RoleMenuConst.TagList }
                );
            return cacheValue;
        }
        #endregion

        #region 根据组ID获取组菜单

        /// <summary>
        /// 根据组ID获取组菜单
        /// </summary>
        /// <param name="roleIds"></param>
        /// <returns></returns>
        public async  Task<List<RoleMenu>> GetListByRoleIds(List<Guid> roleIds)
        {
            string cacheKey = UmbrellaConst.RoleMenuConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey("GetListByRoleIds", roleIds));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    return query.Where(c => roleIds.Contains(c.RoleId)).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.RoleMenuConst.TagList }
                );
            return cacheValue;

        }
        #endregion

        #region 根据组ID获取全部组菜单

        /// <summary>
        /// 根据组ID获取全部组菜单
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public async Task<List<RoleMenu>> GetListByMenuId(Guid menuId)
        {
            string cacheKey = UmbrellaConst.RoleMenuConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey("GetListByMenuId", menuId));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = await GetQueryableAsync();
                    return query.Where(c => c.MenuId == menuId).ToList();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => new[] { UmbrellaConst.RoleMenuConst.TagList }
                );
            return cacheValue;

        }
        #endregion

        #region 删除指定的组下面关联的指定菜单

        /// <summary>
        /// 删除指定的组下面关联的指定菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="menuIds"></param>
        /// <returns></returns>
        public async Task DeleteListByRoleIdAndMenuIds(Guid roleId, List<Guid> menuIds)
        {
            var query = await GetQueryableAsync();
            var ids = query.Where(c => c.RoleId == roleId && menuIds.Contains(c.MenuId)).Select(c => c.Id).ToList();

            var countBefore = await query.CountAsync();
            //await base.DeleteManyAsync(ids);

            await query.Where(x => x.RoleId == roleId && menuIds.Contains(x.MenuId)).ExecuteDeleteAsync();
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.RoleMenuConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.RoleMenuConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 删除菜单和组的关联

        /// <summary>
        /// 删除菜单和组的关联
        /// </summary>
        /// <param name="menuId"></param>
        /// <returns></returns>
        public async Task DeleteListByMenuId(Guid menuId)
        {
            var ids = (await GetQueryableAsync()).Where(c => c.MenuId == menuId).Select(c => c.Id).ToList();
            await base.DeleteAsync(c => c.MenuId == menuId);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.RoleMenuConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.RoleMenuConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 删除组关联的菜单

        /// <summary>
        /// 删除组关联的菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task DeleteListByRoleId(Guid roleId)
        {
            var ids = (await GetQueryableAsync()).Where(c => c.RoleId == roleId).Select(c => c.Id).ToList();
            await base.DeleteAsync(c => c.RoleId == roleId);

            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.RoleMenuConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.RoleMenuConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #region 删除组关联的菜单

        /// <summary>
        /// 删除组关联的菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task DeleteListByRoleIds(List<Guid> roleIds)
        {
            var query = await GetQueryableAsync();
            var ids = query.Where(c => roleIds.Contains(c.RoleId)).Select(c => c.Id).ToList();

            await query.Where(x => ids.Contains(x.RoleId)).ExecuteDeleteAsync();

            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.RoleMenuConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.RoleMenuConst.TagList);
            await _cache.RemoveByTagAsync(removeTasks.ToArray());
        }
        #endregion

        #endregion
    }
}
