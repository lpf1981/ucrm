using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Library
{
    public interface IDownloadService : ICrudAppService<DownloadDto, Guid, PagedDownloadDto, CreateDownloadDto, DownloadDto>
    {
        /// <summary>
        /// 获取下载信息
        /// </summary>
        /// <param name="input">下载信息的ID</param>
        /// <returns>实体信息</returns>
        Task<DownloadDto> GetAsync(Guid input);

        /// <summary>
        /// 删除一个下载信息
        /// </summary>
        /// <param name="input">下载信息的ID</param>
        /// <returns>无返回信息</returns>
        Task<bool> DeleteAsync(Guid input);

        /// <summary>
        /// 新建数据
        /// </summary>
        /// <param name="input">下载信息</param>
        /// <returns>返回下载信息</returns>
        Task<DownloadDto> CreateAsync(CreateDownloadDto input);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">下载信息</param>
        /// <returns>返回下载信息</returns>
        Task<bool> UpdateAsync(DownloadDto input);

        /// <summary>
        /// 获取下载的二进制数组
        /// </summary>
        /// <param name="file">文件</param>
        /// <returns>下载的二进制流</returns>
        byte[] GetDownloadBits(IFormFile file);
    }
}
