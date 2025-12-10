using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface ISettingAppService : IApplicationService
    {
        /// <summary>
        /// 获取Setting信息
        /// </summary>
        /// <returns></returns>
        Task<List<SettingDto>> GetAsync();

        /// <summary>
        /// 更新Setting
        /// </summary>
        /// <returns></returns>
        Task UpdateAsync(UpdateSettingDto input);
    }
}
