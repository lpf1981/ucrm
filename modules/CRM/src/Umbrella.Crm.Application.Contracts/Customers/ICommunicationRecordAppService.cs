/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：通讯记录的接口类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200414
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Customers
* │　类    名：ICommunicationRecordService
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 通讯记录的接口类
    /// </summary>
    public interface ICommunicationRecordAppService : IApplicationService
    {
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="idlist">数据ID，用','隔开</param>
        /// <returns>删除成功返回true,否则false</returns>
        Task<bool> DeleteList(List<Guid> idlist);
    }
}
