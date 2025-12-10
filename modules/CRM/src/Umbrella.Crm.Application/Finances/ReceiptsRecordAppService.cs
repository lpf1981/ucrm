using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Sales;
using Umbrella.Tools;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 回款记录业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class ReceiptsRecordAppService : UmbrellaCrmAppService, IReceiptsRecordAppService
    {
        #region Fields

        /// <summary>
        /// 项目模块
        /// </summary>
        private readonly IContractRepository _contractRepository;
        private readonly IReceiptsRecordRepository _receiptsRecordRepository;
        private readonly IOpportunitiesRelationshipRepository _opportunitiesRelationshipRepository;
        private readonly IReceiptsPlansRepository _receiptsPlansRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="contractRepository">合同仓储</param>
        /// <param name="repository">项目</param>
        public ReceiptsRecordAppService(
            IContractRepository contractRepository,
            IReceiptsRecordRepository receiptsRecordRepository,
            IOpportunitiesRelationshipRepository opportunitiesRelationshipRepository,
            IReceiptsPlansRepository receiptsPlansRepository)
        {
            _contractRepository = contractRepository;
            _receiptsRecordRepository = receiptsRecordRepository;
            _opportunitiesRelationshipRepository = opportunitiesRelationshipRepository;
            _receiptsPlansRepository = receiptsPlansRepository;
        }
        #endregion

        #region Methods

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>返回ID</returns>
        public async Task<Guid> CreateAsync(CreateReceiptsRecordDto input)
        {
            var data = ObjectMapper.Map<CreateReceiptsRecordDto, ReceiptsRecord>(input);
            data.TenantId = CurrentTenant.Id;
            // 1.1 校验可回款金额超过上限
            await ValidateReceivablePriceExceedsLimit(data);

            // 1.2 校验关联数据存在
            await ValidateRelationDataExists(data);

            // 1.3 生成回款编号
            string no = CommonHelper.GetOrderNumber(UmbrellaCrmConst.CONTRACT_NO_PREFIX);
            if (_receiptsRecordRepository.GetByNoAsync(no) != null)
            {
                throw new Exception(L["RECEIVABLE_NO_EXISTS"]);
            }

            // 2.1 插入回款
            data.State = (int)CrmStatusTypes.Newly;
            var receivable = await _receiptsRecordRepository.InsertAsync(data);

            // 2.2

            // 3. 创建数据权限
            await _opportunitiesRelationshipRepository.InsertAsync(new OpportunitiesRelationship
            {
                DataType = (int)DataTypes.CRM_RECEIVABLE,
                DataId = receivable.Id,
                Level = (int)LevelEnum.Owner,
            });

            // 4. 更新关联的回款计划
            if (input.PlanId.HasValue)
            {
               var result = await _receiptsPlansRepository.UpdateAsync(receivable.PlanId.Value, receivable.Id);
            }

            return receivable.Id;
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
            var receivable = await _receiptsRecordRepository.GetAsync(id);

            // 1.2 如果被 CrmReceivablePlanDO 所使用，则不允许删除
            if (receivable.PlanId.HasValue && await _receiptsPlansRepository.GetAsync(receivable.PlanId.Value) != null)
            {
                throw new Exception(L["RECEIVABLE_DELETE_FAIL"]);
            }

            // 1.3 审批通过时，不允许删除
            if (receivable.State == (int)AuditedStatusTypes.Audited)
            {
                throw new Exception(L["RECEIVABLE_DELETE_FAIL_IS_APPROVE"]);
            }

            // 2.1 删除回款
            await _receiptsRecordRepository.DeleteAsync(id);

            // 2.2 删除数据权限
            await _opportunitiesRelationshipRepository.DeleteAsync((int)DataTypes.CRM_RECEIVABLE, id);

            return true;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回对应数据</returns>
        public async Task<ReceiptsRecordDto> GetAsync(Guid id)
        {
            var result = await _receiptsRecordRepository.GetAsync(id);
            if (result == null)
            {
                return null;
            }

            return ObjectMapper.Map<ReceiptsRecord, ReceiptsRecordDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<ReceiptsRecordResponse>> GetPagedListAsync(PagedReceiptsRecordDto input)
        {
            var result = await _receiptsRecordRepository.GetPagedListAsync(input.Keyword, input.ContractNo, input.CustomerName, input.ContractType, input.State, input.MinAmount, input.MaxAmount, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            return new PagedResultDto<ReceiptsRecordResponse>(result.TotalCount, result.Items);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> UpdateAsync(ReceiptsRecordDto input)
        {
            if (input.Id == Guid.Empty)
            {
                throw new Exception(L["回款编号不能为空"]);
            }

            var receivable = await _receiptsRecordRepository.GetAsync(input.Id);
            if (receivable == null)
            {
                throw new Exception(L["RECEIVABLE_NOT_EXISTS"]);
            }

            var data = ObjectMapper.Map(input, receivable);
            data.OwnerUserId = receivable.OwnerUserId;
            data.PlanId = receivable.PlanId; // 设置已存在的值

            // 1.2 校验可回款金额超过上限
            await ValidateReceivablePriceExceedsLimit(data);

            // 1.3 只有草稿、审批中，可以编辑；
            if (receivable.State != (int)CrmStatusTypes.Newly && receivable.State != (int)CrmStatusTypes.Auditing)
            {
                throw new Exception(L["RECEIVABLE_UPDATE_FAIL_EDITING_PROHIBITED"]);
            }

            // 2. 更新回款
            var result = await _receiptsRecordRepository.UpdateAsync(data);
            return result != null;
        }
        #endregion

        #region 提供审核

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> SubmitReceivable(Guid id, Guid userId)
        {
            // 1. 校验回款是否在审批
            var receivable = await _receiptsRecordRepository.GetAsync(id);
            if (receivable == null)
            {
                throw new Exception(L["RECEIVABLE_NOT_EXISTS"]);
            }

            if (receivable.State != (int)CrmStatusTypes.Newly)
            {
                throw new Exception(L["RECEIVABLE_SUBMIT_FAIL_NOT_DRAFT"]);
            }

            // 2. 创建回款审批流程实例
            //string processInstanceId = bpmProcessInstanceApi.createProcessInstance(userId, new BpmProcessInstanceCreateReqDTO()
            //        .setProcessDefinitionKey(BPM_PROCESS_DEFINITION_KEY).setBusinessKey(String.valueOf(id))).getCheckedData();
            string processInstanceId = "";

            // 3. 更新回款工作流编号
            receivable.ProcessInstanceId = processInstanceId;
            receivable.State = (int)CrmStatusTypes.Auditing;
            var result = await _receiptsRecordRepository.UpdateAsync(receivable);

            return result != null;
        }
        #endregion

        #region
        public async Task<int> GetAuditCount(Guid userId)
        {
            return await _receiptsRecordRepository.GetCountByCustomerAsync(userId);
        }
        #endregion
        #endregion

        #region Utility
        private async Task ValidateReceivablePriceExceedsLimit(ReceiptsRecord input)
        {
            // 1. 计算剩余可退款金额，不包括 reqVO 自身
            var contract = await GetAsync(input.ContractId.Value);
            if (contract == null)
            {
                throw new Exception(L["CONTRACT_NOT_EXISTS"]);
            }

            List<int> states = new List<int>();
            states.Add((int)AuditedStatusTypes.Audited);
            states.Add((int)AuditedStatusTypes.Auditing);
            List<ReceiptsRecord> receivables = await _receiptsRecordRepository.GetListByContractIdAsync(input.ContractId.Value, states);
            if (input.Id != Guid.Empty)
            {
                var iteam = receivables.Where(c => c.Id == input.Id).FirstOrDefault();
                receivables.Remove(iteam);
            }

            var notReceivablePrice = contract.Amount - receivables.Sum(c => c.Amount);

            // 2. 校验金额是否超过
            if (input.Amount > notReceivablePrice)
            {
                throw new Exception(L["RECEIVABLE_CREATE_FAIL_PRICE_EXCEEDS_LIMIT"]);
            }
        }

        private async Task ValidateRelationDataExists(ReceiptsRecord input)
        {
            //if (input.OwnerUserId.HasValue)
            //{
            //    adminUserApi.validateUser(reqVO.getOwnerUserId()); // 校验负责人存在
            //}

            if (input.ContractId.HasValue)
            {
                var contract = await _contractRepository.GetAsync(input.ContractId.Value);
                if (contract.State != (int)AuditedStatusTypes.Audited)
                {
                    throw new Exception(L["RECEIVABLE_CREATE_FAIL_CONTRACT_NOT_APPROVE"]);
                }

                input.CustomerId = contract.CustomerId; // 设置客户编号
            }

            if (input.PlanId.HasValue)
            {
                var receivablePlan = await _receiptsPlansRepository.GetAsync(input.PlanId.Value);
                if (receivablePlan == null)
                {
                    throw new Exception(L["RECEIVABLE_PLAN_NOT_EXISTS"]);
                }
                if (!receivablePlan.ReceivableId.HasValue)
                {
                    throw new Exception(L["RECEIVABLE_PLAN_EXISTS_RECEIVABLE"]);
                }
            }
        }
        #endregion
    }
}
