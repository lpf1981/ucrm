using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public interface IBusinessCardSharedAppService : IApplicationService
    {
        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="cardId"></param>
        /// <param name="userId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        Task<BusinessCardSharedDto> GetBusinessCardSharedAsync(Guid cardId, Guid userId, string date, Guid? forwardUserId);

        /// <summary>
        /// 统计今日分享量
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        Task<int> TodayShare(Guid cardId, string date);

        /// <summary>
        /// 分享名片
        /// </summary>
        /// <param name="cardId"></param>
        /// <returns></returns>
        Task<int> UserShare(Guid cardId);

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        Task<Guid> CreateAsync(CreateBusinessCardSharedDto input);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        Task<BusinessCardSharedDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateAsync(BusinessCardSharedDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);
    }
}
