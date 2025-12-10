using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    /// <summary>
    /// 
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class BusinessCardSharedAppService : ApplicationService, IBusinessCardSharedAppService
    {
        #region Fields
        private readonly IBusinessCardSharedRepository _businessCardSharedRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public BusinessCardSharedAppService(
            IBusinessCardSharedRepository businessCardSharedRepository)
        {
            _businessCardSharedRepository = businessCardSharedRepository;
        }

        #endregion

        #region Methods

        #region
        public async Task<BusinessCardSharedDto> GetBusinessCardSharedAsync(Guid cardId, Guid userId, string date, Guid? forwardUserId)
        {
            var data = await _businessCardSharedRepository.GetBusinessCardSharedAsync(cardId, userId, date, forwardUserId);

            return ObjectMapper.Map<BusinessCardShared, BusinessCardSharedDto>(data);

        }
        #endregion

        #region 统计今日分享量

        /// <summary>
        /// 统计今日分享量
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<int> TodayShare(Guid cardId, string date)
        {
            return await _businessCardSharedRepository.TodayShare(cardId, date);
        }
        #endregion

        #region 分享名片

        /// <summary>
        /// 分享名片
        /// </summary>
        /// <param name="cardId"></param>
        /// <returns></returns>
        public async Task<int> UserShare(Guid cardId)
        {
            return await _businessCardSharedRepository.UserShare(cardId);
        }
        #endregion

        #region 新建名片

        /// <summary>
        /// 新建名片
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<Guid> CreateAsync(CreateBusinessCardSharedDto input)
        {
            var card = await _businessCardSharedRepository.GetBusinessCardSharedAsync(input.BusinessCardId, input.CreatorId.Value, input.DateName,null);
            if (card == null)
            {
                var entity = ObjectMapper.Map<CreateBusinessCardSharedDto, BusinessCardShared>(input);
                entity.SharedNum = 1;
                List<SharedBusinessCardModel> list = new List<SharedBusinessCardModel>();
                list.Add(new SharedBusinessCardModel
                {
                    BusinessCardId = input.BusinessCardId,
                    UserId = input.UserId.Value,
                    UserName = input.UserName,
                    ViewDateTime = DateTime.Now,
                });
                entity.RecordDetails = JsonConvert.SerializeObject(list);
                var result = await _businessCardSharedRepository.InsertAsync(entity);
                return result == null ? Guid.Empty : result.Id;
            }
            else
            {
                var viewList = JsonConvert.DeserializeObject<List<SharedBusinessCardModel>>(card.RecordDetails);
                viewList.Add(new SharedBusinessCardModel
                {
                    BusinessCardId = input.BusinessCardId,
                    UserId = input.UserId.Value,
                    UserName = input.UserName,
                    ViewDateTime = DateTime.Now,
                });
                card.SharedNum = card.SharedNum + 1;
                card.RecordDetails = JsonConvert.SerializeObject(viewList);
                var result = await _businessCardSharedRepository.UpdateAsync(card);
                return result.Id;
            }
        }
        #endregion

        #region 更新名片

        /// <summary>
        /// 更新名片
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> UpdateAsync(BusinessCardSharedDto input)
        {
            var entity = ObjectMapper.Map<BusinessCardSharedDto, BusinessCardShared>(input);
            var result = await _businessCardSharedRepository.UpdateAsync(entity);
            return result != null;
        }
        #endregion

        #region
        public async Task<bool> DeleteAsync(Guid input)
        {
            await _businessCardSharedRepository.DeleteAsync(input);
            return true;
        }
        #endregion

        #region
        public async Task<BusinessCardSharedDto> GetAsync(Guid id)
        {
            var result =await _businessCardSharedRepository.GetAsync(id);
            return ObjectMapper.Map<BusinessCardShared, BusinessCardSharedDto>(result);
        }
        #endregion

        #endregion
    }
}
