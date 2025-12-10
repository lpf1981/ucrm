using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Umbrella.Enums;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Library
{
    public interface IPictureService : ICrudAppService<PictureDto,Guid,PagedPictureDto,CreatePictureDto,PictureDto>
    {
        /// <summary>
        /// 将图像从SVG格式转换为PNG
        /// </summary>
        /// <param name="filePath">SVG文件路径</param>
        /// <returns>异步操作,返回图片二进制流</returns>
        Task<byte[]> ConvertSvgToPngAsync(string filePath);

        /// <summary>
        /// 获取图片信息
        /// </summary>
        /// <param name="input">图片ID</param>
        /// <returns>返回图片信息</returns>
         Task<PictureDto> GetAsync(Guid input);

        /// <summary>
        /// 从mime类型返回文件扩展名.
        /// </summary>
        /// <param name="mimeType">Mime类型</param>
        /// <returns>文件扩展名</returns>
        Task<string> GetFileExtensionFromMimeTypeAsync(string mimeType);

        /// <summary>
        /// 根据图片存储设置获取加载的图片二进制文件
        /// </summary>
        /// <param name="picture">图片</param>
        /// <returns>图片二进制流</returns>
        Task<byte[]> LoadPictureBinaryAsync(PictureDto picture);

        /// <summary>
        /// 根据图片存储设置获取加载的图片二进制文件
        /// </summary>
        /// <param name="picture">图片</param>
        /// <returns>图片二进制流</returns>
        Task<byte[]> LoadPictureBinaryAsync(Guid pictureId);

        /// <summary>
        /// 获取图片搜索引擎优化友好名称
        /// </summary>
        /// <param name="name">图片名称</param>
        /// <param name="convertNonWesternChars">转换非西方字符</param>
        /// <param name="allowUnicodeCharsInUrls">允许URL中的Unicode字符</param>
        /// <returns>结果</returns>
        Task<string> GetPictureSeNameAsync(string name, bool convertNonWesternChars = false, bool allowUnicodeCharsInUrls = false);

        /// <summary>
        /// 获取默认图片URL
        /// </summary>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="defaultPictureType">默认图片类型</param>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <returns>图片URL</returns>
        Task<string> GetDefaultPictureUrlAsync(
            int targetSize = 0,
            PictureTypes defaultPictureType = PictureTypes.Entity,
            string storeLocation = null);

        /// <summary>
        /// 获取图片URL
        /// </summary>
        /// <param name="pictureId">图片标识符</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultPicture">指示是否显示默认图片的值</param>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <param name="defaultPictureType">默认图片类型</param>
        /// <returns>图片URL</returns>
        Task<(string, string)> GetPictureUrlAsync(
            Guid pictureId,
            int targetSize = 0,
            bool showDefaultPicture = true,
            string storeLocation = null,
            PictureTypes defaultPictureType = PictureTypes.Entity);

        /// <summary>
        /// 获取图片URL
        /// </summary>
        /// <param name="picture">图片的引用实例</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultPicture">指示是否显示默认图片的值</param>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <param name="defaultPictureType">默认图片类型</param>
        /// <returns>图片URL</returns>
        Task<(string, string)> GetPictureUrlAsync(
            PictureDto picture,
            int targetSize = 0,
            bool showDefaultPicture = true,
            string storeLocation = null,
            PictureTypes defaultPictureType = PictureTypes.Entity);

        /// <summary>
        /// 获取图片本地路径
        /// </summary>
        /// <param name="picture">图片实例</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultPicture">指示是否显示默认图片的值</param>
        /// <returns>返回路径</returns>
        Task<string> GetThumbLocalPathAsync(PictureDto picture, int targetSize = 0, bool showDefaultPicture = true);

        /// <summary>
        /// 获取图片本地路径
        /// </summary>
        /// <param name="picture">图片实例</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultPicture">指示是否显示默认图片的值</param>
        /// <returns>返回路径</returns>
        Task<string> GetThumbLocalPathAsync(Guid pictureId, int targetSize = 0, bool showDefaultPicture = true);

        /// <summary>
        /// 得到一张照片
        /// </summary>
        /// <param name="pictureId">图片ID</param>
        /// <returns>返回图片信息</returns>
       Task<PictureDto> GetPictureByIdAsync(Guid pictureId);

        /// <summary>
        /// 删除图片
        /// </summary>
        /// <param name="pictureId">图片ID</param>
        /// <returns>无返回值</returns>
        Task DeletePictureAsync(Guid pictureId);

        /// <summary>
        /// 删除图片
        /// </summary>
        /// <param name="picture">要删除的图片</param>
        /// <returns>无返回值</returns>
        Task<bool> DeletePictureAsync(PictureDto picture);

        /// <summary>
        /// 获取一组图片
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<PagedResultDto<PictureDto>> GetPicturesAsync(PagedPictureDto input);

        /// <summary>
        /// 获取一组图片
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<List<PictureDto>> GetPicturesAsync(List<Guid> input);

        /// <summary>
        /// 插入图片
        /// </summary>
        /// <param name="pictureBinary">图片二进制</param>
        /// <param name="mimeType">图片MIME类型</param>
        /// <param name="seoFilename">SEO文件名</param>
        /// <param name="altAttribute">"img" 元素的"alt" 属性</param>
        /// <param name="titleAttribute">"img" 元素的"title" 属性</param>
        /// <param name="virtualPath">路径</param>
        /// <param name="isNew">指示图片是否为新图片的值</param>
        /// <param name="validateBinary">指示是否验证提供的图片二进制</param>
        /// <returns>返回图片信息</returns>
        Task<PictureDto> InsertPictureAsync(
            byte[] pictureBinary,
            string mimeType,
            string seoFilename,
            string fileName,
            string altAttribute = null,
            string titleAttribute = null,
            string virtualPath = null,
            bool isNew = true,
            bool validateBinary = true);

        /// <summary>
        /// 插入图片
        /// </summary>
        /// <param name="formFile">提交的文件内容</param>
        /// <param name="defaultFileName">默认文件名</param>
        /// <param name="virtualPath">虚拟路径</param>
        /// <returns>图片实体</returns>
        Task<PictureDto> InsertPictureAsync(IFormFile formFile, string defaultFileName = "", string virtualPath = "");

        /// <summary>
        /// 更新图片
        /// </summary>
        /// <param name="pictureId">图片标识符</param>
        /// <param name="pictureBinary">图片二进制</param>
        /// <param name="mimeType">图片MIME类型</param>
        /// <param name="seoFilename">SEO文件名</param>
        /// <param name="altAttribute">"img" 元素的"alt" 属性</param>
        /// <param name="titleAttribute">"img" 元素的"title" 属性</param>
        /// <param name="isNew">指示图片是否为新图片的值</param>
        /// <param name="validateBinary">指示是否验证提供的图片二进制</param>
        /// <returns>Picture</returns>
        Task<PictureDto> UpdatePictureAsync(
            Guid pictureId,
            byte[] pictureBinary,
            string mimeType,
            string seoFilename,
            string altAttribute = null,
            string titleAttribute = null,
            bool isNew = true,
            bool validateBinary = true);

        /// <summary>
        /// 更新图片
        /// </summary>
        /// <param name="picture">要更新的图片</param>
        /// <returns>图片</returns>
        Task<PictureDto> UpdatePictureAsync(PictureDto picture);

        /// <summary>
        /// 按图片标识符获取产品图片二进制
        /// </summary>
        /// <param name="pictureId">图片Id</param>
        /// <returns>图片二进制流</returns>
        Task<PictureBinaryDto> GetPictureBinaryByPictureIdAsync(Guid pictureId);

        /// <summary>
        /// 更新图片的SEO文件名
        /// </summary>
        /// <param name="pictureId">图片标识符</param>
        /// <param name="seoFilename">SEO文件名</param>
        /// <returns>图片</returns>
        Task<PictureDto> SetSeoFilenameAsync(Guid pictureId, string seoFilename);

        /// <summary>
        /// 验证输入图片尺寸
        /// </summary>
        /// <param name="pictureBinary">图片二进制流</param>
        /// <param name="mimeType">图片MIME类型</param>
        /// <returns>图片二进制流或者引发的异常</returns>
        Task<byte[]> ValidatePictureAsync(byte[] pictureBinary, string mimeType);

    }
}
