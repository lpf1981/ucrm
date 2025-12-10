using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class ApplyRecordAppService : ApplicationService, IApplyRecordAppService
    {
        #region Fields
        private readonly IApplyRecordRepository _applyRecordRepository;
        private readonly IVoloTenantAppService _voloTenantAppService;
        private readonly ITenantPackageAppService _tenantPackageAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public ApplyRecordAppService(
                                  IApplyRecordRepository applyRecordRepository, 
                                  IVoloTenantAppService voloTenantAppService,
                                  ITenantPackageAppService tenantPackageAppService)
        {
            _applyRecordRepository = applyRecordRepository;
            _voloTenantAppService = voloTenantAppService;
            _tenantPackageAppService = tenantPackageAppService;
        }

        #endregion

        #region Methods

        #region 审核申请

        /// <summary>
        /// 审核申请
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="auditNote">审核消息</param>
        /// <param name="state">状态</param>
        /// <returns>成功返回"true",否则"false"</returns>
        public async Task<bool> AuditAsync(Guid id, string auditNote, int state)
        {
            var result = await _applyRecordRepository.AuditAsync(id, auditNote, state);
            if (result != null)
            {
                var tenant = await _voloTenantAppService.CreateAsync(new CreateTenantDto
                {
                    AdminEmailAddress = result.Email,
                    Password=UmbrellaConsts.AdminPasswordDefaultValue,
                    Name=result.CompanyName,
                    Username = result.UserName,
                    PackageId = result.PackageId,
                    ContactMobile = result.ApplyerPhone,
                    ContactName = result.ApplyName,
                    Status = result.Status,
                    Domain = result.Domain,
                });
                if (tenant != null) {
                    
                }
                return true;
            }
            return false;
        }
        #endregion

        #region 添加申请记录

        /// <summary>
        /// 添加申请记录
        /// </summary>
        /// <param name="input">要创建的信息</param>
        /// <returns>返回添加的ID</returns>
        public async Task<Guid> CreateAsync(CreateApplyRecordDto input)
        {
            var entity = ObjectMapper.Map<CreateApplyRecordDto, ApplyRecord>(input);
            var result = await _applyRecordRepository.InsertAsync(entity);
            return result.Id;
        }
        #endregion

        #region 删除申请记录

        /// <summary>
        /// 删除申请记录
        /// </summary>
        /// <param name="input">删除数据ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid input)
        {
            await _applyRecordRepository.DeleteAsync(input);

            return true;
        }
        #endregion

        #region 
        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<ApplyRecordDto> GetAsync(Guid input)
        {

            var result = await _applyRecordRepository.GetAsync(input);
            var entity = ObjectMapper.Map<ApplyRecord, ApplyRecordDto>(result);
            entity.PackageName =await _tenantPackageAppService.GetPackageNameAsync(result.PackageId);
            return entity;
        }
        #endregion

        #region
        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<ApplyRecordDto>> GetPagedListAsync(PagedApplyRecordDto input)
        {
            var result = await _applyRecordRepository.GetPagedListAsync(input.Applyer,input.CompanyName,input.ApplyMobile,input.StartDate,input.EndDate, input.SkipCount, input.MaxResultCount, "",false,default);

            List<ApplyRecordDto> list = ObjectMapper.Map<List<ApplyRecord>, List<ApplyRecordDto>>(result.Items);

            var packages = await _tenantPackageAppService.GetListAsync(list.Select(c => c.PackageId).ToList());
            var packageDictionary = packages.ToDictionary(p => p.Id, p => p.Name);
            foreach (var record in list)
            {
                // 如果存在对应包的名称，则更新 ApplyRecordDto 的 PackageName 属性
                if (packageDictionary.TryGetValue(record.PackageId, out var packageName))
                {
                    record.PackageName = packageName;
                }
                else
                {
                    // 处理未找到对应包的情况（可选）
                    record.PackageName = "错误"; // 或者其他的处理方式
                }
            }
            // 分页
            return new PagedResultDto<ApplyRecordDto>(result.TotalCount, list);
        }
        #endregion

        #region
        /// <summary>
        /// 
        /// </summary>
        /// <param name="applyName"></param>
        /// <param name="companyName"></param>
        /// <param name="emailAddress"></param>
        /// <param name="taxNo"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> IsExitAsync(string applyName, string companyName, string emailAddress, string taxNo)
        {
            return await _applyRecordRepository.IsExitAsync(applyName, companyName, emailAddress, taxNo);
        }
        #endregion

        #region
        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> UpdateAsync(ApplyRecordDto input)
        {
            var entity = ObjectMapper.Map<ApplyRecordDto, ApplyRecord>(input);
            var result = await _applyRecordRepository.UpdateAsync(entity);

            return result.Id == input.Id;
        }
        #endregion

        #endregion
    }
}
