using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class BusinessCardAppService : ApplicationService, IBusinessCardAppService
    {
        #region Fields
        private readonly IBusinessCardRepository _businessCardRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public BusinessCardAppService(
            IBusinessCardRepository businessCardRepository)
        {
            _businessCardRepository = businessCardRepository;
        }

        #endregion

        #region Methods

        #region 获取用户名片信息
        /// <summary>
        /// 获取用户名片信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<BusinessCardDto> GetByUserIdAsync(Guid userId)
        {
            var model = await _businessCardRepository.GetBusinessCardByUserId(userId);
            if (model == null) { return null; }
            return ObjectMapper.Map<BusinessCard, BusinessCardDto>(model);
        }
        #endregion

        #region 获取指定客户下的数量

        /// <summary>
        /// 获取指定客户下的数量
        /// </summary>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        public async Task<int> GetTotal(Guid tenantId)
        {
            var model = await _businessCardRepository.GetTotalAsync(tenantId);
            return model;
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<BusinessCardDto>> GetPagedListAsync(PagedBusinessCardDto input)
        {
            var model = await _businessCardRepository.GetPagedListAsync(input.Keyword, input.SkipCount, input.MaxResultCount, string.Empty, false, default);
            return new PagedResultDto<BusinessCardDto>(model.TotalCount, ObjectMapper.Map<List<BusinessCard>, List<BusinessCardDto>>(model.Items));
        }
        #endregion

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        public async Task<Guid> CreateAsync(CreateBusinessCardDto input)
        {
            var card = await _businessCardRepository.GetBusinessCardByUserId(input.UserId);
            if (card != null)
            {
                return card.Id;
            }
            var data = ObjectMapper.Map<CreateBusinessCardDto, BusinessCard>(input);
            var result = await _businessCardRepository.InsertAsync(data);
            return result == null ? Guid.Empty : result.Id;

        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        public async Task<BusinessCardDto> GetAsync(Guid id)
        {
            var result = await _businessCardRepository.GetAsync(id, false, default);

            return ObjectMapper.Map<BusinessCard, BusinessCardDto>(result);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> UpdateAsync(BusinessCardDto input)
        {
            var entity = ObjectMapper.Map<BusinessCardDto, BusinessCard>(input);
            var result = await _businessCardRepository.UpdateAsync(entity);
            return !(result == null);
        }
        #endregion

        #region  删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid input)
        {
            try
            {
                await _businessCardRepository.DeleteAsync(c => c.Id == input);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #endregion
    }
}
