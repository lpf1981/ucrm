using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Configurations;
using Umbrella.Enums;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class RewardPointsHistoryAppService : ApplicationService, IRewardPointsHistoryAppService
    {
        #region Fields
        private readonly IRewardPointsHistoryRepository _rewardPointsHistoryRepository;
        private readonly RewardPointsSettings _rewardPointsSettings;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public RewardPointsHistoryAppService(
            IRewardPointsHistoryRepository rewardPointsHistoryRepository)
        {
            _rewardPointsHistoryRepository = rewardPointsHistoryRepository;
        }

        #endregion

        #region Methods

        #region 加载奖励积分历史记录

        /// <summary>
        /// 分页查询奖励积分历史记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<RewardPointsHistoryDto>> GetAllAsync(PagedRewardPointsHistoryDto input)
        {
            var unsortedlist = await _rewardPointsHistoryRepository.GetPagedListAsync(input.UserId, input.StoreId, input.OrderGuid, input.PointType, input.ShowNotActivated, input.StartTime, input.EndTime, input.SkipCount, input.MaxResultCount);
            List<RewardPointsHistoryDto> list = ObjectMapper.Map<List<RewardPointsHistory>, List<RewardPointsHistoryDto>>(unsortedlist.Items);

            // 分页
            return new PagedResultDto<RewardPointsHistoryDto>(unsortedlist.TotalCount, list);
        }

        #endregion

        #region 查询所有的记录

        /// <summary>
        /// 查询所有的记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回数据 列表</returns>
        public async Task<List<RewardPointsHistoryDto>> GetAllListAsync(PagedRewardPointsHistoryDto input)
        {

            var unsortedlist = await _rewardPointsHistoryRepository.GetAllListAsync(input.UserId, input.StoreId.Value, input.OrderGuid, input.PointType, input.StartTime, input.EndTime, input.ShowNotActivated);

            List<RewardPointsHistoryDto> list = ObjectMapper.Map<List<RewardPointsHistory>, List<RewardPointsHistoryDto>>(unsortedlist);

            // 分页
            return list;
        }
        #endregion

        #region 获得奖励积分余额

        /// <summary>
        /// 获得奖励积分余额
        /// </summary>
        /// <param name="customerId">用户ID</param>
        /// <param name="storeId">店铺ID</param>
        /// <returns>余额</returns>
        public async Task<int> GetRewardPointsBalanceAsync(Guid customerId, Guid storeId)
        {
           return await _rewardPointsHistoryRepository.GetRewardPointsBalance(customerId, storeId); 

        }
        #endregion

        #region 每个订单获得减少的奖励积分余额

        /// <summary>
        /// 每个订单获得减少的奖励积分余额
        /// </summary>
        /// <param name="rewardPointsBalance">奖励积分余额</param>
        /// <returns>减少的余额</returns>
        public async Task<int> GetReducedPointsBalanceAsync(int rewardPointsBalance)
        {
            return await Task.Run(() =>
            {
                if (_rewardPointsSettings.MaximumRewardPointsToUsePerOrder > 0 && rewardPointsBalance > _rewardPointsSettings.MaximumRewardPointsToUsePerOrder)
                {
                    return _rewardPointsSettings.MaximumRewardPointsToUsePerOrder;
                }

                return rewardPointsBalance;
            });
        }
        #endregion

        #region 添加奖励积分历史记录

        /// <summary>
        /// 添加奖励积分历史记录
        /// </summary>
        /// <param name="customer">用户</param>
        /// <param name="points">要添加的点数</param>
        /// <param name="storeId">店铺ID</param>
        /// <param name="message">消息</param>
        /// <param name="usedWithOrder">兑换（消费）积分作为付款的顺序</param>
        /// <param name="usedAmount">使用量</param>
        /// <param name="activatingDate">激活奖励积分的日期和时间；为空则立即激活</param>
        /// <param name="endDate">奖励积分不再有效的日期和时间；传递null以添加日期无条件点数</param>
        /// <returns>奖励积分历史记录条目标识符</returns>
        public async Task<Guid> AddRewardPointsHistoryEntryAsync(
            Guid userId,
            int points,
            Guid storeId,
            string message = "",
            Guid? usedWithOrder = null,
            int usedAmount = 0,
            DateTime? activatingDate = null,
            DateTime? endDate = null)
        {
            return await _rewardPointsHistoryRepository.AddRewardPointsHistoryEntry(userId, points, storeId, message, usedWithOrder, usedAmount, activatingDate, endDate);
        }
        #endregion

        #region 获取奖励点历史记录条目

        /// <summary>
        /// 获取奖励点历史记录条目
        /// </summary>
        /// <param name="input">奖励积分历史记录条目标识符</param>
        /// <returns>奖励积分历史记录条目</returns>
        public async Task<RewardPointsHistoryDto> GetAsync(Guid input)
        {
            var result = await _rewardPointsHistoryRepository.GetAsync(input);
            return ObjectMapper.Map<RewardPointsHistory, RewardPointsHistoryDto>(result);
        }
        #endregion

        #region 插入奖励点历史记录条目

        /// <summary>
        /// 插入奖励点历史记录条目
        /// </summary>
        /// <param name="input">奖励积分历史记录条目</param>
        /// <returns>返回插入的数据</returns>
        public async Task<Guid> CreateAsync(CreateRewardPointsHistoryDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            var entity = ObjectMapper.Map<CreateRewardPointsHistoryDto, RewardPointsHistory>(input);
            var result = await _rewardPointsHistoryRepository.InsertAsync(entity);
            return result.Id;
        }
        #endregion

        #region 更新奖励积分历史记录条目

        /// <summary>
        /// 更新奖励积分历史记录条目
        /// </summary>
        /// <param name="input">奖励积分历史记录条目</param>
        /// <returns>返回更新的数据</returns>
        public async Task<bool> UpdateAsync(RewardPointsHistoryDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }
            var entity = ObjectMapper.Map<RewardPointsHistoryDto, RewardPointsHistory>(input);
            var result = await _rewardPointsHistoryRepository.UpdateAsync(entity);
            return result.Id == input.Id;
        }
        #endregion

        #region 删除奖励点历史记录条目

        /// <summary>
        /// 删除奖励点历史记录条目
        /// </summary>
        /// <param name="input">奖励积分历史记录ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid input)
        {
            if (input == Guid.Empty)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }

            await _rewardPointsHistoryRepository.DeleteAsync(input);
            return true;
        }
        #endregion

        #region 当天是否存在数据

        /// <summary>
        /// 当天是否存在数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="type">数据类型</param>
        /// <returns>存在返回true,否则false</returns>
        public async Task<bool> IsExistForTodayAsync(Guid userId, RewardPointTypes type)
        {
            return await _rewardPointsHistoryRepository.IsExistForToday(userId, type);
        }
        #endregion

        #endregion

    }
}
