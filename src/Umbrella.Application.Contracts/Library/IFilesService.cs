using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Library
{
    public interface IFilesService : ICrudAppService<FilesDto, Guid, PagedFilesDto, CreateFilesDto, FilesDto>
    {
        /// <summary>
        /// 获取图片信息
        /// </summary>
        /// <param name="input">图片ID</param>
        /// <returns>返回图片信息</returns>
        Task<FilesDto> GetAsync(Guid input);

        /// <summary>
        /// 从mime类型返回文件扩展名.
        /// </summary>
        /// <param name="mimeType">Mime类型</param>
        /// <returns>文件扩展名</returns>
        Task<string> GetFileExtensionFromMimeTypeAsync(string mimeType);

        /// <summary>
        /// 根据文件存储设置获取加载的文件二进制文件
        /// </summary>
        /// <param name="file">图片</param>
        /// <returns>图片二进制流</returns>
        Task<byte[]> LoadFilesBinaryAsync(FilesDto files);

        /// <summary>
        /// 根据图片存储设置获取加载的图片二进制文件
        /// </summary>
        /// <param name="file">图片</param>
        /// <returns>图片二进制流</returns>
        Task<byte[]> LoadFilesBinaryAsync(Guid filesId);

        /// <summary>
        /// 获取图片URL
        /// </summary>
        /// <param name="fileId">图片标识符</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultfile">指示是否显示默认图片的值</param>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <param name="defaultfileType">默认图片类型</param>
        /// <returns>图片URL</returns>
        Task<string> GetFileUrlAsync(Guid fileId);

        /// <summary>
        /// 得到文件信息
        /// </summary>
        /// <param name="fileId">文件ID</param>
        /// <returns>返回文件信息</returns>
        Task<FilesDto> GetFileByIdAsync(Guid fileId);

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="fileId">文件ID</param>
        /// <returns>无返回值</returns>
        Task DeleteFileAsync(Guid fileId);

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="file">要删除的文件</param>
        /// <returns>无返回值</returns>
        Task DeleteFileAsync(FilesDto file);

        /// <summary>
        /// 获取文件分页
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<PagedResultDto<FilesDto>> GetFilesAsync(PagedFilesDto input);

        /// <summary>
        /// 获取一组文件
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<List<FilesDto>> GetFilesAsync(List<Guid> input);

        /// <summary>
        /// 插入文件
        /// </summary>
        /// <param name="FileBinary">文件二进制</param>
        /// <param name="mimeType">文件MIME类型</param>
        /// <param name="seoFilename">SEO文件名</param>
        /// <param name="altAttribute">"img" 元素的"alt" 属性</param>
        /// <param name="titleAttribute">"img" 元素的"title" 属性</param>
        /// <param name="virtualPath">路径</param>
        /// <param name="isNew">指示文件是否为新文件的值</param>
        /// <returns>返回文件信息</returns>
        Task<FilesDto> InsertFileAsync(
            byte[] fileBinary,
            string mimeType,
            string seoFilename,
            string altAttribute = null,
            string titleAttribute = null,
            string virtualPath = null,
            bool isNew = true);

        /// <summary>
        /// 插入文件
        /// </summary>
        /// <param name="formFile">提交的文件内容</param>
        /// <param name="defaultFileName">默认文件名</param>
        /// <param name="virtualPath">虚拟路径</param>
        /// <returns>文件实体</returns>
        Task<FilesDto> InsertFileAsync(IFormFile formFile, string defaultFileName = "", string virtualPath = "");

        /// <summary>
        /// 更新文件
        /// </summary>
        /// <param name="fileId">文件标识符</param>
        /// <param name="fileBinary">文件二进制</param>
        /// <param name="mimeType">文件MIME类型</param>
        /// <param name="seoFilename">SEO文件名</param>
        /// <param name="altAttribute">"img" 元素的"alt" 属性</param>
        /// <param name="titleAttribute">"img" 元素的"title" 属性</param>
        /// <param name="isNew">指示文件是否为新文件的值</param>
        /// <returns>file</returns>
        Task<FilesDto> UpdateFileAsync(
            Guid fileId,
            byte[] fileBinary,
            string mimeType,
            string seoFilename,
            string altAttribute = null,
            string titleAttribute = null,
            bool isNew = true);

        /// <summary>
        /// 更新文件
        /// </summary>
        /// <param name="file">要更新的文件</param>
        /// <returns>文件</returns>
       Task<FilesDto> UpdateFileAsync(FilesDto file);

        /// <summary>
        /// 按文件标识符获取文件二进制
        /// </summary>
        /// <param name="fileId">文件Id</param>
        /// <returns>文件二进制流</returns>
        Task<FilesBinaryDto> GetFilesBinaryByFileIdAsync(Guid fileId);


    }
}
