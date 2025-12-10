using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Sales;
using Volo.Abp.Application.Dtos;
using Volo.Abp.ObjectMapping;

namespace Umbrella.Crm.System
{
    public class OperateLogAppService : UmbrellaCrmAppService, IOperateLogAppService
    {
        #region Fields

        private readonly IOperateLogRepository _operateLogRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="applySalesOpportunitiesRepository">机会申请模块</param>
        /// <param name="repository">项目</param>
        public OperateLogAppService(
            IOperateLogRepository operateLogRepository)
        {
            _operateLogRepository = operateLogRepository;
        }
        #endregion

        #region Methods

        #region
        public async Task<Guid> CreateAsync(CreateOperateLogDto input)
        {
            var data = ObjectMapper.Map<CreateOperateLogDto, OperateLog>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _operateLogRepository.InsertAsync(data);
            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region
        public async Task<PagedResultDto<OperateLogDto>> GetPagedListAsync(PagedOperateLogDto input)
        {
            var result = await _operateLogRepository.GetPagedListAsync(input.DataId, input.DataIType, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<OperateLog>, List<OperateLogDto>>(result.Items);

            return new PagedResultDto<OperateLogDto>(result.TotalCount, list);
        }
        #endregion

        #endregion
    }
}
