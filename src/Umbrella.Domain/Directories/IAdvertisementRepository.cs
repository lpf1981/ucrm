using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Umbrella.Directories
{
    public interface IAdvertisementRepository
    {
        /// <summary>
        /// 获取指定ID的数据
        /// </summary>
        /// <param name="ids">ID列表</param>
        /// <returns>返回数据列表</returns>
        Task<List<Advertisement>> QueryListByIdsAsync(List<Guid> ids);
    }
}
