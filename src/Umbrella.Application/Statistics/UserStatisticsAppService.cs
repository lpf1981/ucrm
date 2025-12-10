using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Users;
using Volo.Abp.Application.Services;
using Volo.Abp.Data;
using Volo.Abp.Identity.AspNetCore;
using Volo.Abp.Identity;

namespace Umbrella.Statistics
{
    public class UserStatisticsAppService : ApplicationService, IUserStatisticsAppService
    {
        #region Fields
        private readonly IUserInformationRepository _userInformationRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public UserStatisticsAppService(
            IUserInformationRepository userInformationRepository)
        {
            _userInformationRepository = userInformationRepository;
        }

        #endregion

        #region Methods
        public async Task<List<MemberAreaStatisticsModel>> GetSummaryListByAreaIdAsync()
        {
            var result = await _userInformationRepository.GetSummaryListByAreaIdAsync();

            return result;
        }

        public async Task<List<MemberSexStatisticsModel>> GetSummaryListBySexAsync()
        {
            var result = await _userInformationRepository.GetSummaryListBySexAsync();

            return result;
        }

        public async Task<List<MemberTerminalStatisticsModel>> GetSummaryListByRegisterTerminalAsync()
        {
            var result = await _userInformationRepository.GetSummaryListByRegisterTerminalAsync();

            return result;
        }
        #region 获取注册用户数量

        /// <summary>
        /// 获取注册用户数量
        /// </summary>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<int> GetUserCountAsync(DateTime? beginTime, DateTime? endTime)
        {
            var result = await _userInformationRepository.GetUserCountAsync(beginTime, endTime);

            return result;
        }
        #endregion

        #region 获取活跃用户数量

        /// <summary>
        /// 获取活跃用户数量
        /// </summary>
        /// <param name="userType"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<int> GetVisitUserCountAsync(int? userType,DateTime? beginTime, DateTime? endTime)
        {
            var result = await _userInformationRepository.GetVisitUserCountAsync(userType, beginTime, endTime);

            return result;
        }
        #endregion

        #region 获取访问用户数量

        /// <summary>
        /// 获取访问用户数量
        /// </summary>
        /// <param name="userType"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<int> GetIpCountAsync(int? userType, DateTime? beginTime, DateTime? endTime)
        {
            var result = await _userInformationRepository.GetIpCountAsync(userType, beginTime, endTime);

            return result;
        }
        #endregion

        public async Task<List<MemberRegisterCountModel>> GetListByCreateTimeBetweenAsync(DateTime beginTime, DateTime endTime) {

            var result = await _userInformationRepository.GetListByCreateTimeBetweenAsync(beginTime, endTime);

            return result;
        }
        #endregion
    }
}
