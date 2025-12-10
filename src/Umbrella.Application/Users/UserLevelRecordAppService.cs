using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public class UserLevelRecordAppService : ApplicationService, IUserLevelRecordAppService
    {
        #region Fields
        private readonly IUserLevelRecordRepository _userLevelRecordRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public UserLevelRecordAppService(
            IUserLevelRecordRepository userLevelRecordRepository)
        {
            _userLevelRecordRepository = userLevelRecordRepository;
        }

        #endregion

        #region Methods

        #region 获得会员等级记录

        /// <summary>
        /// 获得会员等级记录
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>会员等级记录</returns>
        public async Task<UserLevelRecordDto> GetAsync(Guid id)
        {
            var result = await _userLevelRecordRepository.GetAsync(id);

            return ObjectMapper.Map<UserLevelRecord, UserLevelRecordDto>(result);
        }
        #endregion

        #region 获得会员等级记录分页

        /// <summary>
        /// 获得会员等级记录分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>会员等级记录分页</returns>
        public async Task<PagedResultDto<UserLevelRecordDto>> GetPagedListAsync(PagedUserLevelRecordDto input)
        {
            var result = await _userLevelRecordRepository.GetPagedListAsync(input.UserId, input.LevelId, input.StartDate, input.EndDate, input.SkipCount, input.MaxResultCount, input.Sorting, false, default);

            var list = ObjectMapper.Map<List<UserLevelRecord>, List<UserLevelRecordDto>>(result.Items);

            return new PagedResultDto<UserLevelRecordDto>(result.TotalCount, list);

        }
        #endregion

        #region 创建会员等级记录

        /// <summary>
        /// 创建会员等级记录
        /// </summary>
        /// <param name="levelRecord">会员等级记录</param>
        public async Task<Guid> CreateAsync(CreateUserLevelRecordDto input)
        {
            var data = ObjectMapper.Map<CreateUserLevelRecordDto, UserLevelRecord>(input);
            var result = await _userLevelRecordRepository.InsertAsync(data);
            return result.Id;
        }
        #endregion

        #endregion
    }
}
