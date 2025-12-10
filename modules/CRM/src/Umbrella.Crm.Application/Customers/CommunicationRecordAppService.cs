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
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 通讯记录的接口类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class CommunicationRecordAppService : UmbrellaCrmAppService, ICommunicationRecordAppService
    {
        #region Fields

        /// <summary>
        /// 考勤模块
        /// </summary>
        private readonly ICommunicationRecordRepository _communicationRecordRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="communicationRecordRepository">通讯录仓储</param>
        public CommunicationRecordAppService(
            ICommunicationRecordRepository communicationRecordRepository)
        {
            _communicationRecordRepository = communicationRecordRepository;
        }
        #endregion

        #region Methods

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">新增数据</param>
        /// <returns>返回新增ID</returns>
        public async Task<Guid> CreateAsync(CreateCommunicationRecordDto input)
        {
            var model = ObjectMapper.Map<CreateCommunicationRecordDto, CommunicationRecord>(input);
            model.TenantId = CurrentTenant.Id;
            var result = await _communicationRecordRepository.InsertAsync(model);
            return result.Id;
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                await _communicationRecordRepository.DeleteAsync(id);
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
        public async Task<CommunicationRecordDto> GetAsync(Guid id)
        {
            var result = await _communicationRecordRepository.GetAsync(id);
            return ObjectMapper.Map<CommunicationRecord, CommunicationRecordDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<CommunicationRecordDto>> GetPagedListAsync(PagedCommunicationRecordDto input)
        {

            var result = await _communicationRecordRepository.GetPagedListAsync(input.Keyword, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<CommunicationRecord>, List<CommunicationRecordDto>>(result.Items);

            return new PagedResultDto<CommunicationRecordDto>(result.TotalCount, list);

        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(CommunicationRecordDto input)
        {
            var entity = ObjectMapper.Map<CommunicationRecordDto, CommunicationRecord>(input);
            var result = await _communicationRecordRepository.UpdateAsync(entity);
            return !(result == null);
        }
        #endregion

        #region 批量删除

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="idlist">数据ID，用','隔开</param>
        /// <returns>删除成功返回True,否则False</returns>
        public async Task<bool> DeleteList(List<Guid> idList)
        {
            try
            {
                await _communicationRecordRepository.DeleteManyAsync(idList);
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #endregion

    }
}
