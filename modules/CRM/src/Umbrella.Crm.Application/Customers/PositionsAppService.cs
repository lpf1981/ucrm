using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 职位业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class PositionsAppService : UmbrellaCrmAppService, IPositionsAppService
    {
        #region Fields

        /// <summary>
        /// 项目模块
        /// </summary>
        private readonly IPositionsRepository _positionsRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dailyLogsRepository">工作日志</param>
        public PositionsAppService(
            IPositionsRepository positionsRepository)
        {
            _positionsRepository = positionsRepository;
        }
        #endregion

        #region Methods

        #region 按条件查询信息

        /// <summary>
        /// 按条件查询信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<PositionsDto>> GetPagedListAsync(PagedPositionsDto input)
        {
            var result = await _positionsRepository.GetPagedListAsync(input.Keyword, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<Positions>, List<PositionsDto>>(result.Items);

            return new PagedResultDto<PositionsDto>(result.TotalCount, list);
        }
        #endregion

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        public async Task<Guid> CreateAsync(CreatePositionsDto input)
        {
            var data = ObjectMapper.Map<CreatePositionsDto, Positions>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _positionsRepository.InsertAsync(data);
            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        public async Task<PositionsDto> GetAsync(Guid id)
        {
            var result = await _positionsRepository.GetAsync(id);
            return ObjectMapper.Map<Positions, PositionsDto>(result);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(PositionsDto input)
        {
            var entity = ObjectMapper.Map<PositionsDto, Positions>(input);
            var result = await _positionsRepository.UpdateAsync(entity);

            return true;
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                await _positionsRepository.DeleteAsync(id);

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
