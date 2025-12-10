/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：下载信息的业务类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200623
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library.Services
* │　类    名：DownloadService
* └──────────────────────────────────────────────────────────────┘
*/
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Library
{
    /// <summary>
    /// 文件下载
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class DownloadService : CrudAppService<Download, DownloadDto, Guid, PagedDownloadDto,
        CreateDownloadDto, DownloadDto>, IDownloadService
    {
        #region Fields

        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">下载</param>
        public DownloadService(
            IRepository<Download, Guid> repository)
            : base(repository)
        {
        }

        #endregion

        #region Methods

        #region 获取下载信息

        /// <summary>
        /// 获取下载信息
        /// </summary>
        /// <param name="input">下载信息的ID</param>
        /// <returns>实体信息</returns>
        public override Task<DownloadDto> GetAsync(Guid input)
        {
            if (input == Guid.Empty)
            {
                return null;
            }
            return base.GetAsync(input);
        }
        #endregion

        #region 删除一个下载信息

        /// <summary>
        /// 删除一个下载信息
        /// </summary>
        /// <param name="input">下载信息的ID</param>
        /// <returns>无返回信息</returns>
        public override async Task<bool> DeleteAsync(Guid input)
        {
            if (input ==Guid.Empty)
            {
                throw new ArgumentNullException(nameof(input));
            }

            await base.DeleteAsync(input);

            return true;
        }

        #endregion

        #region 新建数据

        /// <summary>
        /// 新建数据
        /// </summary>
        /// <param name="input">下载信息</param>
        /// <returns>返回下载信息</returns>
        public override Task<DownloadDto> CreateAsync(CreateDownloadDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            return base.CreateAsync(input);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">下载信息</param>
        /// <returns>返回下载信息</returns>
        public async Task<bool> UpdateAsync(DownloadDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            var result = await base.UpdateAsync(input.Id, input);
            return result != null;
        }
        #endregion

        #region 获取下载的二进制数组

        /// <summary>
        /// 获取下载的二进制数组
        /// </summary>
        /// <param name="file">文件</param>
        /// <returns>下载的二进制流</returns>
        public virtual byte[] GetDownloadBits(IFormFile file)
        {
            using (var fileStream = file.OpenReadStream())
            {
                using (var ms = new MemoryStream())
                {
                    fileStream.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    return fileBytes;
                }
            }
        }
        #endregion

        #endregion
    }
}
