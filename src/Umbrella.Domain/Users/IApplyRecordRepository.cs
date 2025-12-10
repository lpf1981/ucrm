/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：申请记录的仓储类接口
* │　作    者：David.Liu
* │
* │　版    本：0.01
* │　创建时间：chingcy - 20201223
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Users
* │　类    名：IApplyRecordRepository
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Users
{
    public interface IApplyRecordRepository : IRepository<ApplyRecord, Guid>
    {
        /// <summary>
        /// 分页加载申请记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<UmbrellaPagedResult<ApplyRecord>> GetPagedListAsync(string applyName, string companyName, string phone, DateTime? startDate, DateTime? endDate, int skipCount, int maxResultCount, string sorting, bool includeDetails, CancellationToken cancellationToken);

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="applyName">申请人</param>
        /// <param name="companyName">公司名</param>
        /// <param name="emailAddress">邮箱地址</param>
        /// <param name="taxNo">税号</param>
        /// <returns>存在返回true,否则false</returns>
        Task<bool> IsExitAsync(string applyName, string companyName, string emailAddress, string taxNo);

        /// <summary>
        /// 审核申请
        /// </summary>
        /// <param name="input">审核数据</param>
        /// <returns>成功返回true,否则false</returns>
        Task<ApplyRecord> AuditAsync(Guid id, string auditNote,int state);

    }
}
