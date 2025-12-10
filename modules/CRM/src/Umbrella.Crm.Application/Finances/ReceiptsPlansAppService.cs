using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Sales;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 回款计划业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class ReceiptsPlansAppService : UmbrellaCrmAppService, IReceiptsPlansAppService
    {
        #region Fields

        /// <summary>
        /// 项目模块
        /// </summary>
        private readonly IReceiptsPlansRepository _receiptsPlansRepository;
        private readonly IOpportunitiesRelationshipRepository _opportunitiesRelationshipRepository;
        private readonly IContractRepository _contractRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="receiptsPlansRepository">回款计划</param>
        public ReceiptsPlansAppService(
            IReceiptsPlansRepository receiptsPlansRepository)
        {
            _receiptsPlansRepository = receiptsPlansRepository;
        }
        #endregion

        #region Methods

        #region 新建数据

        /// <summary>
        /// 新建数据
        /// </summary>
        /// <param name="input">要添加的数据</param>
        /// <returns>添加的数据id</returns>
        public async Task<Guid> CreateAsync(CreateReceiptsPlansDto input)
        {
            var data = ObjectMapper.Map<CreateReceiptsPlansDto, ReceiptsPlans>(input);
            data.TenantId = CurrentTenant.Id;
            // 1. 校验关联数据是否存在
            await ValidateRelationDataExists(data);

            // 2. 插入回款计划
            var maxPlan = await _receiptsPlansRepository.GetByContractAsync(input.ContractId);
            int period = maxPlan == null ? 1 : maxPlan.Periods + 1;
            data.Periods = period;

            var result = await _receiptsPlansRepository.InsertAsync(data);

            // 3. 创建数据权限
            await _opportunitiesRelationshipRepository.InsertAsync(
                new OpportunitiesRelationship
                {
                    UserId = data.OwnerUserId.Value,
                    DataType = (int)DataTypes.CRM_RECEIVABLE_PLAN,
                    DataId = result.Id,
                    Level = (int)LevelEnum.Owner,
                });
            return result.Id;
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="receivableId">回款编号</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> UpdateAsync(Guid id, Guid receivableId)
        {
            // 校验存在
            var plan = await _receiptsPlansRepository.GetAsync(id);
            if (plan == null)
            {
                throw new Exception(L["RECEIVABLE_PLAN_NOT_EXISTS"]);
            }

            // 更新回款计划
            plan.ReceivableId = receivableId;
            var result = await _receiptsPlansRepository.UpdateAsync(plan);

            return result != null;
        }
        #endregion

        #region  删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                // 1. 校验存在
                var plan = await _receiptsPlansRepository.GetAsync(id);
                if (plan == null)
                {
                    throw new Exception(L["RECEIVABLE_PLAN_NOT_EXISTS"]);
                }

                // 2. 删除
                await _receiptsPlansRepository.DeleteAsync(id);

                // 3. 删除数据权限
                await _opportunitiesRelationshipRepository.DeleteAsync(c => c.DataType == (int)DataTypes.CRM_RECEIVABLE_PLAN && c.Id == id);
                return true;
            }
            catch
            {

                return false;
            }
        }
        #endregion

        #region 根据ID获取数据

        /// <summary>
        /// 根据ID获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        public async Task<ReceiptsPlansDto> GetAsync(Guid id)
        {
            var result = await _receiptsPlansRepository.GetAsync(id);
            if (result == null)
            {
                return null;
            }

            return ObjectMapper.Map<ReceiptsPlans, ReceiptsPlansDto>(result);
        }
        #endregion

        #region 分页列表

        /// <summary>
        /// 分页列表
        /// </summary>
        /// <param name="input">条件</param>
        /// <returns>返回分页列表</returns>
        public async Task<PagedResultDto<ReceiptsPlansDto>> GetPagedListAsync(PagedReceiptsPlansDto input)
        {

            var unsortedlist = await _receiptsPlansRepository.GetPagedListAsync(input.CustomerId, input.ContractNo, input.ContractId, input.RemindType, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            IList<ReceiptsPlansDto> list = ObjectMapper.Map<List<ReceiptsPlans>, List<ReceiptsPlansDto>>(unsortedlist.Items);

            // 分页
            return new PagedResultDto<ReceiptsPlansDto>(unsortedlist.TotalCount, list as IReadOnlyList<ReceiptsPlansDto>);

        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> UpdateAsync(ReceiptsPlansDto input)
        {
            var data = ObjectMapper.Map<ReceiptsPlansDto, ReceiptsPlans>(input);
            await ValidateRelationDataExists(data);
            // 1.2 校验关联数据是否存在
            var oldReceivablePlan = await _receiptsPlansRepository.GetAsync(input.Id);
            if (oldReceivablePlan == null)
            {
                throw new Exception(L[string.Empty]);
            }
            // 1.3 如果已经有对应的回款，则不允许编辑
            if (oldReceivablePlan.ReceivableId.HasValue)
            {
                throw new Exception(L["RECEIVABLE_PLAN_UPDATE_FAIL"]);
            }

            // 2. 更新回款计划
            var result = await _receiptsPlansRepository.UpdateAsync(data);

            return result != null;
        }
        #endregion

        #region 
        public async Task<int> GetRemindCount(Guid userId)
        {
            return await _receiptsPlansRepository.GetReceivablePlanCountByRemind(userId);
        }
        #endregion

        #endregion

        #region Utility
        private async Task ValidateRelationDataExists(ReceiptsPlans input)
        {
            // 校验负责人存在
            //if (input.OwnerUserId.HasValue)
            //{
            //    adminUserApi.validateUser(input.OwnerUserId());
            //}

            // 校验合同存在
            if (input.ContractId.HasValue)
            {
                var contract = await _contractRepository.GetAsync(input.ContractId.Value);
                input.CustomerId = contract.CustomerId.Value;
            }
        }
        #endregion
    }
}
