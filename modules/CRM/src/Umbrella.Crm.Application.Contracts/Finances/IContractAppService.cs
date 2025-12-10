using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 合同业务类
    /// </summary>
    public interface IContractAppService: IApplicationService
    {
        /// <summary>
        /// 查询数据
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回列表</returns>
        Task<List<ContractDto>> SearchContract(PagedContractDto input);

        /// <summary>
        /// 审核指定合同
        /// </summary>
        /// <param name="contractId">合同编号</param>
        /// <param name="remarks">结果</param>
        /// <param name="isEffective">是否生效</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> AuditContract(Guid contractId, string remarks, bool isEffective);

        /// <summary>
        /// 判断是否存在相同数据
        /// </summary>
        /// <param name="contractSN">合同编号</param>
        /// <returns>存在返回true,否则false</returns>
        Task<bool> IsExist(string contractSN);

        /// <summary>
        /// 获取收款记录列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<PagedResultDto<ContractDto>> GetPagedListAsync(PagedContractDto input);

        /// <summary>
        /// 添加项目关联项
        /// </summary>
        /// <param name="input">数据实体</param>
        /// <returns>返回添加的数据ID</returns>
        Task<Guid> CreateAsync(CreateContractDto input);

        /// <summary>
        /// 删除项目关联项
        /// </summary>
        /// <param name="id">关联项ID</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<ContractDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="input">更新的数据</param>
        /// <returns>跟新成功返回true,否则false</returns>
        Task<bool> UpdateAsync(ContractDto input);

        /// <summary>
        /// 跟新合同的跟进记录
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="contactNextTime">下一次跟进时间</param>
        /// <param name="contactLastContent">下一次需要跟进的内容</param>
        /// <returns>成功返回-true,否则false</returns>
        Task UpdateContractFollowUp(Guid id, DateTime contactNextTime, string contactLastContent);

        /// <summary>
        /// 转移合同
        /// </summary>
        /// <param name="input">条件</param>
        /// <param name="userId">用户</param>
        /// <returns></returns>
        Task<bool> TransferContract(ContractTransferDto input, Guid userId);

        /// <summary>
        /// 合同送审
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task SubmitContract(Guid id, Guid userId);

        Task<int> GetAuditContractCount(Guid userId);

        Task<int> GetRemindContractCount(Guid userId);
        
        Task<List<SimpleContractDto>> GetSimpleList(Guid customerId);
    }
}
