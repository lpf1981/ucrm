using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Finances;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 商机业务类
    /// </summary>
    public class BusinessAppService : UmbrellaCrmAppService, IBusinessAppService
    {
        #region Fields
        private readonly IBusinessRepository _businessRepository;
        private readonly IBusinessStatusTypeRepository _businessStatusTypeRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IContactBusinessRepository _contactBusinessRepository;
        private readonly ICustomerInfoRepository _customerRepository;
        private readonly IOpportunitiesRelationshipRepository _opportunitiesRelationshipRepository;
        private readonly IServiceProvider _serviceProvider;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="AddressAttributeRepository">项目模块</param>
        /// <param name="repository">项目</param>
        public BusinessAppService(
                          IBusinessRepository businessRepository, 
                          IBusinessStatusTypeRepository businessStatusTypeRepository,
                          IContractRepository contractRepository, 
                          IContactBusinessRepository contactBusinessRepository, 
                          ICustomerInfoRepository customerRepository, 
                          IOpportunitiesRelationshipRepository opportunitiesRelationshipRepository, 
                          IServiceProvider serviceProvider)
        {
            _businessRepository = businessRepository;
            _businessStatusTypeRepository = businessStatusTypeRepository;
            _contractRepository = contractRepository;
            _contactBusinessRepository = contactBusinessRepository;
            _customerRepository = customerRepository;
            _opportunitiesRelationshipRepository = opportunitiesRelationshipRepository;
            _serviceProvider = serviceProvider;
        }
        #endregion

        #region Methods

        #region 创建数据

        /// <summary>
        /// 创建数据
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <returns>返回添加的ID</returns>
        public async Task<Guid> CreateAsync(CreateBusinessDto input)
        {
            // 校验商机状态
            if (input.StatusTypeId.HasValue)
            {
                if (!await _businessStatusTypeRepository.AnyAsync(c => c.Id == input.StatusTypeId))
                {
                    throw new Exception(L[string.Empty]);
                }
            }

            // 校验客户
            if (input.CustomerId.HasValue)
            {
                if (!await _customerRepository.AnyAsync(c => c.Id == input.CustomerId.Value))
                {
                    throw new Exception(L[string.Empty]);
                }
            }

            // 2.1 插入商机
            var business = ObjectMapper.Map<CreateBusinessDto, Business>(input);
            business.TenantId = CurrentTenant.Id;
            var result = await _businessRepository.InsertAsync(business);

            // 2.2 插入商机关联商品

            // 3. 创建数据权限
            OpportunitiesRelationship rel = new OpportunitiesRelationship
            {
                DataId = business.Id,
                DataType = (int)DataTypes.CRM_BUSINESS,
                Level = (int)LevelEnum.Owner,
                UserId = result.OwnerUserId,
            };
            var relationship = await _opportunitiesRelationshipRepository.InsertAsync(rel);

            // 4. 在联系人的详情页，如果直接【新建商机】，则需要关联下
            if (input.ContactId.HasValue)
            {
                ContactBusiness data = new ContactBusiness
                {
                    ContactId = input.ContactId.Value,
                    BusinessId = result.Id,
                    TenantId = result.TenantId,
                };
                await _contactBusinessRepository.InsertAsync(data);
            }

            return result.Id;
        }
        #endregion

        #region 更新

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> UpdateAsync(BusinessDto input)
        {
            // 1.1 校验存在
            var oldBusiness = await _businessRepository.GetAsync(input.Id);
            if (oldBusiness == null)
            {
                throw new Exception(L[string.Empty]);
            }

            var data = ObjectMapper.Map(input, oldBusiness);

            var result = await _businessRepository.UpdateAsync(data);
            return result != null;
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 1.1 校验存在
            var business = await _businessRepository.GetAsync(id);
            if (business == null)
            {
                throw new Exception(L[string.Empty]);
            }

            // 1.2 校验是否关联合同
            if (!await _contractRepository.IsExist(business.Id))
            {
                throw new Exception(L[string.Empty]);
            }

            // 删除商机
            await _businessRepository.DeleteAsync(id);

            // 删除数据权限
            await _opportunitiesRelationshipRepository.DeleteAsync((int)DataTypes.CRM_BUSINESS, id);

            return true;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据</param>
        /// <returns>返回数据ID</returns>
        public async Task<BusinessDto> GetAsync(Guid id)
        {
            var data = await _businessRepository.GetAsync(id);
            return ObjectMapper.Map<Business, BusinessDto>(data);
        }
        #endregion

        #region 获取精简数据

        /// <summary>
        /// 获取精简数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回列表信息</returns>
        public async Task<List<BusinessSimpleVO>> GetSimpleListAsync(Guid userId)
        {
            var list = await _businessRepository.GetSimpleListAsync("", null, null, userId);
            return list;
        }
        #endregion

        #region 根据ID列表获取数据

        /// <summary>
        /// 根据ID列表获取数据
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<BusinessDto>> GetListAsync(List<Guid> ids)
        {
            var list = await _businessRepository.GetListAsync(c => ids.Contains(c.Id));

            return ObjectMapper.Map<List<Business>, List<BusinessDto>>(list);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<BusinessDto>> GetPagedListAsync(PagedBusinessDto input)
        {
            var result = await _businessRepository.GetPagedListAsync(input.Name, input.SceneType,input.CustomerId, input.UserId, input.SkipCount, input.MaxResultCount, null, false, default);

            var list = ObjectMapper.Map<List<Business>, List<BusinessDto>>(result.Items);

            return new PagedResultDto<BusinessDto>(result.TotalCount, list);
        }
        #endregion

        #region 转移数据

        /// <summary>
        /// 转移数据
        /// </summary>
        /// <param name="input">数据</param>
        /// <param name="userId">用户ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> TransferBusiness(BusinessTransferDto input, Guid userId)
        {
            // 1 校验商机是否存在
            var business = await _businessRepository.GetAsync(input.Id);
            if (business == null)
            {
                throw new Exception(L[""]);
            }

            // 2.1 数据权限转移
            OpportunitiesTransferLogDto logs = new OpportunitiesTransferLogDto
            {
                FromTransferUserId = business.OwnerUserId,
                ToTransferUserId = input.NewOwnerUserId,
                DataType = (int)DataTypes.CRM_BUSINESS,
                DataId = input.Id,
            };
            var service = _serviceProvider.GetService<IOpportunitiesRelationshipAppService>();
            await service.TransferRelationship(logs, userId);

            // 2.2 设置新的负责人
            business.OwnerUserId = input.NewOwnerUserId;
            await _businessRepository.UpdateAsync(business);
            return true;
        }
        #endregion

        #region 跟新客户的跟进记录
        /// <summary>
        /// 跟新客户的跟进记录
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="contactNextTime">下一次跟进时间</param>
        /// <param name="contactLastContent">下一次需要跟进的内容</param>
        /// <returns>成功返回-true,否则false</returns>
        public async Task UpdateBusinessFollowUp(Guid id, DateTime contactNextTime, string contactLastContent)
        {
            // 1.1 校验存在
            var data = await _businessRepository.FirstOrDefaultAsync(c => c.Id == id);
            if (data == null)
            {
                throw new UserFriendlyException(string.Empty);
            }

            // 2. 更新客户的跟进信息
            data.ContactNextTime = contactNextTime;
            data.ContactLastTime = DateTime.Now;
            data.ContactLastContent = contactLastContent;
            await _businessRepository.UpdateAsync(data);
        }
        #endregion

        #endregion
    }
}
