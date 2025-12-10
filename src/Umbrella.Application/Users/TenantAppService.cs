using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Systems;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.TenantManagement;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class VoloTenantAppService : ApplicationService, IVoloTenantAppService
    {
        #region Fields
        private readonly ITenantAppService _tenantAppService;
        private readonly ITenantRepository _tenantRepository;
        private readonly IRepository<Tenant> _baseTenantRepository;
        private readonly ITenantExtendedRepository _tenantExtendedRepository;
        private readonly ITenantPackageAppService _tenantPackageAppService;
        private readonly IRoleMenuAppService _roleMenuAppService;
        private readonly IMenusAppService _menusAppService;
        private readonly IRolePermissionAppService _rolePermissionAppService;
        private readonly IIdentityRoleRepository _roleRepository;
        #endregion

        #region Constructor
        public VoloTenantAppService(
            ITenantAppService tenantAppService,
            ITenantRepository tenantRepository,
            IRepository<Tenant> baseTenantRepository,
            ITenantExtendedRepository tenantExtendedRepository,
            ITenantPackageAppService tenantPackageAppService,
            IRoleMenuAppService roleMenuAppService,
            IMenusAppService menusAppService,
            IRolePermissionAppService rolePermissionAppService,
            IIdentityRoleRepository roleRepository)
        {
            _tenantAppService = tenantAppService;
            _tenantRepository = tenantRepository;
            _baseTenantRepository = baseTenantRepository;
            _tenantExtendedRepository = tenantExtendedRepository;
            _tenantPackageAppService = tenantPackageAppService;
            _roleMenuAppService = roleMenuAppService;
            _menusAppService = menusAppService;
            _rolePermissionAppService = rolePermissionAppService;
            _roleRepository = roleRepository;
        }
        #endregion

        #region Methods

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>

        public virtual async Task<PagedResultDto<TenantListModel>> GetPagedListAsync(PagedTenantDto input)
        {
            var result = await _tenantExtendedRepository.GetPagedListAsync(input.Name, input.SkipCount, input.MaxResultCount, false);

            return new PagedResultDto<TenantListModel>(result.TotalCount, result.Items);
        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public virtual async Task<List<TenantInfoDto>> GetListAsync(List<Guid> ids)
        {
            var tenants = await _baseTenantRepository.GetListAsync(c => ids.Contains(c.Id));

            List<TenantInfoDto> list = new List<TenantInfoDto>();
            foreach (var m in tenants)
            {
                list.Add(await GetExtended(m));
            }
            return list;
        }
        #endregion

        #region 根据标准化名称获取租户

        /// <summary>
        /// 根据标准化名称获取租户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [AllowAnonymous]
        public virtual async Task<TenantInfoDto> FindTenantByNormailizedNameAsync(string input)
        {
            var result = (await _baseTenantRepository.GetQueryableAsync()).Where(c => c.Name == input).FirstOrDefault();
            TenantInfoDto ten = await GetExtended(result);
            return ten;
        }
        #endregion

        #region 获取租户信息

        /// <summary>
        /// 获取租户信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<TenantInfoDto> GetAsync(Guid input)
        {
            var result = await _tenantRepository.GetAsync(input);
            var tenant = await GetExtended(result);

            return tenant;
        }
        #endregion

        #region 添加租户

        /// <summary>
        /// 添加租户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public virtual async Task<TenantDto> CreateAsync(CreateTenantDto input)
        {
            try
            {
                // 校验租户名称是否重复
                await ValidTenantNameDuplicate(input.Name, null);
                // 校验租户域名是否重复
                await ValidTenantWebsiteDuplicate(input.Domain, null);
                // 校验套餐被禁用
                var tenantPackage = await _tenantPackageAppService.GetAsync(input.PackageId);

                // 创建租户
                var dto = new TenantCreateDto
                {
                    AdminEmailAddress = "manager@admin.com",
                    Name = input.Name,
                    AdminPassword = input.Password
                };
                //dto.AdminPassword = _passwordHasher.HashPassword(null, input.Password);
                var tenant = await _tenantAppService.CreateAsync(dto);

                await _tenantExtendedRepository.InsertAsync(new TenantExtended
                {
                    ContactMobile = input.ContactMobile,
                    ContactName = input.ContactName,
                    AccountLimit = input.AccountCount,
                    Domain = input.Domain,
                    ExpireTime = input.ExpireTime,
                    PackageId = input.PackageId,
                    Status = input.Status,
                    TenantId = tenant.Id
                });
                using (CurrentTenant.Change(tenant.Id))
                {
                    var role = await _roleRepository.FindByNormalizedNameAsync("ADMIN");
                    //添加租户套餐关联的菜单
                    await _roleMenuAppService.AssignRoleMenu(role.Id, tenantPackage.MenuIds);
                    var permission =await _menusAppService.GetListAsync(tenantPackage.MenuIds, null, null);
                    await _rolePermissionAppService.AssignPermissionsToRoleAsync(role.Id, permission.Where(c => !string.IsNullOrEmpty(c.Permission)).Select(c => c.Permission).ToList());
                }
                return tenant;

            }
            catch (Exception ex)
            {
            }
            return null;
        }
        #endregion

        #region 更新租户

        /// <summary>
        /// 更新租户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        //[Authorize(policy: TenantManagementPermissions.Tenants.Update)]
        public virtual async Task<TenantDto> UpdateAsync(UpdateTenantDto input)
        {
            var request = new TenantUpdateDto()
            {
                Name = input.Name.Trim(),
            };

            var extend = await _tenantExtendedRepository.FirstOrDefaultAsync(c => c.TenantId == input.Id);
            if (extend == null)
            {
                extend = new TenantExtended();
                extend.TenantId = input.Id;
                extend.ContactMobile = input.ContactMobile;
                extend.PackageId = input.PackageId.Value;
                extend.ContactName = input.ContactName;
                extend.AccountLimit = input.AccountCount;
                extend.Domain = input.Domain;
                extend.ExpireTime = input.ExpireTime.Value;
                extend = await _tenantExtendedRepository.InsertAsync(extend);
            }
            else
            {
                extend.ContactMobile = input.ContactMobile;
                extend.ContactName = input.ContactName;
                extend.PackageId = input.PackageId.HasValue?input.PackageId.Value:extend.PackageId;
                extend.AccountLimit = input.AccountCount;
                extend.Domain = input.Domain;
                extend.ExpireTime = input.ExpireTime.Value;
                extend = await _tenantExtendedRepository.UpdateAsync(extend);
            }
            var tenant = await _tenantAppService.UpdateAsync(input.Id, request);

            using (CurrentTenant.Change(tenant.Id))
            {
                var role = await _roleRepository.FindByNormalizedNameAsync("ADMIN");
                //添加租户套餐关联的菜单
                var tenantPackage = await _tenantPackageAppService.GetAsync(extend.PackageId);
                await _roleMenuAppService.AssignRoleMenu(role.Id, tenantPackage.MenuIds);
                var permission = await _menusAppService.GetListAsync(tenantPackage.MenuIds, null, null);
                await _rolePermissionAppService.AssignPermissionsToRoleAsync(role.Id, permission.Where(c => !string.IsNullOrEmpty(c.Permission)).Select(c => c.Permission).ToList(),true);
            }

            return tenant;

        }
        #endregion

        #region 删除租户

        /// <summary>
        /// 删除租户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(policy: TenantManagementPermissions.Tenants.Delete)]
        public virtual async Task<bool> DeleteAsync(Guid input)
        {
            try
            {
                await _tenantAppService.DeleteAsync(input);
                await _tenantExtendedRepository.DeleteAsync(c=>c.TenantId == input);
                await _roleMenuAppService.DeleteListByTenant(input);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        #endregion

        #region 获取租户的数据库连接

        /// <summary>
        /// 获取租户的数据库连接
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(TenantManagementPermissions.Tenants.ManageConnectionStrings)]
        public virtual async Task<string> GetDefaultConnectionStringAsync(Guid input)
        {
            return await _tenantAppService.GetDefaultConnectionStringAsync(input);
        }
        #endregion

        #region 更新租户的数据库连接

        /// <summary>
        /// 更新租户的数据库连接
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(TenantManagementPermissions.Tenants.ManageConnectionStrings)]
        public virtual async Task<bool> UpdateDefaultConnectionStringAsync(UpdateConnectionStringDto input)
        {
            try
            {
                await _tenantAppService.UpdateDefaultConnectionStringAsync(input.Id, input.ConnectionString);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 删除租户的数据库连接

        /// <summary>
        /// 删除租户的数据库连接
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(TenantManagementPermissions.Tenants.ManageConnectionStrings)]
        public virtual async Task<bool> DeleteDefaultConnectionStringAsync(Guid input)
        {
            try
            {
                await _tenantAppService.DeleteDefaultConnectionStringAsync(input);
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #region 获取租户信息
        public async Task<TenantInfoDto> FindByWebsite(string website)
        {
            var result = await _tenantExtendedRepository.GetAsync(c => c.Domain == website);
            TenantInfoDto info = new TenantInfoDto
            {
                AccountCount = result.AccountLimit,
                ContactMobile = result.ContactMobile,
                ContactName = result.ContactName,
                Domain = result.Domain,
                ExpireTime = result.ExpireTime,
                PackageId = result.PackageId,
                Id = result.TenantId,
            };
            if (result != null)
            {
                var tenat = await _tenantRepository.GetAsync(result.Id);
                info.Name = tenat.Name;
                info.NormalizedName = tenat.NormalizedName;
            }
            return info;
        }
        #endregion

        #endregion

        #region Untity
        private async Task ValidTenantNameDuplicate(string name, Guid? id)
        {
            var tenant = await _tenantRepository.FindByNameAsync(name);
            if (tenant == null)
            {
                return;
            }
            // 如果 id 为空，说明不用比较是否为相同名字的租户
            if (id == null)
            {
                throw new Exception("TENANT_NAME_DUPLICATE");
            }
            if (tenant.Id != id)
            {
                throw new Exception("TENANT_NAME_DUPLICATE");
            }
        }

        private async Task ValidTenantWebsiteDuplicate(string website, Guid? id)
        {
            if (string.IsNullOrEmpty(website))
            {
                return;
            }
            var tenant = await _tenantExtendedRepository.FirstOrDefaultAsync(c => c.Domain == website);
            if (tenant == null)
            {
                return;
            }
            // 如果 id 为空，说明不用比较是否为相同名字的租户
            if (id == null)
            {
                throw new Exception("TENANT_WEBSITE_DUPLICATE");
            }
            if (tenant.Id != id)
            {
                throw new Exception("TENANT_WEBSITE_DUPLICATE");
            }
        }

        private async Task<TenantInfoDto> GetExtended(Tenant input)
        {
            TenantInfoDto tenant = new TenantInfoDto();
            if (input != null)
            {
                tenant.Success = true;
                tenant.Name = input.Name;
                tenant.NormalizedName = input.NormalizedName;
                tenant.Id = input.Id;
                tenant.CreationTime = input.CreationTime;
                var extended = await _tenantExtendedRepository.GetExtendedByTenantIdAsync(input.Id);
                if (extended != null)
                {
                    tenant.ContactMobile = extended.ContactMobile;
                    tenant.ContactName = extended.ContactName;
                    tenant.Domain = extended.Domain;
                    tenant.AccountCount = extended.AccountLimit;
                    tenant.ExpireTime = extended.ExpireTime;
                    tenant.PackageId = extended.PackageId;
                }
            }
            return tenant;
        }
        #endregion
    }
}
