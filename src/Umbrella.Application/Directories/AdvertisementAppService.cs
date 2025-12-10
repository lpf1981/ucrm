using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    [RemoteService(IsEnabled = false)]
    public class AdvertisementAppService : ApplicationService, IAdvertisementAppService
    {

        #region Fields
        private readonly IAdvertisementRepository _advertisementRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">地区</param>
        public AdvertisementAppService(
             IAdvertisementRepository advertisementRepository)
        {
            _advertisementRepository = advertisementRepository;
        }
        #endregion

        #region Methods

        /// <summary>
        /// 获取指定ID的数据
        /// </summary>
        /// <param name="ids">ID列表</param>
        /// <returns>返回数据列表</returns>
        public async Task<List<AdvertisementDto>> QueryListByClauseAsync(List<Guid> ids)
        {
            var result = await _advertisementRepository.QueryListByIdsAsync(ids);

            return ObjectMapper.Map<List<Advertisement>, List<AdvertisementDto>>(result);
        }

        #endregion
    }
}
