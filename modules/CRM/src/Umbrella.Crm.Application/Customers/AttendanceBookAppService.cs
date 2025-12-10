using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Tools;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 考勤业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class AttendanceBookAppService : UmbrellaCrmAppService, IAttendanceBookAppService
    {
        #region Fields

        /// <summary>
        /// 考勤模块
        /// </summary>
        private readonly IAttendanceBookRepository _attendanceBookRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="attendanceBookRepository">考勤仓储</param>
        public AttendanceBookAppService(
            IAttendanceBookRepository attendanceBookRepository)
        {
            _attendanceBookRepository = attendanceBookRepository;
        }
        #endregion

        #region Methods

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">新增数据</param>
        /// <returns>返回新增ID</returns>
        public async Task<Guid> CreateAsync(CreateAttendanceBookDto input)
        {
            var model = ObjectMapper.Map<CreateAttendanceBookDto, AttendanceBook>(input);
            model.TenantId = CurrentTenant.Id;
            var result = await _attendanceBookRepository.InsertAsync(model);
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
                await _attendanceBookRepository.DeleteAsync(id);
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
        public async Task<AttendanceBookDto> GetAsync(Guid id)
        {
            var result = await _attendanceBookRepository.GetAsync(id);
            return ObjectMapper.Map<AttendanceBook, AttendanceBookDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<AttendanceBookDto>> GetPagedListAsync(PagedAttendanceBookDto input)
        {

            var result = await _attendanceBookRepository.GetPagedListAsync(input.CustomerId, input.SkipCount, input.MaxResultCount, string.Empty, false, default);
            // 分页
            var list = ObjectMapper.Map<List<AttendanceBook>, List<AttendanceBookDto>>(result.Items);

            return new PagedResultDto<AttendanceBookDto>(result.TotalCount, list);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(AttendanceBookDto input)
        {
            var entity = ObjectMapper.Map<AttendanceBookDto, AttendanceBook>(input);
            var result = await _attendanceBookRepository.UpdateAsync(entity);
            return !(result == null);
        }
        #endregion

        #endregion

    }
}
