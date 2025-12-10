using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 考勤设置
    /// </summary>
    public interface IAttendanceSettingAppService : IApplicationService
    {
        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">新增数据</param>
        /// <returns>返回新增ID</returns>
        Task<Guid> CreateAsync(CreateAttendanceSettingDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<AttendanceSettingDto> GetAsync(Guid id);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        Task<PagedResultDto<AttendanceSettingDto>> GetPagedListAsync(PagedAttendanceSettingDto input);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateAsync(AttendanceSettingDto input);
    }
}
