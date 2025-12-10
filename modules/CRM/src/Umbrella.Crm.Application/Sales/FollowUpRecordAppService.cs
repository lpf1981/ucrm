using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Finances;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会跟踪日志业务类
    /// </summary>
    public class FollowUpRecordAppService : UmbrellaCrmAppService, IFollowUpRecordAppService
    {
        #region Fields
        private readonly IFollowUpRecordRepository _followUpRecordRepository;
        private readonly ICustomersAppService _customersService;
        private readonly ISalesOpportunitiesAppService _salesOpportunitiesService;
        private readonly IContractAppService _contractService;
        private readonly IBusinessAppService _businessAppService;
        private readonly IOpportunitiesRelationshipAppService _opportunitiesRelationshipAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="AddressAttributeRepository">项目模块</param>
        /// <param name="repository">项目</param>
        public FollowUpRecordAppService(
            IFollowUpRecordRepository followUpRecordRepository, 
            ISalesOpportunitiesAppService salesOpportunitiesService,
            IContractAppService contractService,
            IBusinessAppService businessAppService,
            IOpportunitiesRelationshipAppService opportunitiesRelationshipAppService)
        {
            _followUpRecordRepository = followUpRecordRepository;
            _salesOpportunitiesService = salesOpportunitiesService;
            _contractService = contractService;
            _businessAppService = businessAppService;
            _opportunitiesRelationshipAppService = opportunitiesRelationshipAppService;
        }
        #endregion

        #region Methods

        #region 插入跟进记录

        /// <summary>
        /// 插入跟进记录
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <returns>返回数据ID</returns>
        public async Task<Guid> CreateAsync(CreateFollowUpRecordDto input)
        {
            // 1. 创建更进记录
            var record = ObjectMapper.Map<CreateFollowUpRecordDto, FollowUpRecord>(input);
            record.TenantId = CurrentTenant.Id;
            var result = await _followUpRecordRepository.InsertAsync(record);

            // 2. 更新 bizId 对应的记录
            if (record.LogsType == (int)DataTypes.CRM_CUSTOMER)
            {
                // 更新客户跟进信息
                await _customersService.UpdateCustomerFollowUp(record.OpportunityId, record.ContactNextTime.Value, record.Details);
            }

            if (record.LogsType == (int)DataTypes.CRM_BUSINESS)
            {
                // 更新商机跟进信息
                await _businessAppService.UpdateBusinessFollowUp(record.OpportunityId, record.ContactNextTime.Value, record.Details);
            }

            if (record.LogsType == (int)DataTypes.CRM_CLUE)
            {
                // 更新线索跟进信息
                await _salesOpportunitiesService.UpdateOpportunitiesFollowUp(record.OpportunityId, record.ContactNextTime.Value, record.Details);
            }

            if (record.LogsType == (int)DataTypes.CRM_CONTRACT)
            { // 更新合同跟进信息
                await _contractService.UpdateContractFollowUp(record.OpportunityId, record.ContactNextTime.Value, record.Details);
            }

            return result.Id;
        }
        #endregion

        #region  删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> DeleteAsync(Guid id, Guid userId)
        {
            // 校验存在
            var followUpRecord = await _followUpRecordRepository.GetAsync(id);
            if (followUpRecord == null)
            {
                return false;
            }

            // 校验权限
            var rel = await _opportunitiesRelationshipAppService.GetAsync(followUpRecord.FollowUpType, followUpRecord.OpportunityId, userId, (int)LevelEnum.Owner);
            if (rel == null)
            {
                return false;
            }

            // 删除
            await _followUpRecordRepository.DeleteAsync(id);
            return true;
        }
        #endregion

        #region 删除数据（类型和ID)

        /// <summary>
        /// 删除数据（类型和ID)
        /// </summary>
        /// <param name="logsType"></param>
        /// <param name="opportunityId"></param>
        /// <returns></returns>
        public async Task DeleteAsync(int logsType, Guid opportunityId)
        {
            await _followUpRecordRepository.DeleteAsync(c => c.LogsType == logsType && c.OpportunityId == opportunityId);
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<FollowUpRecordDto> GetAsync(Guid id)
        {
            var result = await _followUpRecordRepository.GetAsync(id);

            return ObjectMapper.Map<FollowUpRecord, FollowUpRecordDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页数据</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<FollowUpRecordDto>> GetPagedListAsync(PagedFollowUpRecordDto input)
        {
            var result = await _followUpRecordRepository.GetPagedListAsync(input.BizId,input.BizType, input.SkipCount, input.MaxResultCount, input.Sorting, false, default);

            var list = ObjectMapper.Map<List<FollowUpRecord>, List<FollowUpRecordDto>>(result.Items);

            return new PagedResultDto<FollowUpRecordDto>(result.TotalCount, list);
        }
        #endregion

        #region 获取数据列表

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="logsType"></param>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<FollowUpRecordDto>> GetListAsync(int logsType, List<Guid> ids)
        {
            var list = await _followUpRecordRepository.GetListAsync(logsType, ids);

            return ObjectMapper.Map<List<FollowUpRecord>, List<FollowUpRecordDto>>(list);
        }
        #endregion

        #endregion
    }
}
