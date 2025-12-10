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
    public class EFCoreAddressRepository : EfCoreRepository<UmbrellaDbContext, AddressInfo, Guid>, IAddressRepository
    {
        #region Fields
        private readonly IAbpMultiRedisCache _cache;
        #endregion

        #region Constructor

        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据库</param>
        public EFCoreAddressRepository(
            IDbContextProvider<UmbrellaDbContext> dbContextProvider,
            IAbpMultiRedisCacheFactory factory)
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
        public override async Task<AddressInfo> InsertAsync(AddressInfo entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.InsertAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.AddressInfoConst.TagList);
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
        public override async Task InsertManyAsync(IEnumerable<AddressInfo> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.InsertManyAsync(entities, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync(UmbrellaConst.AddressInfoConst.TagList);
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
        public override async Task DeleteAsync(AddressInfo entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.DeleteAsync(entity, autoSave, cancellationToken);

            await _cache.RemoveByTagAsync([UmbrellaConst.AddressInfoConst.TagList, UmbrellaConst.AddressInfoConst.Tag(entity.Id)]);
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
            await _cache.RemoveByTagAsync([UmbrellaConst.AddressInfoConst.TagList, UmbrellaConst.AddressInfoConst.Tag(id)]);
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
        public override async Task DeleteAsync(Expression<Func<AddressInfo, bool>> predicate, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken); var items = await GetListAsync(predicate, cancellationToken: cancellationToken);
            await base.DeleteAsync(predicate, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.AddressInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.AddressInfoConst.TagList);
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
        public override async Task DeleteDirectAsync(Expression<Func<AddressInfo, bool>> predicate, CancellationToken cancellationToken = default)
        {
            var ids = await (await GetQueryableAsync()).Where(predicate).Select(x => x.Id).ToListAsync(cancellationToken);
            await base.DeleteDirectAsync(predicate, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.AddressInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.AddressInfoConst.TagList);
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
        public override async Task DeleteManyAsync(IEnumerable<AddressInfo> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var ids = entities.Select(c => c.Id).ToList();
            await base.DeleteManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var removeTasks = ids.Select(id => UmbrellaConst.AddressInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.AddressInfoConst.TagList);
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
            var removeTasks = ids.Select(id => UmbrellaConst.AddressInfoConst.Tag(id)).ToList();
            removeTasks.Add(UmbrellaConst.AddressInfoConst.TagList);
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
        public override async Task<AddressInfo> UpdateAsync(AddressInfo entity, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var result = await base.UpdateAsync(entity, autoSave, cancellationToken);
            await _cache.RemoveByTagAsync([UmbrellaConst.AddressInfoConst.TagList, UmbrellaConst.AddressInfoConst.Tag(entity.Id)]);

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
        public override async Task UpdateManyAsync(IEnumerable<AddressInfo> entities, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            await base.UpdateManyAsync(entities, autoSave, cancellationToken);
            // 清除缓存
            var updateTasks = entities.Select(c => UmbrellaConst.AddressInfoConst.CacheKey(c.Id)).ToList();
            updateTasks.Add(UmbrellaConst.AddressInfoConst.TagList);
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
        public override async Task<AddressInfo> GetAsync(Guid id, bool includeDetails = true, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.AddressInfoConst.CacheKey(id);

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetAsync(id, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.AddressInfoConst.Tag(id)]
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
        public override async Task<List<AddressInfo>> GetListAsync(bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.AddressInfoConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.AddressInfoConst.TagList]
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
        public override async Task<List<AddressInfo>> GetListAsync(Expression<Func<AddressInfo, bool>> predicate, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            string cacheKey = UmbrellaConst.AddressInfoConst.ListCacheKey(SafeCacheKeyGenerator.ToSafeCacheKey(predicate, includeDetails));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return await base.GetListAsync(predicate, includeDetails, cancellationToken);
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.AddressInfoConst.TagList]
                );
            return cacheValue;
        }
        #endregion

        #region 按省/省标识符获取地址总数

        /// <summary>
        /// 按省/市标识符获取地址总数
        /// </summary>
        /// <param name="stateProvinceId">省/市 标签</param>
        /// <returns>地址数量</returns>
        public async Task<int> GetAddressTotalByStateProvinceId(Guid stateProvinceId)
        {
            if (stateProvinceId == Guid.Empty)
            {
                return 0;
            }

            var query = from a in await GetQueryableAsync()
                        where a.ProvinceId == stateProvinceId
                        select a;

            return await query.CountAsync();
        }
        #endregion

        #region 查找一个地址信息

        /// <summary>
        /// 查找一个地址信息
        /// </summary>
        /// <param name="source">数据源</param>
        /// <param name="firstName">名字</param>
        /// <param name="lastName">姓氏</param>
        /// <param name="phoneNumber">电话号码</param>
        /// <param name="email">邮箱</param>
        /// <param name="faxNumber">传真</param>
        /// <param name="company">公司名</param>
        /// <param name="address1">地址1</param>
        /// <param name="address2">地址22</param>
        /// <param name="city">城市</param>
        /// <param name="county">国家</param>
        /// <param name="stateProvinceId">省份</param>
        /// <param name="zipPostalCode">邮编</param>
        /// <param name="countryId">国家ID</param>
        /// <param name="customAttributes">自定义地址属性</param>
        /// <returns>Address</returns>
        public async  Task<AddressInfo> FindAddress(
            List<AddressInfo> source,
            string firstName,
            string phoneNumber,
            string email,
            string faxNumber,
            string address1,
            string address2,
            string city,
            Guid? stateProvinceId,
            string zipPostalCode,
            string customAttributes)
        {
            string cacheKey = UmbrellaConst.AddressInfoConst.CacheKeyByCondition(SafeCacheKeyGenerator.ToSafeCacheKey(source, firstName, phoneNumber, email, faxNumber, address1, address2, city, stateProvinceId, zipPostalCode, customAttributes));

            var cacheValue = await _cache.GetOrAddAsync(
                cacheKey,
                async () =>
                {
                    return source.Find(a => ((string.IsNullOrEmpty(a.Name) && string.IsNullOrEmpty(firstName)) || a.Name == firstName) &&((string.IsNullOrEmpty(a.PhoneNumber) && string.IsNullOrEmpty(phoneNumber)) || a.PhoneNumber == phoneNumber) &&((string.IsNullOrEmpty(a.Email) && string.IsNullOrEmpty(email)) || a.Email == email) &&((string.IsNullOrEmpty(a.FaxNumber) && string.IsNullOrEmpty(faxNumber)) || a.FaxNumber == faxNumber) &&((string.IsNullOrEmpty(a.Address1) && string.IsNullOrEmpty(address1)) || a.Address1 == address1) &&((string.IsNullOrEmpty(a.Address2) && string.IsNullOrEmpty(address2)) || a.Address2 == address2) &&((string.IsNullOrEmpty(a.CityName) && string.IsNullOrEmpty(city)) || a.CityName == city) &&((a.ProvinceId == null && (stateProvinceId == null || stateProvinceId == Guid.Empty)) || (a.ProvinceId != null && a.ProvinceId == stateProvinceId)) &&((string.IsNullOrEmpty(a.ZipPostalCode) && string.IsNullOrEmpty(zipPostalCode)) || a.ZipPostalCode == zipPostalCode) &&((string.IsNullOrEmpty(a.CustomAttributes) && string.IsNullOrEmpty(customAttributes)) || a.CustomAttributes == customAttributes));
                },
                TimeSpan.FromMinutes(UmbrellaConst.CacheMinutes),
                tagSelector: res => [UmbrellaConst.AddressInfoConst.Tag(res.Id)]
                );
            return cacheValue;


        }
        #endregion

        #region 复制地址信息

        /// <summary>
        /// 复制地址信息
        /// </summary>
        /// <param name="address">地址信息</param>
        /// <returns>地址的副本</returns>
        public virtual AddressInfo CloneAddress(AddressInfo address)
        {
            var addr = new AddressInfo
            {
                Name = address.Name,
                Email = address.Email,
                ProvinceId = address.ProvinceId,
                CityId = address.CityId,
                CityName = address.CityName,
                Address1 = address.Address1,
                Address2 = address.Address2,
                ZipPostalCode = address.ZipPostalCode,
                PhoneNumber = address.PhoneNumber,
                FaxNumber = address.FaxNumber,
                CustomAttributes = address.CustomAttributes,
            };

            return addr;
        }
        #endregion

        #endregion
    }
}
