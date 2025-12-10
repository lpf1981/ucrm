using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Sales;
using Umbrella.Users;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Sales.Admin
{
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class FollowUpController : UmbrellaCrmController
    {
        #region Fields
        // 跟进记录
        private readonly IFollowUpRecordAppService _salesOpportunitiesLogsAppService;
        private readonly IContactsInfoAppService _contactsInfoService;
        private readonly IBusinessAppService _businessAppService;
        private readonly IUserInformationAppService _userInformationAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="salesOpportunitiesLogsAppService">跟进记录</param>
        /// <param name="developmentPlanService">开发计划</param>
        public FollowUpController(
            IFollowUpRecordAppService salesOpportunitiesLogsAppService,
            IContactsInfoAppService contactsInfoService,
            IBusinessAppService businessAppService, 
            IUserInformationAppService userInformationAppService)
        {
            _salesOpportunitiesLogsAppService = salesOpportunitiesLogsAppService;
            _contactsInfoService = contactsInfoService;
            _businessAppService = businessAppService;
            _userInformationAppService = userInformationAppService;
        }
        #endregion

        #region Method

        #region 创建跟进记录

        /// <summary>
        /// 创建跟进记录
        /// </summary>
        /// <param name="input">新增数据</param>
        /// <returns>返回添加数据的ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateFollowUpRecord([FromBody] CreateFollowUpRecordDto input)
        {
            try
            {
                var result = await _salesOpportunitiesLogsAppService.CreateAsync(input);
                return Result<Guid>.Success(result); ;
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除跟进记录

        /// <summary>
        /// 删除跟进记录
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回True,否则False</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteFollowUpRecord([FromQuery] Guid id)
        {
            try
            {
                var result = await _salesOpportunitiesLogsAppService.DeleteAsync(id, CurrentUser.Id.Value);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得跟进记录

        /// <summary>
        /// 获得跟进记录
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<FollowUpRecordDto>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var followUpRecord = await _salesOpportunitiesLogsAppService.GetAsync(id);
                return Result<FollowUpRecordDto>.Success(followUpRecord);
            }
            catch (Exception ex)
            {
                return Result<FollowUpRecordDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得跟进记录分页

        /// <summary>
        /// 获得跟进记录分页
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<FollowUpRecordDto>>> GetPagedListAsync([FromQuery] PagedFollowUpRecordDto input)
        {
            try
            {
                var list = await _salesOpportunitiesLogsAppService.GetPagedListAsync(input);

                var recordList = list.Items;

                // 2. 提取 ID 集合
                var contactIds = recordList.SelectMany(r => r.ContactIds ?? new List<string>()).Select(id => Guid.TryParse(id, out var guid) ? (Guid?)guid : null).Where(guid => guid.HasValue).Select(guid => guid.Value).Distinct().ToList();
                var businessIds = recordList.SelectMany(r => r.BusinessesIds ?? new List<string>()).Select(id => Guid.TryParse(id, out var guid) ? (Guid?)guid : null).Where(guid => guid.HasValue).Select(guid => guid.Value).Distinct().ToList();
                var creatorIds = recordList.Where(r => r.CreatorId.HasValue).Select(r => r.CreatorId.Value).Distinct().ToList();

                // 1.2 查询用户
                var contactMap = await _contactsInfoService.GetListAsync(contactIds);
                var businessMap = await _businessAppService.GetListAsync(businessIds);
                var userMap = (await _userInformationAppService.GetListAsync(creatorIds)).ToDictionary(c => c.Id, c => c);

                // 4. 转换成响应对象
                var resultList = recordList.Select(record =>
                {
                    // 联系人
                    record.Contacts = string.IsNullOrWhiteSpace(record.ContactIds?.FirstOrDefault()) ? new List<ContactsInfoDto>() : contactMap.Where(kv => record.ContactIds!.Select(id => Guid.TryParse(id, out var guid) ? guid : Guid.Empty).Contains(kv.Id)).ToList();

                    // 商机
                    record.Businesses = string.IsNullOrWhiteSpace(record.ContactIds?.FirstOrDefault()) ? new List<BusinessDto>() : businessMap.Where(kv => record.ContactIds!.Select(id => Guid.TryParse(id, out var guid) ? guid : Guid.Empty).Contains(kv.Id)).ToList();
                    // 创建人
                    if (record.CreatorId.HasValue && userMap.TryGetValue(record.CreatorId.Value, out var u))
                    {
                        record.CreatorName = u.Nickname;
                    }

                    return record;
                }).ToList();

                // 5. 返回分页结果
                var result = new PagedResultDto<FollowUpRecordDto>(list.TotalCount, resultList);
                return Result<PagedResultDto<FollowUpRecordDto>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<FollowUpRecordDto>>.Error(ex.Message);
            }
        }

        #endregion

        #endregion
    }
}
