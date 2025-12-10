using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Cache;
using Umbrella.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Identity;

namespace Umbrella.Directories
{
    public class EFCoreUserAddressMappingRepository : EfCoreRepository<UmbrellaDbContext, UserAddressMapping, Guid>, IUserAddressMappingRepository
    {
        #region Fields
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据仓库</param>
        public EFCoreUserAddressMappingRepository(IDbContextProvider<UmbrellaDbContext> dbContextProvider, IAbpMultiRedisCacheFactory factory)
            : base(dbContextProvider)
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
        public override async Task<UserAddressMapping> InsertAsync(UserAddressMapping entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.UserAddressMappingConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<UserAddressMapping> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.UserAddressMappingConst.TagList);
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
        public override async Task DeleteAsync(UserAddressMapping entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.UserAddressMappingConst.TagList, UmbrellaConst.UserAddressMappingConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaConst.UserAddressMappingConst.TagList, UmbrellaConst.UserAddressMappingConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<UserAddressMapping, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.UserAddressMappingConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.UserAddressMappingConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<UserAddressMapping, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.UserAddressMappingConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.UserAddressMappingConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<UserAddressMapping> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.UserAddressMappingConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.UserAddressMappingConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.UserAddressMappingConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.UserAddressMappingConst.TagList);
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
        public override async Task<UserAddressMapping> UpdateAsync(UserAddressMapping entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.UserAddressMappingConst.TagList, UmbrellaConst.UserAddressMappingConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<UserAddressMapping> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            var updateTasks = entities.Select(c => UmbrellaConst.UserAddressMappingConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.UserAddressMappingConst.TagList);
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
        public override async Task<UserAddressMapping> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.UserAddressMappingConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserAddressMappingConst.Tag(id)]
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
        public override async Task<List<UserAddressMapping>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.UserAddressMappingConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserAddressMappingConst.TagList]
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
        public override async Task<List<UserAddressMapping>> GetListAsync(Expression<Func<UserAddressMapping, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.UserAddressMappingConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserAddressMappingConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除客户地址映射记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="address">地址信息</param>
        /// <returns>异步，无返回值</returns>
        public virtual async Task RemoveCustomerAddressAsync(Guid userId, Guid addressId)
        {
            var customer = await (await GetDbContextAsync()).Set<IdentityUser>().FirstOrDefaultAsync(c=>c.Id==userId);
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (await (await GetQueryableAsync())
                .FirstOrDefaultAsync(m => m.AddressId == addressId && m.CustomerId == customer.Id)
                is UserAddressMapping mapping)
            {
                if (customer.GetProperty<Guid>("BillingAddressId") == addressId)
                    customer.SetProperty("BillingAddressId", null);
                if (customer.GetProperty <Guid>("ShippingAddressId") == addressId)
                    customer.SetProperty("ShippingAddressId", null);

                await DeleteAsync(mapping);
            }
        }
        #endregion

        #region 插入客户地址映射记录
        /// <summary>
        /// 插入客户地址映射记录
        /// </summary>
        /// <param name="customer">用户信息</param>
        /// <param name="address">地址信息</param>
        /// <returns>无返回值</returns>
        public virtual async Task InsertCustomerAddressAsync(Guid userId, Guid addressId)
        {
            var customer = await (await GetDbContextAsync()).Set<IdentityUser>().FirstOrDefaultAsync(c => c.Id == userId);
            if (customer is null)
                throw new ArgumentNullException(nameof(customer));

            var address = await (await GetDbContextAsync()).Set<AddressInfo>().FirstOrDefaultAsync(c => c.Id == addressId);
            if (address is null)
                throw new ArgumentNullException(nameof(address));

            if (await (await GetQueryableAsync())
               .FirstOrDefaultAsync(m => m.AddressId == address.Id && m.CustomerId == customer.Id)
               is null)
            {
                var mapping = new UserAddressMapping
                {
                    AddressId = address.Id,
                    CustomerId = customer.Id,
                    TenantId = customer.TenantId,
                };

                await InsertAsync(mapping);
            }
        }
        #endregion

        #region 获取映射到客户的地址列表
        /// <summary>
        /// 获取映射到客户的地址列表
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <returns>
        /// 异步，返回地址列表
        /// </returns>
        public virtual async Task<List<AddressInfo>> GetAddressesByCustomerIdAsync(Guid customerId)
        {
            string cacheKey = UmbrellaConst.UserAddressMappingConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(customerId));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var addressQuery = (await GetDbContextAsync()).Set<AddressInfo>();
                    var query = from address in addressQuery
                                join cam in await GetQueryableAsync() on address.Id equals cam.AddressId
                                where cam.CustomerId == customerId
                                select address;

                    return await query.ToListAsync();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserAddressMappingConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 获取映射到客户的地址
        /// <summary>
        /// 获取映射到客户的地址
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="addressId">地址ID</param>
        /// <returns>
        /// 异步，返回地址信息
        /// </returns>
        public virtual async Task<AddressInfo> GetCustomerAddressAsync(Guid customerId, Guid addressId)
        {
            if (customerId == Guid.Empty || addressId == Guid.Empty)
                return null;

            string cacheKey = UmbrellaConst.UserAddressMappingConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(customerId, addressId));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    var addressQuery = (await GetDbContextAsync()).Set<AddressInfo>();
                    var query = from address in addressQuery
                                join cam in await GetQueryableAsync() on address.Id equals cam.AddressId
                                where cam.CustomerId == customerId && address.Id == addressId
                                select address;

                    return await query.FirstOrDefaultAsync();
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.UserAddressMappingConst.TagList]
                );
            return cacheValue;

        }
        #endregion

        #region 获取客户帐单地址
        /// <summary>
        /// 获取客户帐单地址
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="billingAddressId">账单ID</param>
        /// <returns>
        /// 异步，返回地址信息
        /// </returns>
        public virtual async Task<AddressInfo> GetCustomerBillingAddressAsync(Guid userId,Guid billingAddressId)
        {
            if (userId ==Guid.Empty || billingAddressId == Guid.Empty)
                throw new ArgumentNullException("");

            return await GetCustomerAddressAsync(userId, billingAddressId);
        }
        #endregion

        #region 获取客户快递地址
        /// <summary>
        /// 获取客户快递地址
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="shippingAddressId">快递地址</param>
        /// <returns>
        /// 异步，返回地址信息
        /// </returns>
        public virtual async Task<AddressInfo> GetCustomerShippingAddressAsync(Guid userId, Guid shippingAddressId)
        {
            if (userId == Guid.Empty || shippingAddressId == Guid.Empty)
                throw new ArgumentNullException("");

            return await GetCustomerAddressAsync(userId, shippingAddressId);
        }

        #endregion

        #endregion
    }
}
