using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 考勤业务类
    /// </summary>
    public interface IAttendanceBookAppService : IApplicationService
    {
        /// <summary>
        /// 创建数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public Task<Guid> CreateAsync(CreateAttendanceBookDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<AttendanceBookDto> GetAsync(Guid id);

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<AttendanceBookDto>> GetPagedListAsync(PagedAttendanceBookDto input);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(AttendanceBookDto input);
    }
}
