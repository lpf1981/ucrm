using Umbrella.Directories;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    [RemoteService(IsEnabled = false)]
    public class AdvertPositionAppService : ApplicationService, IAdvertPositionAppService
    {

        #region Fields
        private readonly IAdvertPositionRepository _advertPositionRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">地区</param>
        public AdvertPositionAppService(
             IAdvertPositionRepository advertPositionRepository)
        {
            _advertPositionRepository = advertPositionRepository;
        }
        #endregion
    }
}
