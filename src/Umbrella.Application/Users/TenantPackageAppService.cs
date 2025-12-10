using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class TenantPackageAppService : ApplicationService, ITenantPackageAppService
    {
        #region Fields
        private readonly ITenantPackageRepository _tenantPackageRepository;
        #endregion

        #region Constructor
        public TenantPackageAppService(
            ITenantPackageRepository tenantPackageRepository)
        {
            _tenantPackageRepository = tenantPackageRepository;
        }
        #endregion

        #region Methods

        #region 添加数据
        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<Guid> InstallAsync(CreateTenantPackageDto input)
        {
            // 插入
            var tenantPackage = ObjectMapper.Map<CreateTenantPackageDto, TenantPackage>(input);
            var result = await _tenantPackageRepository.InsertAsync(tenantPackage);
            // 返回
            return result.Id;
        }
        #endregion

        #region 更新

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="input"></param>
        /// <exception cref="Exception"></exception>
        public async Task<bool> UpdateAsync(TenantPackageDto input)
        {
            // 校验存在
            var model = await _tenantPackageRepository.GetAsync(input.Id);
            if (model==null)
            {
                throw new Exception("TENANT_PACKAGE_NOT_EXISTS");
            }
            try
            {
                // 更新
                ObjectMapper.Map(input, model);
                await _tenantPackageRepository.UpdateAsync(model);
                return true;
            }
            catch {
                return false;
            }

        }
        #endregion

        #region 删除

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 校验存在
            if (!await _tenantPackageRepository.IsExist(id))
            {
                throw new Exception("TENANT_PACKAGE_NOT_EXISTS");
            }
            // 校验正在使用
            if (await _tenantPackageRepository.ValidateUsed(id, CurrentTenant.Id))
            {
                throw new Exception("TENANT_PACKAGE_USED");
            }
            try
            {
                // 删除
                await _tenantPackageRepository.DeleteAsync(id);

                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region  获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<TenantPackageDto> GetAsync(Guid id)
        {
            var result = await _tenantPackageRepository.GetAsync(id);
            return ObjectMapper.Map<TenantPackage, TenantPackageDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<TenantPackageDto>> GetPagedListAsync(PagedTenantPackageDto input)
        {
            var result = await _tenantPackageRepository.GetPagedListAsync(input.Name, input.Status, input.Remark, input.StartTime, input.EndTime, input.SkipCount, input.MaxResultCount, input.Sorting, false);
            var list = ObjectMapper.Map<List<TenantPackage>, List<TenantPackageDto>>(result.Items);

            return new PagedResultDto<TenantPackageDto>(result.TotalCount, list);
        }
        #endregion

        #region 根据状态获取数据

        /// <summary>
        /// 根据状态获取数据
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<TenantPackageDto>> GetTenantPackageListByStatus(int status)
        {
            var result = await _tenantPackageRepository.GetListAsync(c => c.Status == status);

            return ObjectMapper.Map<List<TenantPackage>, List<TenantPackageDto>>(result);
        }
        #endregion

        #region 根据ID获取列表

        /// <summary>
        /// 根据ID获取列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<TenantPackageDto>> GetListAsync(List<Guid> ids)
        {
            var result = await _tenantPackageRepository.GetListAsync(c => ids.Contains(c.Id));

            return ObjectMapper.Map<List<TenantPackage>, List<TenantPackageDto>>(result);
        }
        #endregion

        #region 获取套餐名

        /// <summary>
        /// 获取套餐名
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<string> GetPackageNameAsync(Guid id)
        {
            var result = (await _tenantPackageRepository.GetQueryableAsync()).Where(c => c.Id ==id).Select(c=>c.Name).FirstOrDefault();
            return result;
        }
        #endregion

        #endregion
    }
}
