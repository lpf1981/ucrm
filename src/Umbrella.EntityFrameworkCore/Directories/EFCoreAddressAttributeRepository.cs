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

namespace Umbrella.Directories
{
    public class EFCoreAddressAttributeRepository : EfCoreRepository<UmbrellaDbContext, AddressAttribute, Guid>, IAddressAttributeRepository
    {
        #region Fields
        private readonly IRepository<AddressAttributeValue, Guid> _addressAttributeValueRepository;
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">地址属性</param>
        /// <param name="addressAttributeValueRepository">地址属性的值</param>
        public EFCoreAddressAttributeRepository(
            IDbContextProvider<UmbrellaDbContext> dbContextProvider,
            IRepository<AddressAttributeValue, Guid> addressAttributeValueRepository,
            IAbpMultiRedisCacheFactory factory)
            : base(dbContextProvider)
        {
            _addressAttributeValueRepository = addressAttributeValueRepository;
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
        public override async Task<AddressAttribute> InsertAsync(AddressAttribute entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.AddressAttributeConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<AddressAttribute> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.AddressAttributeConst.TagList);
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
        public override async Task DeleteAsync(AddressAttribute entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.AddressAttributeConst.TagList, UmbrellaConst.AddressAttributeConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaConst.AddressAttributeConst.TagList, UmbrellaConst.AddressAttributeConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<AddressAttribute, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.AddressAttributeConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.AddressAttributeConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<AddressAttribute, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.AddressAttributeConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.AddressAttributeConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<AddressAttribute> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.AddressAttributeConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.AddressAttributeConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.AddressAttributeConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.AddressAttributeConst.TagList);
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
        public override async Task<AddressAttribute> UpdateAsync(AddressAttribute entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.AddressAttributeConst.TagList, UmbrellaConst.AddressAttributeConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<AddressAttribute> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var updateTasks = entities.Select(c => UmbrellaConst.AddressAttributeConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.AddressAttributeConst.TagList);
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
        public override async Task<AddressAttribute> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.AddressAttributeConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.AddressAttributeConst.Tag(id)]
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
        public override async Task<List<AddressAttribute>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.AddressAttributeConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                 tagSelector: res => [UmbrellaConst.AddressAttributeConst.TagList]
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
        public override async Task<List<AddressAttribute>> GetListAsync(Expression<Func<AddressAttribute, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.AddressAttributeConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                 tagSelector: res => [UmbrellaConst.AddressAttributeConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region  获取所有地址属性

        /// <summary>
        /// 获取所有地址属性
        /// </summary>
        /// <returns>地址属性</returns>
        public async Task<List<AddressAttribute>> GetAllAddressAttributes()
        {
            string cacheKey = UmbrellaConst.AddressAttributeConst.ListCacheKey(string.Empty);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = from aa in await GetQueryableAsync()
                                orderby aa.DisplayOrder, aa.Id
                                select aa;

                    var list = await query.ToListAsync();

                    return list;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.AddressAttributeConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 获取选定的地址属性

        /// <summary>
        /// 获取选定的地址属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>所选地址属性</returns>
        public async Task<List<AddressAttribute>> ParseAddressAttributes(string attributesXml)
        {

            if (string.IsNullOrEmpty(attributesXml))
            {
                return new List<AddressAttribute>();
            }

            string cacheKey = UmbrellaConst.AddressAttributeConst.ListCacheKey(attributesXml);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = from at in await GetQueryableAsync()
                                join aav in await _addressAttributeValueRepository.GetQueryableAsync()
                                on at.Id equals aav.AttributeId
                                where aav.AttributeXml == attributesXml
                                select at;
                    var result = await query.ToListAsync();

                    return result;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.AddressAttributeConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 获取地址属性值

        /// <summary>
        /// 获取地址属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>地址属性值</returns>
        public async Task<List<AddressAttributeValue>> ParseAddressAttributeValues(string attributesXml)
        {
            var values = new List<AddressAttributeValue>();
            if (string.IsNullOrEmpty(attributesXml))
            {
                return values;
            }
            string cacheKey = UmbrellaConst.AddressAttributeValueConst.ListCacheKey(attributesXml);
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var attributes = await ParseAddressAttributes(attributesXml);
                    foreach (var attribute in attributes)
                    {
                        var valuesStr = await ParseValues(attributesXml, attribute.Id);
                        foreach (var valueStr in valuesStr)
                        {
                            if (string.IsNullOrEmpty(valueStr))
                            {
                                continue;
                            }

                            if (!Guid.TryParse(valueStr, out var id))
                            {
                                continue;
                            }

                            var value = await _addressAttributeValueRepository.GetAsync(id);
                            if (value != null)
                            {
                                values.Add(value);
                            }
                        }
                    }

                    return values;
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.AddressAttributeValueConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #region 获取所选地址属性值

        /// <summary>
        /// 获取所选地址属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <param name="addressAttributeId">地址属性标识符</param>
        /// <returns>地址属性值</returns>
        public async Task<List<string>> ParseValues(string attributesXml, Guid addressAttributeId)
        {
            var selectedAddressAttributeValues = new List<string>();
            if (string.IsNullOrEmpty(attributesXml))
            {
                return selectedAddressAttributeValues;
            }

            string cacheKey = UmbrellaConst.AddressAttributeValueConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey("ParseValues", attributesXml, addressAttributeId));
            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var query = (await _addressAttributeValueRepository.GetQueryableAsync()).Where(c => c.AttributeXml == attributesXml && c.AttributeId == addressAttributeId).Select(c => c.AttributeValue);

                    return await query.ToListAsync();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.AddressAttributeValueConst.TagList]
                );
            return cacheValue;


        }
        #endregion

        #endregion
    }
}
