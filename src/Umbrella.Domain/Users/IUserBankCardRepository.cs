using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;
using Umbrella.Model;

namespace Umbrella.Users
{
    public interface IUserBankCardRepository : IRepository<UserBankCard, Guid>
    {
        /// <summary>
        /// 我的银行卡列表
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns>返回银行卡列表</returns>
        Task<List<UserBankCard>> GetMyBankcardsList(Guid userId);

        /// <summary>
        /// 删除银行卡
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>无返回值</returns>
        Task Removebankcard(Guid id, Guid userId);

        /// <summary>
        /// 获取用户默认银行卡信息
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        Task<UserBankCard> GetDefaultBankCard(Guid userId);

        /// <summary>
        /// 获取银行卡组织信息
        /// </summary>
        /// <param name="cardCode">银行卡编码</param>
        /// <returns>返回银行卡信息</returns>
        BankCardsInfo BankCardsOrganization(string cardCode);

        /// <summary>
        /// 设置默认的银行卡
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cardId">银行卡ID</param>
        /// <returns>返回更新的数据ID</returns>
        Task<bool> SetDefaultBankCard(Guid userId, Guid cardId);

        /// <summary>
        /// 获取银行卡信息
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="cardId">银行卡信息</param>
        /// <returns>返回银行卡信息</returns>
        Task<UserBankCard> GetCardByUserAsync(Guid userId, Guid cardId);
    }
}
