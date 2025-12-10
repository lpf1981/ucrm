using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Customers.Services;
using Umbrella.Crm.Enums;
using Umbrella.Tools;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会
    /// </summary>
    public class SalesOpportunitiesAppService : UmbrellaCrmAppService, ISalesOpportunitiesAppService
    {
        #region Fields
        private readonly IOpportunitiesRelationshipRepository _opportunitiesRelationshipRepository;
        private readonly ISalesOpportunitiesRepository _salesOpportunitiesRepository;
        private readonly IServiceProvider _serviceProvider;
        private readonly CustomersAppService _customersAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="AddressAttributeRepository">项目模块</param>
        /// <param name="repository">项目</param>
        public SalesOpportunitiesAppService(
            IOpportunitiesRelationshipRepository opportunitiesRelationshipRepository,
            ISalesOpportunitiesRepository salesOpportunitiesRepository,
            IServiceProvider serviceProvider,
            CustomersAppService customersAppService)
        {
            _opportunitiesRelationshipRepository = opportunitiesRelationshipRepository;
            _salesOpportunitiesRepository = salesOpportunitiesRepository;
            _salesOpportunitiesRepository = salesOpportunitiesRepository;
            _serviceProvider = serviceProvider;
            _customersAppService = customersAppService;
        }
        #endregion

        #region Methods

        #region 分页获取数据

        /// <summary>
        /// 个人申请列表
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<SalesOpportunitiesDto>> GetPagedListAsync(PagedSalesOpportunitiesDto search)
        {
            var result = await _salesOpportunitiesRepository.GetPagedListAsync(search.Keyword, search.Grade, search.Stage, search.SaleSource, search.AssignorId, search.State, search.SkipCount, search.MaxResultCount, string.Empty, false, default);

            var list = ObjectMapper.Map<List<SalesOpportunities>, List<SalesOpportunitiesDto>>(result.Items);

            return new PagedResultDto<SalesOpportunitiesDto>(result.TotalCount, list);
        }
        #endregion

        #region 机会申请列表

        /// <summary>
        /// 机会申请列表
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<SalesOpportunitiesDto>> ApplyOpportunityList(PagedSalesOpportunitiesDto search)
        {
            var result = await _salesOpportunitiesRepository.ApplyOpportunityList(search.Keyword, search.Grade, search.Stage, search.SaleSource, search.AssignorId, search.SkipCount, search.MaxResultCount, "", false, default);
            var list = ObjectMapper.Map<List<SalesOpportunities>, List<SalesOpportunitiesDto>>(result.Items);

            return new PagedResultDto<SalesOpportunitiesDto>(result.TotalCount, list);
        }
        #endregion

        #region 新建机会

        /// <summary>
        /// 机会申请
        /// </summary>
        /// <param name="input">机会信息</param>
        /// <returns>返回添加成功的数据</returns>
        public async Task<Guid> CreateAsync(CreateSalesOpportunitiesDto input)
        {
            var data = ObjectMapper.Map<CreateSalesOpportunitiesDto, SalesOpportunities>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _salesOpportunitiesRepository.InsertAsync(data);
            if (result != null)
            {
                
            }
            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 删除机会

        /// <summary>
        /// 删除申请机会
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            if (await _salesOpportunitiesRepository.AnyAsync(c => c.Id == id))
            {
                await _salesOpportunitiesRepository.DeleteAsync(id);
                await _opportunitiesRelationshipRepository.DeleteAsync(0, id);
                return true;
            }
            else
            {
                throw new UserFriendlyException(string.Empty);
            }
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        public async Task<SalesOpportunitiesDto> GetAsync(Guid id)
        {
            var data = await _salesOpportunitiesRepository.GetAsync(id);
            return ObjectMapper.Map<SalesOpportunities, SalesOpportunitiesDto>(data);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>返回更新的结果</returns>
        public async Task<bool> UpdateAsync(SalesOpportunitiesDto input)
        {
            var model = await _salesOpportunitiesRepository.GetAsync(input.Id);
            if (model == null)
            {
                throw new UserFriendlyException(L[string.Empty]); // 无指定数据
            }

            if (model.State != (int)CrmStatusTypes.Newly)
            {
                throw new UserFriendlyException(L[string.Empty]); // 只可以修改还未进行分配的
            }

            var data = ObjectMapper.Map<SalesOpportunitiesDto, SalesOpportunities>(input);
            var result = await _salesOpportunitiesRepository.UpdateAsync(data);
            return result.Id == input.Id;
        }
        #endregion

        #region 转移到公海

        /// <summary>
        /// 转移到公海
        /// </summary>
        /// <param name="customer">用户列表</param>
        /// <returns>无返回值</returns>
        public async Task ConvertToPublic(List<CustomerInfoDto> customer)
        {
            var list = ObjectMapper.Map<List<CustomerInfoDto>, List<CustomerInfo>>(customer);
            await _salesOpportunitiesRepository.ConvertToPublic(list);
        }
        #endregion

        #region 个人指派机会列表

        /// <summary>
        /// 个人指派机会列表
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns>返回分页值</returns>
        public async Task<PagedResultDto<SalesOpportunitiesDto>> AssignOpportunityList(PagedSearchAssignDto search)
        {
            var result = await _salesOpportunitiesRepository.AssignOpportunityList(search.AssignorId, search.SkipCount, search.MaxResultCount, string.Empty, false, default);
            var list = ObjectMapper.Map<List<SalesOpportunities>, List<SalesOpportunitiesDto>>(result.Items);

            return new PagedResultDto<SalesOpportunitiesDto>(result.TotalCount, list);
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
        public async Task UpdateOpportunitiesFollowUp(Guid id, DateTime contactNextTime, string contactLastContent)
        {
            // 1.1 校验存在
            var data = await _salesOpportunitiesRepository.GetAsync(id);
            if (data == null)
            {
                throw new UserFriendlyException(string.Empty);
            }

            // 2. 更新客户的跟进信息
            data.ContactNextTime = contactNextTime;
            data.ContactLastTime = DateTime.Now;
            data.ContactLastContent = contactLastContent;
            await _salesOpportunitiesRepository.UpdateAsync(data);
        }
        #endregion

        #region 线索转移

        /// <summary>
        /// 线索转移
        /// </summary>
        /// <param name="input">要转移的数据</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> TransferClue(OpportunitiesTransferDto input, Guid userId)
        {
            // 1 校验线索是否存在
            var oppo = await _salesOpportunitiesRepository.GetAsync(input.Id);
            if (oppo == null)
            {
                throw new Exception(L[string.Empty]);
            }

            // 2.1 数据权限转移
            OpportunitiesTransferLogDto logs = new OpportunitiesTransferLogDto
            {
                FromTransferUserId = oppo.OwnerUserId,
                ToTransferUserId = input.NewOwnerUserId,
                DataType = (int)DataTypes.CRM_CLUE,
                DataId = input.Id,
            };
            var service = _serviceProvider.GetService<IOpportunitiesRelationshipAppService>();
            await service.TransferRelationship(logs, userId);

            // 2.2 设置新的负责人
            oppo.OwnerUserId = input.NewOwnerUserId;
            await _salesOpportunitiesRepository.UpdateAsync(oppo);
            return true;
        }
        #endregion

        #region 线索转化为客户

        /// <summary>
        /// 线索转化为客户
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="userId">用户ID</param>
        public async Task<bool> TransformClue(Guid id, Guid userId)
        {
            // 1 校验线索是否存在
            var oppo = await _salesOpportunitiesRepository.GetAsync(id);
            if (oppo == null)
            {
                throw new UserFriendlyException(L[string.Empty]);
            }

            // 1.2 存在已经转化的
            if (oppo.TransformStatus)
            {
                throw new UserFriendlyException(L["CLUE_TRANSFORM_FAIL_ALREADY"]);
            }

            // 2.1 遍历线索(未转化的线索)，创建对应的客户
            var customerId = await _customersAppService.CreateAsync(new CreateCustomerInfoDto
            {
                CustomerName = oppo.CompanyName,
                CreditRating = 100,
                CustomerSN = CommonHelper.GenerateRandomDigitCode(32),
                WeChat = oppo.Wechat,
                AreaId = oppo.AreaId,
                Telephone = oppo.Telephone,
                Remarks = oppo.Remarks,
                OwnerUserId = userId,
                ContactLastContent = oppo.ContactLastContent,
                ContactLastTime = oppo.ContactLastTime,
                ContactNextTime = oppo.ContactNextTime,
                Contacts = oppo.Contacts,
                Mobile = oppo.Mobile,
                Email = oppo.Email,
                FollowUpStatus = oppo.FollowUpStatus,
                Grade = oppo.Grade,
                Industry = oppo.Industry,
                QQ = oppo.QQ,

            });
            // 2.2 更新线索
            oppo.TransformStatus = true;
            oppo.CustomerId = customerId;
            var result = await _salesOpportunitiesRepository.UpdateAsync(oppo);
            //// 2.3 复制跟进记录
            //List<FollowUpRecordDto> followUpRecords = await _followUpRecordAppService.GetListAsync(
            //        (int)DataTypes.CRM_CLUE, new List<Guid>() { oppo.Id });
            //if (followUpRecords == null || followUpRecords.Count == 0)
            //{
            //    _followUpRecordAppService.CreateAsync();
            //}
            return result != null;
        }
        #endregion

        #region 获得分配给我的、待跟进的线索数量

        /// <summary>
        /// 获得分配给我的、待跟进的线索数量
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回数量</returns>
        public async Task<int> GetFollowClueCount(Guid userId)
        {
            return await _salesOpportunitiesRepository.GetCountByFollow(userId);
        }
        #endregion

        #endregion
    }
}
