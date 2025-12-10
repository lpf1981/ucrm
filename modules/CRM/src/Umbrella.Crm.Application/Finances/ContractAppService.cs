using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Configurations;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Products;
using Umbrella.Crm.Sales;
using Umbrella.Crm.Settings;
using Umbrella.Tools;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Settings;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class ContractAppService : UmbrellaCrmAppService, IContractAppService
    {
        #region Fields
        private readonly IContractRepository _contractRepository;
        private readonly IContactsInfoRepository _contactsInfoRepository;
        private readonly IContractProductsRepository _ContractProductsRepository;
        private readonly IProductAppService _productAppService;
        private readonly IAuditRecordRepository _auditRecordRepository;
        private readonly ITaskReminderRepository _taskReminderRepository;
        private readonly IReceiptsRecordRepository _receiptsRecordRepository;
        private readonly IBusinessRepository _businessRepository;
        private readonly ICustomerInfoRepository _customerInfoRepository;
        private readonly IRepository<Volo.Abp.Identity.IdentityUser, Guid> _userRepository;
        private readonly IOpportunitiesRelationshipAppService _opportunitiesRelationshipAppService;
        private readonly ISettingProvider _settingProvider;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="contractRepository">合同</param>
        /// <param name="auditRecordRepository">审核记录</param>
        /// <param name="taskReminderRepository">任务提醒</param>
        /// <param name="receiptsRecordRepository">回款</param>
        /// <param name="opportunitiesRelationshipAppService">机会关系</param>
        /// <param name="settingProvider">配置</param>
        /// <param name="factory">缓存</param>
        public ContractAppService(
            IContractRepository contractRepository,
            IAuditRecordRepository auditRecordRepository,
            ITaskReminderRepository taskReminderRepository,
            IReceiptsRecordRepository receiptsRecordRepository,
            IOpportunitiesRelationshipAppService opportunitiesRelationshipAppService,
            ISettingProvider settingProvider)
        {
            _contractRepository = contractRepository;
            _auditRecordRepository = auditRecordRepository;
            _taskReminderRepository = taskReminderRepository;
            _receiptsRecordRepository = receiptsRecordRepository;
            _opportunitiesRelationshipAppService = opportunitiesRelationshipAppService;
            _settingProvider = settingProvider;
        }
        #endregion

        #region Methods

        #region 添加项目关联项

        /// <summary>
        /// 添加项目关联项
        /// </summary>
        /// <param name="input">数据实体</param>
        /// <returns>返回添加的数据ID</returns>
        public async Task<Guid> CreateAsync(CreateContractDto input)
        {
            var contract = ObjectMapper.Map<CreateContractDto, Contract>(input);

            // 1.1 校验产品项的有效性
            var contractProducts = await ValidateContractProducts(contract.ContractProducts);

            // 1.2 校验关联字段
            await ValidateRelationDataExists(contract);

            // 1.3 生成序号并检查唯一性
            SecureRandomNumberGenerator _noGenerator = new SecureRandomNumberGenerator();
            var no = await _noGenerator.GenerateAsync("crm");
            if (await _contractRepository.AnyAsync(c => c.ContractNumber == no))
            {
                throw new BusinessException("CONTRACT_NO_EXISTS");
            }

            // 2.1 插入合同
            contract.ContractNumber = no;
            contract.TenantId = CurrentTenant.Id;
            CalculateTotalPrice(contract, contractProducts);
            var _contract_result = await _contractRepository.InsertAsync(contract);

            // 2.2 插入合同商品
            if (contractProducts.Any())
            {
                foreach (var product in contractProducts)
                {
                    product.ContractId = contract.Id;
                    product.TenantId = CurrentTenant.Id;
                }

                await _ContractProductsRepository.InsertManyAsync(contractProducts);
            }

            // 3. 创建数据权限
            await _opportunitiesRelationshipAppService.CreateAsync(new CreateOpportunitiesRelationshipDto
            {
                UserId = contract.OwnerUserId,
                DataType = (int)DataTypes.CRM_CONTRACT,
                DataId = contract.Id,
                Level = (int)LevelEnum.Owner
            });

            // 4. 记录操作日志上下文（可用日志作用域或其它方式）

            // 5. 返回合同 ID
            return contract.Id;
        }
        #endregion

        #region 删除项目关联项

        /// <summary>
        /// 删除项目关联项
        /// </summary>
        /// <param name="id">关联项ID</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                // 1.1 校验存在
                var contract = await GetAsync(id);

                // 1.2 如果被 CrmReceivableDO 所使用，则不允许删除
                if (await _receiptsRecordRepository.GetCountByContractAsync(contract.Id) > 0)
                {
                    throw new Exception(L["CONTRACT_DELETE_FAIL"]);
                }

                // 2.1 删除合同
                await _contractRepository.DeleteAsync(id);

                // 2.2 删除数据权限
                await _opportunitiesRelationshipAppService.DeleteAsync((int)DataTypes.CRM_CONTRACT, id);

                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        public async Task<ContractDto> GetAsync(Guid id)
        {

                     var result = await _contractRepository.GetAsync(id);
                     if (result == null)
                     {
                         return null;
                     }

                     return ObjectMapper.Map<Contract, ContractDto>(result);

        }
        #endregion

        #region 更新

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="input">合同实体数据</param>
        /// <returns>返回更新后的数据</returns>
        public async Task<bool> UpdateAsync(ContractDto input)
        {
            if (string.IsNullOrEmpty(input.ContractNumber))
            {
                throw new Exception(L["合同编号不能为空"]);
            }

            // 1.1 校验存在
            var contract = await GetAsync(input.Id);
            if (contract == null)
            {
                throw new Exception(L["合同不能为空"]);
            }

            // 1.2 只有草稿、审批中，可以编辑；
            if (contract.State != (int)CrmStatusTypes.Newly && contract.State != (int)CrmStatusTypes.Auditing)
            {
                throw new Exception(L["CONTRACT_UPDATE_FAIL_NOT_DRAFT"]);
            }
            var entity = ObjectMapper.Map<ContractDto, Contract>(input);
            // 1.3 校验产品项的有效性
            var contractProducts = await ValidateContractProducts(entity.ContractProducts);
            // 1.4 校验关联字段
            await ValidateRelationDataExists(entity);

            // 2.1 更新合同

            CalculateTotalPrice(entity, contractProducts);
            var result = await _contractRepository.UpdateAsync(entity);

            // 2.2 更新合同关联商品
            await UpdateContractProduct(entity.Id, contractProducts);

            // 3. 记录操作日志上下文

            return true;
        }
        #endregion

        #region 作废指定合同

        /// <summary>
        /// 作废指定合同
        /// </summary>
        /// <param name="contractId">合同编号</param>
        /// <param name="remarks">结果</param>
        /// <param name="isEffective">是否生效</param>
        /// <returns>操作成功返回True,否则False</returns>
        public async Task<bool> AuditContract(Guid contractId, string remarks, bool isEffective)
        {
            var contract = await _contractRepository.GetAsync(contractId);
            if (contract != null)
            {
                int state = isEffective ? (int)CrmStatusTypes.Audited : (int)CrmStatusTypes.AuditRejected;
                contract.State = state;
                var result = await _contractRepository.UpdateAsync(contract);

                AuditRecord record = new AuditRecord
                {
                    RecordId = contractId,
                    State = state,
                    RecordType = (int)AuditTypes.ContractAudit,
                    AuditReason = remarks,
                };
                await _auditRecordRepository.InsertAsync(record);
                TaskReminder task = new TaskReminder
                {
                    ReceiverId = contract.CreatorId,
                    CorrelationId = contractId,
                    BusinessType = (int)AuditTypes.ContractAudit,
                    Attachments = record.Attachments,
                    Details = string.Format(L["AuditNoticeMessage"], L["ContractAudit"], contract.ContractNumber),
                    State = (int)CrmStatusTypes.Newly,
                    TaskTitle = string.Format(L["AuditNoticeTip"], L["ContractAudit"], contract.ContractNumber),
                    TaskType = (int)MessageTypes.AuditNotice,
                };
                var _taskReminder = await _taskReminderRepository.InsertAsync(task);

                await CurrentUnitOfWork.SaveChangesAsync();
                return true;
            }

            return false;
        }
        #endregion

        #region 根据条件查询数据

        /// <summary>
        /// 根据条件查询数据
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回列表数据</returns>
        public async Task<List<ContractDto>> SearchContract(PagedContractDto input)
        {
                    var result = await _contractRepository.GetAllList(input.ContractNumber, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

                    return ObjectMapper.Map<List<Contract>, List<ContractDto>>(result);

        }
        #endregion

        #region 判断是否存在相同数据

        /// <summary>
        /// 判断是否存在相同数据
        /// </summary>
        /// <param name="contractSN">合同编号</param>
        /// <returns>存在返回True,否则False</returns>
        public async Task<bool> IsExist(string contractSN)
        {
            return await _contractRepository.IsExist(contractSN);
        }
        #endregion

        #region 获取分页列表

        /// <summary>
        /// 获取分页列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<ContractDto>> GetPagedListAsync(PagedContractDto input)
        {
                    var unsortedlist = await _contractRepository.GetPagedListAsync(input.Keyword, input.ContractNumber, input.MinAmount, input.MaxAmount, input.CustomerId, input.CustomerName, input.BusinessId, input.ContractType, input.State, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

                    List<ContractDto> list = ObjectMapper.Map<List<Contract>, List<ContractDto>>(unsortedlist.Items);

                    // 分页
                    return new PagedResultDto<ContractDto>(unsortedlist.TotalCount, list);

        }
        #endregion

        #region 跟新合同的跟进记录

        /// <summary>
        /// 跟新合同的跟进记录
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="contactNextTime">下一次跟进时间</param>
        /// <param name="contactLastContent">下一次需要跟进的内容</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task UpdateContractFollowUp(Guid id, DateTime contactNextTime, string contactLastContent)
        {
            // 1.1 校验存在
            var data = await _contractRepository.GetAsync(id);
            if (data == null)
            {
                throw new UserFriendlyException(string.Empty);
            }

            //// 2. 更新客户的跟进信息
            //data.ContactNextTime = contactNextTime;
            //data.ContactLastTime = DateTime.Now;
            //data.ContactLastContent = contactLastContent;
            //await _customerInfoRepository.UpdateAsync(customer);
        }
        #endregion

        #region 合同转移

        /// <summary>
        /// 合同转移
        /// </summary>
        /// <param name="input">转移数据</param>
        /// <param name="userId">转移的用户</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> TransferContract(ContractTransferDto input, Guid userId)
        {
            // 1. 校验合同是否存在
            var contract = await GetAsync(input.ContractId.Value);
            if (contract == null)
            {
                throw new Exception(L[string.Empty]);
            }

            // 2.1 数据权限转移
            OpportunitiesTransferLogDto trans = new OpportunitiesTransferLogDto
            {
                DataType = (int)DataTypes.CRM_CONTACT,
                DataId = input.ContractId.Value,
                ToTransferUserId = input.NewOwnerUserId.Value,
            };
            return await _opportunitiesRelationshipAppService.TransferRelationship(trans, userId);
        }
        #endregion

        #region 合同送审

        /// <summary>
        /// 合同送审
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task SubmitContract(Guid id, Guid userId)
        {
            // 1. 校验合同是否在审批
            var contract = await GetAsync(id);
            if (contract == null)
            {
                throw new Exception(L[string.Empty]);
            }

            if (contract.State != (int)AuditedStatusTypes.Newly)
            {
                throw new Exception(L["CONTRACT_SUBMIT_FAIL_NOT_DRAFT"]);
            }

            // 2. 创建合同审批流程实例
            //string processInstanceId = bpmProcessInstanceApi.createProcessInstance(userId, new BpmProcessInstanceCreateReqDTO()
            //        .setProcessDefinitionKey(BPM_PROCESS_DEFINITION_KEY).setBusinessKey(String.valueOf(id))).getCheckedData();
            string processInstanceId = "";

            // 3. 更新合同工作流编号
            contract.ProcessInstanceId = processInstanceId;
            contract.State = (int)AuditedStatusTypes.Auditing;
            await UpdateAsync(contract);
        }
        #endregion

        public async Task<int> GetAuditContractCount(Guid userId)
        {
            return await _contractRepository.GetAuditContractCount(userId);
        }

        public async Task<int> GetRemindContractCount(Guid userId)
        {
            var config = await _settingProvider.GetOrNullAsync(ContractSettingNames.NotifyEnabled);
            var day = await _settingProvider.GetOrNullAsync(ContractSettingNames.NotifyDays);
            if (config == null || config == "false")
            {
                return 0;
            }
            return await _contractRepository.GetCountByRemind(userId, int.Parse(day));
        }

        public async Task<List<SimpleContractDto>> GetSimpleList(Guid customerId)
        {
                    var list = await _contractRepository.GetByCustomerAsync(customerId);
                    var result = new List<SimpleContractDto>();
                    foreach (var m in list)
                    {
                        SimpleContractDto data = new SimpleContractDto();
                        data.Id = m.Id;
                        data.Name = m.ContractName;
                        data.No = m.ContractNumber;
                        result.Add(data);
                    }
                    return result;

        }
        #endregion

        #region Utility

        private async Task<List<ContractProducts>> ValidateContractProducts(List<ContractProducts> list)
        {
            // 1. 校验产品存在
            var ids = list.Where(c => c.ProductId != null).Select(c => c.ProductId.Value).ToList();
            await _productAppService.ValidProductList(ids);
            // 2. 转化为 CrmContractProductDO 列表
            return list;
        }

        /// <summary>
        /// 校验关联数据是否存在
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task ValidateRelationDataExists(Contract input)
        {
            // 1. 校验客户
            if (input.CustomerId.HasValue)
            {
                if (!await _customerInfoRepository.AnyAsync(c => c.Id == input.CustomerId))
                {
                    throw new Exception("");
                }
            }
            // 2. 校验负责人
            if (input.OwnerUserId != Guid.Empty)
            {
                if (!await _userRepository.AnyAsync(c => c.Id == input.OwnerUserId))
                {
                    throw new Exception("");
                }
                
            }
            // 3. 如果有关联商机，则需要校验存在
            if (input.BusinessId.HasValue)
            {
                if (!await _businessRepository.AnyAsync(c => c.Id == input.BusinessId))
                {
                    throw new Exception("");
                }
            }
            // 4. 校验签约相关字段
            if (input.SigningStaffId.HasValue)
            {
                if (!await _contactsInfoRepository.AnyAsync(c => c.Id == input.SigningStaffId))
                {
                    throw new Exception("");
                }
            }
            if (input.SignUserId.HasValue)
            {
                if (!await _userRepository.AnyAsync(c => c.Id == input.SignUserId))
                {
                    throw new Exception("");
                }
            }
        }

        private void CalculateTotalPrice(Contract contract, List<ContractProducts> contractProducts)
        {
            // 计算产品总价
            var totalProductPrice = contractProducts
                .Where(p => p.TotalPrice.HasValue)
                .Select(p => p.TotalPrice.Value)
                .Aggregate(0, (sum, price) => sum + price);

            // 计算折扣金额
            var discountPrice = PriceMultiplyPercent(totalProductPrice, contract.DiscountPercent);

            // 设置最终总价
            contract.PaidAmount = totalProductPrice - discountPrice;
        }

        private  int? PriceMultiplyPercent(int? price, int? percent, int scale = 2)
        {
            if (price == null || percent == null)
            {
                return null;
            }

            // 相当于 price * percent / 100，保留 scale 位小数，四舍五入
            return (int)Math.Round((decimal)(price.Value * percent.Value / 100), scale, MidpointRounding.AwayFromZero);
        }

        private async Task UpdateContractProduct(Guid id, List<ContractProducts> newList)
        {
            var oldList = await _ContractProductsRepository.GetListAsync(c=>c.ContractId == id);

            // 自定义 DiffList 方法：返回 [新增, 更新, 删除]
            var diffList = DiffList(oldList, newList,
                (oldItem, newItem) => oldItem.Id == newItem.Id);

            var toAdd = diffList[0];
            var toUpdate = diffList[1];
            var toDelete = diffList[2];

            if (toAdd?.Any() == true)
            {
                foreach (var item in toAdd)
                {
                    item.ContractId = id;
                }
                await _ContractProductsRepository.InsertManyAsync(toAdd);
            }

            if (toUpdate?.Any() == true)
            {
                await _ContractProductsRepository.UpdateManyAsync(toUpdate);
            }

            if (toDelete?.Any() == true)
            {
                var deleteIds = toDelete.Select(x => x.Id).ToList();
            }
        }

        public static List<List<T>> DiffList<T>(List<T> oldList,List<T> newList,Func<T, T, bool> idEqualsFunc)
        {
            var toAdd = newList
                .Where(newItem => !oldList.Any(oldItem => idEqualsFunc(oldItem, newItem)))
                .ToList();

            var toUpdate = newList
                .Where(newItem => oldList.Any(oldItem => idEqualsFunc(oldItem, newItem)))
                .ToList();

            var toDelete = oldList
                .Where(oldItem => !newList.Any(newItem => idEqualsFunc(oldItem, newItem)))
                .ToList();

            return new List<List<T>> { toAdd, toUpdate, toDelete };
        }
        #endregion
    }
}
