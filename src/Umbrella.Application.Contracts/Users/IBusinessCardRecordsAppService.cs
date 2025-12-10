using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public interface IBusinessCardRecordsAppService : IApplicationService
    {
        /// <summary>
        /// 获取名片浏览数量
        /// </summary>
        /// <returns></returns>
        Task<int> GetCountAsync(Guid BusinessCardId);

        /// <summary>
        /// 用户是否浏览
        /// </summary>
        /// <returns></returns>
        Task<BusinessCardRecordsDto> IsExistAsync(Guid userId, Guid BusinessCardId, string date);

        /// <summary>
        /// 统计今日查看量
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        Task<int> TodayViewAsync(Guid cardId, string date);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="businessCardId"></param>
        /// <param name="skipCount"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="sorting"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<PagedResultDto<BusinessCardRecordsDto>> GetPagedListAsync(PagedBusinessCardRecordsDto input);

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        Task<Guid> CreateAsync(CreateBusinessCardRecordsDto input);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        Task<BusinessCardRecordsDto> GetAsync(Guid id);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);
    }
}
