using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Enums;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 销售机会申请业务类
    /// </summary>
    public class ApplySalesOpportunitiesAppService : UmbrellaCrmAppService, IApplySalesOpportunitiesAppService
    {
        #region Fields

        /// <summary>
        /// 机会申请
        /// </summary>
        private readonly IApplySalesOpportunitiesRepository _applySalesOpportunitiesRepository;
        private readonly ISalesOpportunitiesRepository _salesOpportunitiesRepository;
        private readonly ITaskReminderRepository _taskReminderRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="applySalesOpportunitiesRepository">机会申请模块</param>
        /// <param name="repository">项目</param>
        public ApplySalesOpportunitiesAppService(
            IApplySalesOpportunitiesRepository applySalesOpportunitiesRepository,
            ISalesOpportunitiesRepository salesOpportunitiesRepository,
            ITaskReminderRepository taskReminderRepository)
        {
            _applySalesOpportunitiesRepository = applySalesOpportunitiesRepository;
            _salesOpportunitiesRepository = salesOpportunitiesRepository;
            _taskReminderRepository = taskReminderRepository;
        }
        #endregion

        #region Methods

        #region 分页

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<ApplySalesOpportunitiesDto>> GetPagedListAsync(PagedApplySalesOpportunitiesDto input)
        {
            var result = await _applySalesOpportunitiesRepository.GetPagedListAsync(input.OpportunityId, input.State, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            var list = ObjectMapper.Map<List<ApplySalesOpportunities>, List<ApplySalesOpportunitiesDto>>(result.Items);
            return new PagedResultDto<ApplySalesOpportunitiesDto>(result.TotalCount, list);
        }
        #endregion

        #region 新建申请机会

        /// <summary>
        /// 机会申请
        /// </summary>
        /// <param name="input">机会申请的信息</param>
        /// <returns>返回添加成功的数据</returns>
        public async Task<Guid> CreateAsync(CreateApplySalesOpportunitiesDto input)
        {
            var data = ObjectMapper.Map<CreateApplySalesOpportunitiesDto, ApplySalesOpportunities>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _applySalesOpportunitiesRepository.InsertAsync(data);
            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 删除申请机会

        /// <summary>
        /// 删除申请机会
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>无返回值</returns>
        public async Task DeleteAsync(Guid id)
        {
            if (await _applySalesOpportunitiesRepository.AnyAsync(c => c.Id == id))
            {
                await _applySalesOpportunitiesRepository.DeleteAsync(id);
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
        public async Task<ApplySalesOpportunitiesDto> GetAsync(Guid id)
        {
            var data = await _applySalesOpportunitiesRepository.GetAsync(id);
            return ObjectMapper.Map<ApplySalesOpportunities, ApplySalesOpportunitiesDto>(data);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>返回更新的结果</returns>
        public async Task<bool> UpdateAsync(ApplySalesOpportunitiesDto input)
        {
            var data = ObjectMapper.Map<ApplySalesOpportunitiesDto, ApplySalesOpportunities>(input);
            var result = await _applySalesOpportunitiesRepository.UpdateAsync(data);
            return result.Id == input.Id;
        }
        #endregion

        #region 指派机会

        /// <summary>
        /// 指派机会
        /// </summary>
        /// <param name="receiverId">申请人</param>
        /// <param name="opportunitiesId">申请记录ID</param>
        /// <returns>无返回值</returns>
        public async Task AssignSaleOpportunity(Guid receiverId, List<Guid> opportunitiesId)
        {
            var opportunities = await _salesOpportunitiesRepository.GetListAsync(opportunitiesId);

            if (opportunities != null && opportunities.Count > 0)
            {
                List<ApplySalesOpportunities> applys = new List<ApplySalesOpportunities>();
                List<TaskReminder> tasks = new List<TaskReminder>();
                foreach (var log in opportunities)
                {
                    ApplySalesOpportunities apply = new ApplySalesOpportunities
                    {
                        ApplyerID = receiverId,
                        ApplyReason = string.Format(L["RobotAssignment"], CurrentUser.Id, DateTime.Now),
                        ApplyTime = DateTime.Now,
                        OpportunitiesId = log.Id,
                        State = (int)CrmStatusTypes.Assigned,
                    };
                    applys.Add(apply);
                    TaskReminder task = new TaskReminder
                    {
                        TaskTitle = string.Format(L["AssignNoticeTip"], CurrentUser.Id, log.OpportunitiesName),
                        BusinessType = (int)ReminderTypes.Clue_Assign,
                        CorrelationId = log.Id,
                        ReceiverId = receiverId,
                    };
                    tasks.Add(task);

                    // 更新原数据
                    log.State = (int)CrmStatusTypes.Assigned;
                    log.OwnerUserId = CurrentUser.Id.Value;
                }

                await _applySalesOpportunitiesRepository.InsertManyAsync(applys);
                await _taskReminderRepository.InsertManyAsync(tasks);
                await _salesOpportunitiesRepository.UpdateManyAsync(opportunities);
            }
        }
        #endregion

        #region 审核申请

        /// <summary>
        /// 审核申请
        /// </summary>
        /// <param name="applyLogsId">申请记录ID</param>
        /// <returns>通过返回true,否则false</returns>
        public async Task<bool> AuditApply(Guid applyLogsId,Guid auditerId)
        {
            var applylog = await _applySalesOpportunitiesRepository.GetAsync(applyLogsId);
            if (applylog == null)
            {
                throw new UserFriendlyException(L[string.Empty]);
            }

            applylog.State = (int)CrmStatusTypes.Assigned;
            applylog.AuditerId = auditerId;
            applylog.AuditTime = DateTime.Now;
            applylog.AuditReason = string.Format(L["AuditPass"], applyLogsId, applylog.AuditerId, applylog.AuditTime);
            await _applySalesOpportunitiesRepository.UpdateAsync(applylog);

            // 数据记录
            var model = await _salesOpportunitiesRepository.GetAsync(applylog.OpportunitiesId);
            if (model == null)
            {
                throw new UserFriendlyException(L[string.Empty]);
            }

            model.OwnerUserId = applylog.ApplyerID;
            model.State = (int)CrmStatusTypes.Assigned;

            // 更新
            await _salesOpportunitiesRepository.UpdateAsync(model);

            // 数据对应的申请记录
            TaskReminder task = new TaskReminder
            {
                TaskTitle = model.OpportunitiesName,
                BusinessType = (int)ReminderTypes.Clue_Apply,
                CorrelationId = model.Id,
                ReceiverId = applylog.ApplyerID,
            };
            var result = await _taskReminderRepository.InsertAsync(task);

            return result != null ? true : false;
        }
        #endregion

        #region 是否存在指定的申请

        /// <summary>
        /// 是否存在指定的申请
        /// </summary>
        /// <param name="opportunityId">操作ID</param>
        /// <param name="applyerID">申请ID</param>
        /// <returns>返回对应结果</returns>
        public async Task<ApplySalesOpportunitiesDto> GetOpportunityByUser(Guid opportunityId, Guid applyerID)
        {
            var result = await _applySalesOpportunitiesRepository.GetOpportunityByUser(opportunityId, applyerID);

            return ObjectMapper.Map<ApplySalesOpportunities, ApplySalesOpportunitiesDto>(result);
        }
        #endregion

        #region 拒绝

        /// <summary>
        /// 拒绝
        /// </summary>
        /// <param name="opportunitiyId">操作记录ID</param>
        /// <param name="remarks">备注</param>
        /// <returns>操作成功返回true,否则false</returns>
        public async Task<bool> RefuseAssign(Guid opportunitiyId, string remarks)
        {
            var model = await _salesOpportunitiesRepository.GetAsync(opportunitiyId);
            if (model == null)
            {
                throw new UserFriendlyException(L[string.Empty]);
            }

            var restate = (await _applySalesOpportunitiesRepository.GetByOpportunitiesId(opportunitiyId, CrmStatusTypes.TobeAssign)).Count > 0;
            model.State = restate ? (int)CrmStatusTypes.TobeAssign : (int)CrmStatusTypes.Newly;
            await _salesOpportunitiesRepository.UpdateAsync(model);
            var apply = await _applySalesOpportunitiesRepository.GetOpportunityByUser(opportunitiyId, CurrentUser.Id.Value);
            if (apply == null)
            {
                return false;
            }

            apply.State = (int)CrmStatusTypes.Invalid;
            apply.ProcessingTime = DateTime.Now;
            apply.ProcessResult = this.L["Invalid"];
            apply.AuditReason = remarks;
            await _applySalesOpportunitiesRepository.UpdateAsync(apply);
            return true;
        }
        #endregion

        #region 机会申请

        /// <summary>
        /// 机会申请
        /// </summary>
        /// <param name="input">机会申请的信息</param>
        /// <returns>返回添加成功的数据</returns>
        public async Task<ApplySalesOpportunitiesDto> ApplyOpportunities(CreateApplySalesOpportunitiesDto input)
        {
            int state = (int)CrmStatusTypes.TobeAssign;
            var entity = ObjectMapper.Map<CreateApplySalesOpportunitiesDto, ApplySalesOpportunities>(input);

            // 插入数据
            entity.ApplyTime = DateTime.Now;
            entity.ApplyerID = CurrentUser.Id.Value;
            entity.State = state;
            var result = await _applySalesOpportunitiesRepository.InsertAsync(entity);

            var model = await _salesOpportunitiesRepository.GetAsync(input.OpportunitiesId);
            model.State = state;
            await _salesOpportunitiesRepository.UpdateAsync(model);

            // 得到当前申请人的上级用户
            var user = new List<IdentityUser>();

            List<TaskReminder> tasks = new List<TaskReminder>();
            foreach (var m in user)
            {
                // 给当前用户的上级发送提醒信息
                TaskReminder task = new TaskReminder
                {
                    TaskTitle = model.OpportunitiesName,
                    BusinessType = (int)ReminderTypes.Clue_Apply,
                    CorrelationId = model.Id,
                    ReceiverId = m.Id,
                };
                tasks.Add(task);
            }
            await _taskReminderRepository.InsertManyAsync(tasks);

            return ObjectMapper.Map<ApplySalesOpportunities, ApplySalesOpportunitiesDto>(result);
        }
        #endregion
        #endregion
    }
}
