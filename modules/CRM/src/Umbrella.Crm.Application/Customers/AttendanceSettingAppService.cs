using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 考勤设置业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class AttendanceSettingAppService : UmbrellaCrmAppService, IAttendanceSettingAppService
    {
        #region Fields

        /// <summary>
        /// 考勤模块
        /// </summary>
        private readonly IAttendanceSettingRepository _attendanceSettingRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="attendanceSettingRepository">考勤设置</param>
        public AttendanceSettingAppService(
            IAttendanceSettingRepository attendanceSettingRepository)
        {
            _attendanceSettingRepository = attendanceSettingRepository;
        }
        #endregion

        #region Methods

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">新增数据</param>
        /// <returns>返回新增ID</returns>
        public async Task<Guid> CreateAsync(CreateAttendanceSettingDto input)
        {
            var model = ObjectMapper.Map<CreateAttendanceSettingDto, AttendanceSetting>(input);
            model.TenantId = CurrentTenant.Id;
            var result = await _attendanceSettingRepository.InsertAsync(model);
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
            await _attendanceSettingRepository.DeleteAsync(id);
            return true;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        public async Task<AttendanceSettingDto> GetAsync(Guid id)
        {
            var result = await _attendanceSettingRepository.GetAsync(id);
            return ObjectMapper.Map<AttendanceSetting, AttendanceSettingDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<AttendanceSettingDto>> GetPagedListAsync(PagedAttendanceSettingDto input)
        {
            var result = await _attendanceSettingRepository.GetPagedListAsync(input.Keyword, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<AttendanceSetting>, List<AttendanceSettingDto>>(result.Items);

            return new PagedResultDto<AttendanceSettingDto>(result.TotalCount, list);

        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(AttendanceSettingDto input)
        {
            var entity = ObjectMapper.Map<AttendanceSettingDto, AttendanceSetting>(input);
            var result = await _attendanceSettingRepository.UpdateAsync(entity);
            return !(result == null);
        }
        #endregion

        #endregion
    }
}
