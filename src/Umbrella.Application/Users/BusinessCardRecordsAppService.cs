using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    /// <summary>
    /// 查看记录
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class BusinessCardRecordsAppService : ApplicationService, IBusinessCardRecordsAppService
    {
        #region Fields
        private readonly IBusinessCardRecordsRepository _businessCardRecordsRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public BusinessCardRecordsAppService(
            IBusinessCardRecordsRepository businessCardRecordsRepository)
        {
            _businessCardRecordsRepository = businessCardRecordsRepository;
        }

        #endregion

        #region Methods

        #region 添加查看记录

        /// <summary>
        /// 添加查看记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Guid> CreateAsync(CreateBusinessCardRecordsDto input)
        {
            var card =await _businessCardRecordsRepository.GetAsync(input.BusinessCardId,input.CreatorId,input.DateName);
            if (card == null)
            {
                var entity = ObjectMapper.Map<CreateBusinessCardRecordsDto, BusinessCardRecords>(input);
                entity.Total = 1;
                List<ViewBusinessCardModel> list = new List<ViewBusinessCardModel>();
                list.Add(new ViewBusinessCardModel { 
                BusinessCardId = input.BusinessCardId,
                SharedId = input.SharedId,
                UserId = input.UserId,
                UserName = input.UserName,
                ViewDateTime = DateTime.Now,
                });
                entity.RecordDetails = JsonConvert.SerializeObject(list);
                var result = await _businessCardRecordsRepository.InsertAsync(entity);
                return result ==null? Guid.Empty : result.Id;
            }
            else {
                var viewList = JsonConvert.DeserializeObject<List<ViewBusinessCardModel>>(card.RecordDetails);
                viewList.Add(new ViewBusinessCardModel
                {
                    BusinessCardId = input.BusinessCardId,
                    SharedId = input.SharedId,
                    UserId = input.UserId,
                    UserName = input.UserName,
                    ViewDateTime = DateTime.Now,
                });
                card.Total = card.Total + 1;
                card.RecordDetails = JsonConvert.SerializeObject(viewList);
                var result = await _businessCardRecordsRepository.UpdateAsync(card);
                return result.Id;
            }
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid input)
        {
            try
            {
                await _businessCardRecordsRepository.DeleteAsync(input);
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
            
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BusinessCardRecordsDto> GetAsync(Guid id)
        {
            var result = await _businessCardRecordsRepository.GetAsync(id, false, default);

            return ObjectMapper.Map<BusinessCardRecords, BusinessCardRecordsDto>(result);
        }
        #endregion

        #region 获取名片浏览数量

        /// <summary>
        /// 获取名片浏览数量
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetCountAsync(Guid BusinessCardId)
        {
            var result = await _businessCardRecordsRepository.GetCountAsync(BusinessCardId);
            return result;
        }
        #endregion

        #region
        public Task<PagedResultDto<BusinessCardRecordsDto>> GetPagedListAsync(PagedBusinessCardRecordsDto input)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 用户是否浏览

        /// <summary>
        /// 用户是否浏览
        /// </summary>
        /// <returns></returns>
        public async Task<BusinessCardRecordsDto> IsExistAsync(Guid userId, Guid BusinessCardId, string date)
        {
            var result = await _businessCardRecordsRepository.IsExistAsync(userId, BusinessCardId, date);
            if (result != null)
            {
                return ObjectMapper.Map<BusinessCardRecords, BusinessCardRecordsDto>(result);
            }
            return null;
        }
        #endregion

        #region 统计今日查看量

        /// <summary>
        /// 统计今日查看量
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<int> TodayViewAsync(Guid cardId, string date)
        {
            var result = await _businessCardRecordsRepository.TodayViewAsync(cardId, date);
            return result;
        }
        #endregion

        #endregion
    }
}
