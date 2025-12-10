using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class UserExperienceRecordAppService : ApplicationService, IUserExperienceRecordAppService
    {
        #region Fields
        private readonly IUserExperienceRecordRepository _userExperienceRecordRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        public UserExperienceRecordAppService()
        {
        }

        #endregion

        #region Methods

        #region 获得会员经验记录

        /// <summary>
        /// 获得会员经验记录
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>会员经验记录</returns>
        public async Task<UserExperienceRecordDto> GetAsync(Guid id)
        {
            var result = await _userExperienceRecordRepository.GetAsync(id);
            return ObjectMapper.Map<UserExperienceRecord, UserExperienceRecordDto>(result);
        }
        #endregion

        #region 【管理员】获得会员经验记录分页

        /// <summary>
        /// 【管理员】获得会员经验记录分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>会员经验记录分页</returns>
        public async Task<PagedResultDto<UserExperienceRecordDto>> GetPagedListAsync(PagedUserExperienceRecordDto input)
        {
            var result = await _userExperienceRecordRepository.GetPagedListAsync(input.UserId, input.BusinessId, input.BusinessType, input.Title, input.StartDate, input.EndDate, input.SkipCount, input.MaxResultCount, input.Sorting, false, default);

            var list = ObjectMapper.Map<List<UserExperienceRecord>, List<UserExperienceRecordDto>>(result.Items);

            return new PagedResultDto<UserExperienceRecordDto>(result.TotalCount, list);
        }
        #endregion

        #region 【会员】获得会员经验记录分页

        /// <summary>
        /// 【会员】获得会员经验记录分页
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <param name="skipCount">分页查询</param>
        /// <param name="maxResultCount">页码</param>
        /// <returns>会员经验记录分页</returns>
        public async Task<PagedResultDto<UserExperienceRecordDto>> GetPagedListAsync(Guid userId, int skipCount, int maxResultCount)
        {
            PagedUserExperienceRecordDto page = new PagedUserExperienceRecordDto
            {
                UserId = userId,
                SkipCount = skipCount,
                MaxResultCount = maxResultCount
            };
            return await GetPagedListAsync(page);
        }
        #endregion

        #region 根据业务类型, 创建 经验变动记录

        /// <summary>
        /// 根据业务类型, 创建 经验变动记录
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="experience"></param>
        /// <param name="totalExperience"></param>
        /// <param name="bizType"></param>
        /// <param name="bizId"></param>
        public async Task<Guid> CreateAsync(Guid userId, int experience, int totalExperience,UserExperienceBusinessTypes bizType, string bizId)
        {
            string description = string.Format(L[""], experience);
            var record = new UserExperienceRecord { 
             UserId = userId,
             TotalExperience = totalExperience,
             BusinessId = bizId,
             BusinessType = (int)bizType,
             Title = bizType.GetType().Name,
             Description = description,
            };
            var result = await _userExperienceRecordRepository.InsertAsync(record);
            return result.Id;
        }
        #endregion

        #endregion
    }
}
