/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：图片的业务类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200623
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library.Services
* │　类    名：PictureService
* └──────────────────────────────────────────────────────────────┘
*/
using System.Text;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SkiaSharp;
using Svg.Skia;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp;
using static SixLabors.ImageSharp.Configuration;
using Volo.Abp.Application.Services;
using Volo.Abp.MultiTenancy;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Umbrella.Enums;
using System.Threading;
using Umbrella.Settings;

namespace Umbrella.Library
{
    /// <summary>
    /// 图片业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class PictureService : CrudAppService<Picture, PictureDto, Guid, PagedPictureDto,CreatePictureDto, PictureDto>, IPictureService
    {
        #region Fields

        private readonly DownloadService _downloadService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDefaultFileProvider _fileProvider;
        private readonly IRepository<PictureBinary, Guid> _pictureBinaryRepository;
        private static Dictionary<string, string> _seoCharacterTable;
        private readonly LibrarySettingService _settingService;
        private static readonly object _lock = new object();
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="downloadService">下载</param>
        /// <param name="httpContextAccessor">上下文</param>
        /// <param name="fileProvider">文件</param>
        /// <param name="pictureBinaryRepository">图片二进制</param>
        /// <param name="settingService">设置</param>
        /// <param name="repository">图片</param>
        public PictureService(
            DownloadService downloadService,
            IHttpContextAccessor httpContextAccessor,
            IDefaultFileProvider fileProvider,
            IRepository<PictureBinary, Guid> pictureBinaryRepository,
            LibrarySettingService settingService,
            IRepository<Picture, Guid> repository)
            : base(repository)
        {
            _downloadService = downloadService;
            _httpContextAccessor = httpContextAccessor;
            _fileProvider = fileProvider;
            _settingService = settingService;
            _pictureBinaryRepository = pictureBinaryRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// 是否讲图片保存在数据库
        /// </summary>
        public virtual bool StoreInDb
        {
            get { return false; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// 将图像从SVG格式转换为PNG
        /// </summary>
        /// <param name="filePath">SVG文件路径</param>
        /// <returns>异步操作,返回图片二进制流</returns>
        public virtual Task<byte[]> ConvertSvgToPngAsync(string filePath)
        {
            try
            {
                using var svg = new SKSvg();
                svg.Load(filePath);

                using var bitmap = new SKBitmap((int)svg.Picture.CullRect.Width, (int)svg.Picture.CullRect.Height);
                var canvas = new SKCanvas(bitmap);
                canvas.DrawPicture(svg.Picture);
                canvas.Flush();
                canvas.Save();

                using var image = SKImage.FromBitmap(bitmap);
                using var data = image.Encode(SKEncodedImageFormat.Png, 100);

                // 保存数据到数据流
                using var memStream = new MemoryStream();
                data.SaveTo(memStream);
                memStream.Seek(0, SeekOrigin.Begin);

                return Task.FromResult(memStream.ToArray());
            }
            catch
            {
            }

            return null;
        }

        #region 获取图片本地路径/URL方法

        /// <summary>
        /// 获取图片信息
        /// </summary>
        /// <param name="input">图片ID</param>
        /// <returns>返回图片信息</returns>
        public override async Task<PictureDto> GetAsync(Guid input)
        {
            return await base.GetAsync(input);
        }

        #region 从mime类型返回文件扩展名

        /// <summary>
        /// 从mime类型返回文件扩展名.
        /// </summary>
        /// <param name="mimeType">Mime类型</param>
        /// <returns>文件扩展名</returns>
        public async Task<string> GetFileExtensionFromMimeTypeAsync(string mimeType)
        {
            return await Task.Run(() =>
            {
                if (mimeType == null)
                {
                    return null;
                }

                var parts = mimeType.Split('/');
                var lastPart = parts[parts.Length - 1];
                switch (lastPart)
                {
                    case "pjpeg":
                        lastPart = "jpg";
                        break;
                    case "x-png":
                        lastPart = "png";
                        break;
                    case "x-icon":
                        lastPart = "ico";
                        break;
                }

                return lastPart;
            });
        }
        #endregion

        #region 根据图片存储设置获取加载的图片二进制文件

        /// <summary>
        /// 根据图片存储设置获取加载的图片二进制文件
        /// </summary>
        /// <param name="picture">图片</param>
        /// <returns>图片二进制流</returns>
        public async Task<byte[]> LoadPictureBinaryAsync(PictureDto picture)
        {
            return await LoadPictureBinary(picture, StoreInDb);
        }
        #endregion

        #region 根据图片存储设置获取加载的图片二进制文件

        /// <summary>
        /// 根据图片存储设置获取加载的图片二进制文件
        /// </summary>
        /// <param name="picture">图片</param>
        /// <returns>图片二进制流</returns>
        public async Task<byte[]> LoadPictureBinaryAsync(Guid pictureId)
        {
            var picture = await GetAsync(pictureId);
            return await LoadPictureBinary(picture, StoreInDb);
        }
        #endregion


        #region 获取图片搜索引擎优化友好名称

        /// <summary>
        /// 获取图片搜索引擎优化友好名称
        /// </summary>
        /// <param name="name">图片名称</param>
        /// <param name="convertNonWesternChars">转换非西方字符</param>
        /// <param name="allowUnicodeCharsInUrls">允许URL中的Unicode字符</param>
        /// <returns>结果</returns>
        public async Task<string> GetPictureSeNameAsync(string name, bool convertNonWesternChars = false, bool allowUnicodeCharsInUrls = false)
        {
            return await Task.Run(() =>
            {
                if (string.IsNullOrEmpty(name))
                {
                    return name;
                }

                var okChars = "abcdefghijklmnopqrstuvwxyz1234567890 _-";
                name = name.Trim().ToLowerInvariant();

                if (convertNonWesternChars && _seoCharacterTable == null)
                {
                    InitializeSeoCharacterTable();
                }

                var sb = new StringBuilder();
                foreach (var c in name.ToCharArray())
                {
                    var c2 = c.ToString();
                    if (convertNonWesternChars)
                    {
                        if (_seoCharacterTable?.ContainsKey(c2) ?? false)
                        {
                            c2 = _seoCharacterTable[c2].ToLowerInvariant();
                        }
                    }

                    if (allowUnicodeCharsInUrls)
                    {
                        if (char.IsLetterOrDigit(c) || okChars.Contains(c2))
                        {
                            sb.Append(c2);
                        }
                    }
                    else if (okChars.Contains(c2))
                    {
                        sb.Append(c2);
                    }
                }

                var name2 = sb.ToString();
                name2 = name2.Replace(" ", "-");
                while (name2.Contains("--"))
                {
                    name2 = name2.Replace("--", "-");
                }

                while (name2.Contains("__"))
                {
                    name2 = name2.Replace("__", "_");
                }

                return name2;
            });
        }
        #endregion

        #region  获取默认图片URL

        /// <summary>
        /// 获取默认图片URL
        /// </summary>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="defaultPictureType">默认图片类型</param>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <returns>图片URL</returns>
        public async Task<string> GetDefaultPictureUrlAsync(
            int targetSize = 0,
            PictureTypes defaultPictureType = PictureTypes.Entity,
            string storeLocation = null)
        {
            var _mediaSettings = await _settingService.GetLibrarySettings();
            var defaultImageFileName = defaultPictureType switch
            {
                PictureTypes.Avatar => string.IsNullOrEmpty(_mediaSettings.DefaultAvatarImageName) ? MediaDefaults.DefaultAvatarFileName : _mediaSettings.DefaultAvatarImageName,
                _ => string.IsNullOrEmpty(_mediaSettings.DefaultImageName) ? MediaDefaults.DefaultImageFileName : _mediaSettings.DefaultImageName,
            };
            var filePath = GetPictureLocalPath(defaultImageFileName);
            if (!_fileProvider.FileExists(filePath))
            {
                return string.Empty;
            }

            if (targetSize == 0)
            {
                var url = GetImagesPathUrl(storeLocation) + defaultImageFileName;

                return url;
            }
            else
            {
                var fileExtension = _fileProvider.GetFileExtension(filePath);
                var thumbFileName = $"{_fileProvider.GetFileNameWithoutExtension(filePath)}_{targetSize}{fileExtension}";
                var thumbFilePath = await GetThumbLocalPath(thumbFileName);
                if (!GeneratedThumbExists(thumbFilePath, thumbFileName))
                {
                    using (var image = Image.Load<Rgba32>(filePath))
                    {
                        image.Mutate(imageProcess => imageProcess.Resize(new ResizeOptions
                        {
                            Mode = ResizeMode.Max,
                            Size = CalculateDimensions(image.Size, targetSize),
                        }));
                        var imageFormat = image.Metadata.DecodedImageFormat;
                        var pictureBinary = await EncodeImage(image, imageFormat, null);
                        SaveThumb(thumbFilePath, thumbFileName, imageFormat.DefaultMimeType, pictureBinary);
                    }
                }

                var url = await GetThumbUrl(thumbFileName, storeLocation);
                return url;
            }
        }
        #endregion

        #region 获取图片URL

        /// <summary>
        /// 获取图片URL
        /// </summary>
        /// <param name="pictureId">图片标识符</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultPicture">指示是否显示默认图片的值</param>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <param name="defaultPictureType">默认图片类型</param>
        /// <returns>图片URL</returns>
        public async Task<(string, string)> GetPictureUrlAsync(
            Guid pictureId,
            int targetSize = 0,
            bool showDefaultPicture = true,
            string storeLocation = null,
            PictureTypes defaultPictureType = PictureTypes.Entity)
        {
            var picture = await GetPictureByIdAsync(pictureId);
            return await GetPictureUrlAsync(picture, targetSize, showDefaultPicture, storeLocation, defaultPictureType);
        }
        #endregion

        #region 获取图片URL

        /// <summary>
        /// 获取图片URL
        /// </summary>
        /// <param name="picture">图片的引用实例</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultPicture">指示是否显示默认图片的值</param>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <param name="defaultPictureType">默认图片类型</param>
        /// <returns>图片URL</returns>
        public async Task<(string, string)> GetPictureUrlAsync(
            PictureDto picture,
            int targetSize = 0,
            bool showDefaultPicture = true,
            string storeLocation = null,
            PictureTypes defaultPictureType = PictureTypes.Entity)
        {
            var defaulturl = await GetDefaultPictureUrlAsync(targetSize, defaultPictureType, storeLocation);
            if (picture == null)
            {
                return showDefaultPicture ? (defaulturl, defaulturl) : (string.Empty, string.Empty);
            }

            byte[] pictureBinary = null;
            if (picture.IsNew)
            {
                await DeletePictureThumbs(picture.Id);
                pictureBinary = await LoadPictureBinaryAsync(picture);

                if ((pictureBinary?.Length ?? 0) == 0)
                {
                    return showDefaultPicture ? (defaulturl, defaulturl) : (string.Empty, string.Empty);
                }

                // 不验证二进制流，防止出现异常
                picture = await UpdatePictureAsync(
                    picture.Id,
                    pictureBinary,
                    picture.MimeType,
                    picture.SeoFilename,
                    picture.AltAttribute,
                    picture.TitleAttribute,
                    false,
                    false);
            }

            var seoFileName = picture.SeoFilename; // = 获取图片名称(图片的SEO文件名);

            var lastPart = await GetFileExtensionFromMimeTypeAsync(picture.MimeType);
            var fileName = $"{picture.Id:0000000}_0.{lastPart}";
            var pip = GetImagesPathUrl() + fileName;

            string thumbFileName;
            if (targetSize == 0)
            {
                thumbFileName = !string.IsNullOrEmpty(seoFileName) ? $"{picture.Id:0000000}_{seoFileName}.{lastPart}" : $"{picture.Id:0000000}.{lastPart}";
            }
            else
            {
                thumbFileName = !string.IsNullOrEmpty(seoFileName) ? $"{picture.Id:0000000}_{seoFileName}_{targetSize}.{lastPart}" : $"{picture.Id:0000000}_{targetSize}.{lastPart}";
            }

            var thumbFilePath = await GetThumbLocalPath(thumbFileName);

            // 名的互斥体有助于避免在不同的线程中创建相同的文件，
            // 并且不会显著降低性能，因为代码仅针对特定文件被阻止。
            using (var mutex = new Mutex(false, thumbFileName))
            {
                if (GeneratedThumbExists(thumbFilePath, thumbFileName))
                {
                    return (await GetThumbUrl(thumbFileName, storeLocation), pip);
                }

                mutex.WaitOne();

                // 检查文件是否已创建，而我们正在等待互斥体的释放。
                if (!GeneratedThumbExists(thumbFilePath, thumbFileName))
                {
                    pictureBinary ??= await LoadPictureBinaryAsync(picture);

                    if ((pictureBinary?.Length ?? 0) == 0)
                    {
                        return showDefaultPicture ? (defaulturl, defaulturl) : (string.Empty, string.Empty);
                    }

                    byte[] pictureBinaryResized;
                    if (targetSize != 0)
                    {
                        // 需要调整大小
                        using var image = Image.Load<Rgba32>(pictureBinary);
                        image.Mutate(imageProcess => imageProcess.Resize(new ResizeOptions
                        {
                            Mode = ResizeMode.Max,
                            Size = CalculateDimensions(image.Size, targetSize),
                        }));

                        pictureBinaryResized = await EncodeImage(image, image.Metadata.DecodedImageFormat);
                    }
                    else
                    {
                        // 创建图片数据流的副本
                        pictureBinaryResized = pictureBinary.ToArray();
                    }

                    SaveThumb(thumbFilePath, thumbFileName, picture.MimeType, pictureBinaryResized);
                }
            }

            return (await GetThumbUrl(thumbFileName, storeLocation), pip);
        }
        #endregion

        #region 获取图片本地路径

        /// <summary>
        /// 获取图片本地路径
        /// </summary>
        /// <param name="picture">图片实例</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultPicture">指示是否显示默认图片的值</param>
        /// <returns>返回路径</returns>
        public async Task<string> GetThumbLocalPathAsync(PictureDto picture, int targetSize = 0, bool showDefaultPicture = true)
        {
            var url = await GetPictureUrlAsync(picture.Id, targetSize, showDefaultPicture);
            if (string.IsNullOrEmpty(url.Item1))
            {
                return string.Empty;
            }

            return await GetThumbLocalPath(_fileProvider.GetFileName(url.Item1));
        }
        #endregion

        #region 获取图片本地路径

        /// <summary>
        /// 获取图片本地路径
        /// </summary>
        /// <param name="picture">图片实例</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultPicture">指示是否显示默认图片的值</param>
        /// <returns>返回路径</returns>
        public async Task<string> GetThumbLocalPathAsync(Guid pictureId, int targetSize = 0, bool showDefaultPicture = true)
        {
            var url = await GetPictureUrlAsync(pictureId, targetSize, showDefaultPicture);
            if (string.IsNullOrEmpty(url.Item1))
            {
                return string.Empty;
            }

            return await GetThumbLocalPath(_fileProvider.GetFileName(url.Item1));
        }
        #endregion

        #endregion

        #region CRUD methods

        #region 得到一张照片

        /// <summary>
        /// 得到一张照片
        /// </summary>
        /// <param name="pictureId">图片ID</param>
        /// <returns>返回图片信息</returns>
        public async Task<PictureDto> GetPictureByIdAsync(Guid pictureId)
        {
            if (pictureId == Guid.Empty)
            {
                return null;
            }

            return await base.GetAsync(pictureId);
        }
        #endregion

        #region 删除图片

        /// <summary>
        /// 删除图片
        /// </summary>
        /// <param name="pictureId">图片ID</param>
        /// <returns>无返回值</returns>
        public async Task DeletePictureAsync(Guid pictureId)
        {
            var pic = await GetAsync(pictureId);
            await DeletePictureAsync(pic);
        }

        /// <summary>
        /// 删除图片
        /// </summary>
        /// <param name="picture">要删除的图片</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeletePictureAsync(PictureDto picture)
        {
            try
            {
                if (picture == null)
                {
                    throw new ArgumentNullException("");
                }

                // 删除缩略图
                await DeletePictureThumbs(picture.Id);

                // 从文件系统中删除数据
                if (!StoreInDb)
                {
                    await DeletePictureOnFileSystem(picture);
                }
                // 从数据库里删除
                await DeleteByIdAsync(picture.Id);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private string L(string empty)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region 获取一组图片

        /// <summary>
        /// 获取一组图片
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<PictureDto>> GetPicturesAsync(PagedPictureDto input)
        {
            var query = await Repository.GetQueryableAsync();

            if (!string.IsNullOrEmpty(input.VirtualPath))
            {
                query = input.VirtualPath.EndsWith('/') ? query.Where(p => p.VirtualPath.StartsWith(input.VirtualPath) || p.VirtualPath == input.VirtualPath.TrimEnd('/')) : query.Where(p => p.VirtualPath == input.VirtualPath);
            }

            var total = query.Count();

            query = query.OrderByDescending(p => p.Id);

            var unsortedlist = query.ToList();

            IList<PictureDto> list = ObjectMapper.Map<List<Picture>, List<PictureDto>>(unsortedlist);

            // 分页
            return new PagedResultDto<PictureDto>(total, list as IReadOnlyList<PictureDto>);
        }
        #endregion

        #region 获取一组图片

        /// <summary>
        /// 获取一组图片
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<List<PictureDto>> GetPicturesAsync(List<Guid> input)
        {
            var query = (await Repository.GetQueryableAsync()).Where(c => input.Contains(c.Id)).ToList();

            List<PictureDto> list = ObjectMapper.Map<List<Picture>, List<PictureDto>>(query);

            return list;
        }
        #endregion

        #region 插入图片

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
        public async Task<PictureDto> InsertPictureAsync(
            byte[] pictureBinary,
            string mimeType,
            string seoFilename,
            string fileName,
            string altAttribute = null,
            string titleAttribute = null,
            string virtualPath = null,
            bool isNew = true,
            bool validateBinary = true)
        {
            mimeType = mimeType ?? string.Empty;
            mimeType = EnsureMaximumLength(mimeType, 20);

            seoFilename = EnsureMaximumLength(seoFilename, 128);

            if (validateBinary)
            {
                pictureBinary = await ValidatePictureAsync(pictureBinary, mimeType);
            }
            var id = Guid.NewGuid();
            var picture = new Picture(id)
            {
                MimeType = mimeType,
                SeoFilename = seoFilename,
                AltAttribute = altAttribute,
                TitleAttribute = titleAttribute,
                IsNew = isNew,
                StoreInDb = StoreInDb,
                TenantId = CurrentTenant.Id,
                VirtualPath = await SavePictureInFile(id, pictureBinary, mimeType),
                PictureSize = pictureBinary.Length,
                OriginalName = fileName
            };
            var result = await Repository.InsertAsync(picture);

            var entity = ObjectMapper.Map<Picture, PictureDto>(result);
            if (StoreInDb)
            {
                await UpdatePictureBinary(entity, StoreInDb ? pictureBinary : Array.Empty<byte>());
            }

            return entity;
        }
        #endregion

        #region 插入图片

        /// <summary>
        /// 插入图片
        /// </summary>
        /// <param name="formFile">提交的文件内容</param>
        /// <param name="defaultFileName">默认文件名</param>
        /// <param name="virtualPath">虚拟路径</param>
        /// <returns>图片实体</returns>
        public async Task<PictureDto> InsertPictureAsync(IFormFile formFile, string defaultFileName = "", string virtualPath = "")
        {
            var imgExt = new List<string> { ".bmp", ".gif", ".jpeg", ".jpg", ".jpe", ".jfif", ".pjpeg", ".pjp", ".png", ".tiff", ".tif", } as IReadOnlyCollection<string>;

            var fileName = formFile.FileName;
            if (string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(defaultFileName))
            {
                fileName = defaultFileName;
            }

            // 删除路径（IE）
            fileName = _fileProvider.GetFileName(fileName);

            var contentType = formFile.ContentType;

            var fileExtension = _fileProvider.GetFileExtension(fileName);
            if (!string.IsNullOrEmpty(fileExtension))
            {
                fileExtension = fileExtension.ToLowerInvariant();
            }

            if (imgExt.All(ext => !ext.Equals(fileExtension, StringComparison.CurrentCultureIgnoreCase)))
            {
                return null;
            }

            // contentType并不总是可用的
            // 所以我们在这里手动更新
            // http://www.sfsu.edu/training/mimetype.htm
            if (string.IsNullOrEmpty(contentType))
            {
                switch (fileExtension)
                {
                    case ".bmp":
                        contentType = MimeTypes.ImageBmp;
                        break;
                    case ".gif":
                        contentType = MimeTypes.ImageGif;
                        break;
                    case ".jpeg":
                    case ".jpg":
                    case ".jpe":
                    case ".jfif":
                    case ".pjpeg":
                    case ".pjp":
                        contentType = MimeTypes.ImageJpeg;
                        break;
                    case ".png":
                        contentType = MimeTypes.ImagePng;
                        break;
                    case ".tiff":
                    case ".tif":
                        contentType = MimeTypes.ImageTiff;
                        break;
                    default:
                        break;
                }
            }

            var picture = await InsertPictureAsync(_downloadService.GetDownloadBits(formFile), contentType, _fileProvider.GetFileNameWithoutExtension(fileName), fileName, null, null, virtualPath);
            if (string.IsNullOrEmpty(virtualPath))
            {
                return picture;
            }

            return picture;
        }
        #endregion

        #region 更新图片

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
        public async Task<PictureDto> UpdatePictureAsync(
            Guid pictureId,
            byte[] pictureBinary,
            string mimeType,
            string seoFilename,
            string altAttribute = null,
            string titleAttribute = null,
            bool isNew = true,
            bool validateBinary = true)
        {
            mimeType = EnsureMaximumLength(mimeType, 20);

            seoFilename = EnsureMaximumLength(seoFilename, 128);

            if (validateBinary)
            {
                pictureBinary = await ValidatePictureAsync(pictureBinary, mimeType);
            }

            var picture = await GetPictureByIdAsync(pictureId);
            if (picture == null)
            {
                return null;
            }

            // 如果图片已更改，请删除旧的缩略图
            if (seoFilename != picture.SeoFilename)
            {
                await DeletePictureThumbs(picture.Id);
            }

            picture.MimeType = mimeType;
            picture.SeoFilename = seoFilename;
            picture.AltAttribute = altAttribute;
            picture.TitleAttribute = titleAttribute;
            picture.IsNew = isNew;

            await UpdateAsync(pictureId, picture);
            await UpdatePictureBinary(picture, StoreInDb ? pictureBinary : Array.Empty<byte>());

            if (!StoreInDb)
            {
                await SavePictureInFile(picture.Id, pictureBinary, mimeType);
            }

            return picture;
        }
        #endregion

        #region 更新图片

        /// <summary>
        /// 更新图片
        /// </summary>
        /// <param name="picture">要更新的图片</param>
        /// <returns>图片</returns>
        public async Task<PictureDto> UpdatePictureAsync(PictureDto picture)
        {
            if (picture == null)
            {
                return null;
            }

            var seoFilename = EnsureMaximumLength(picture.SeoFilename, 128);

            // 如果图片已更改，请删除旧缩略图
            if (seoFilename != picture.SeoFilename)
            {
                await DeletePictureThumbs(picture.Id);
            }

            picture.SeoFilename = seoFilename;

            await UpdateAsync(picture.Id, picture);
            var pircturBinary = await GetPictureBinaryByPictureIdAsync(picture.Id);
            await UpdatePictureBinary(picture, StoreInDb ? pircturBinary.BinaryData : Array.Empty<byte>());

            if (!StoreInDb)
            {
                await SavePictureInFile(picture.Id, pircturBinary.BinaryData, picture.MimeType);
            }

            return picture;
        }
        #endregion

        #region 按图片标识符获取产品图片二进制

        /// <summary>
        /// 按图片标识符获取产品图片二进制
        /// </summary>
        /// <param name="pictureId">图片Id</param>
        /// <returns>图片二进制流</returns>
        public async Task<PictureBinaryDto> GetPictureBinaryByPictureIdAsync(Guid pictureId)
        {
            var result = (await _pictureBinaryRepository.GetQueryableAsync()).FirstOrDefault(pb => pb.PictureId == pictureId);
            return ObjectMapper.Map<PictureBinary, PictureBinaryDto>(result);
        }
        #endregion

        #region 更新图片的SEO文件名

        /// <summary>
        /// 更新图片的SEO文件名
        /// </summary>
        /// <param name="pictureId">图片标识符</param>
        /// <param name="seoFilename">SEO文件名</param>
        /// <returns>图片</returns>
        public async Task<PictureDto> SetSeoFilenameAsync(Guid pictureId, string seoFilename)
        {
            var picture = await GetPictureByIdAsync(pictureId);
            if (picture == null)
            {
                return null;
            }

            // 如果已更改，请更新
            if (seoFilename != picture.SeoFilename)
            {
                var picbinary = await LoadPictureBinaryAsync(picture);

                // 更新图片
                picture = await UpdatePictureAsync(picture.Id, picbinary, picture.MimeType, seoFilename, picture.AltAttribute, picture.TitleAttribute, true, false);
            }

            return picture;
        }
        #endregion

        #region 验证输入图片尺寸

        /// <summary>
        /// 验证输入图片尺寸
        /// </summary>
        /// <param name="pictureBinary">图片二进制流</param>
        /// <param name="mimeType">图片MIME类型</param>
        /// <returns>图片二进制流或者引发的异常</returns>
        public async Task<byte[]> ValidatePictureAsync(byte[] pictureBinary, string mimeType)
        {
            using var image = Image.Load<Rgba32>(pictureBinary);

            var _mediaSettings = await _settingService.GetLibrarySettings();
            // 根据最大尺寸调整图像大小
            if (Math.Max(image.Height, image.Width) > _mediaSettings.MaximumImageSize)
            {
                image.Mutate(imageProcess => imageProcess.Resize(new ResizeOptions
                {
                    Mode = ResizeMode.Max,
                    Size = new Size(_mediaSettings.MaximumImageSize),
                }));
            }

            return await EncodeImage(image, image.Metadata.DecodedImageFormat);
        }
        #endregion

        #endregion

        #endregion

        #region Utilities

        /// <summary>
        /// 确保最大长度
        /// </summary>
        /// <param name="str">文件名</param>
        /// <param name="maxLength">最大长度</param>
        /// <param name="postfix">后缀</param>
        /// <returns>返回文件名</returns>
        protected string EnsureMaximumLength(string str, int maxLength, string postfix = null)
        {
            if (string.IsNullOrEmpty(str))
            {
                return str;
            }

            if (str.Length <= maxLength)
            {
                return str;
            }

            var pLen = postfix?.Length ?? 0;

            var result = str.Substring(0, maxLength - pLen);
            if (!string.IsNullOrEmpty(postfix))
            {
                result += postfix;
            }

            return result;
        }

        #region 在保持纵横比的同时计算图片尺寸

        /// <summary>
        /// 在保持纵横比的同时计算图片尺寸
        /// </summary>
        /// <param name="originalSize">原始图片大小</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="resizeType">调整类型</param>
        /// <param name="ensureSizePositive">是否应确保大小值为正的值</param>
        /// <returns>返回图片尺寸</returns>
        protected virtual Size CalculateDimensions(
            Size originalSize,
            int targetSize,
            ResizeTypes resizeType = ResizeTypes.LongestSide,
            bool ensureSizePositive = true)
        {
            float width, height;

            switch (resizeType)
            {
                case ResizeTypes.LongestSide:
                    if (originalSize.Height > originalSize.Width)
                    {
                        // 头像
                        width = originalSize.Width * (targetSize / (float)originalSize.Height);
                        height = targetSize;
                    }
                    else
                    {
                        // 景观
                        width = targetSize;
                        height = originalSize.Height * (targetSize / (float)originalSize.Width);
                    }

                    break;
                case ResizeTypes.Width:
                    width = targetSize;
                    height = originalSize.Height * (targetSize / (float)originalSize.Width);
                    break;
                case ResizeTypes.Height:
                    width = originalSize.Width * (targetSize / (float)originalSize.Height);
                    height = targetSize;
                    break;
                default:
                    throw new Exception("Not supported ResizeType");
            }

            if (!ensureSizePositive)
            {
                return new Size((int)Math.Round(width), (int)Math.Round(height));
            }

            if (width < 1)
            {
                width = 1;
            }

            if (height < 1)
            {
                height = 1;
            }

            // 我们调用数学。四舍五入以确保不渲染白色背景
            return new Size((int)Math.Round(width), (int)Math.Round(height));
        }
        #endregion

        #region 从文件加载图片

        /// <summary>
        /// 从文件加载图片
        /// </summary>
        /// <param name="pictureId">图片ID</param>
        /// <param name="mimeType">MIME类型</param>
        /// <returns>图片二进制流</returns>
        protected async Task<byte[]> LoadPictureFromFile(Guid pictureId, string mimeType)
        {
            var lastPart = await GetFileExtensionFromMimeTypeAsync(mimeType);
            var fileName = $"{pictureId:0000000}_0.{lastPart}";
            var filePath = GetPictureLocalPath(fileName);

            return _fileProvider.ReadAllBytes(filePath);
        }
        #endregion

        #region 在文件系统中保存图片

        /// <summary>
        /// 在文件系统中保存图片
        /// </summary>
        /// <param name="pictureId">图片ID</param>
        /// <param name="pictureBinary">图片二进制流</param>
        /// <param name="mimeType">MIME类型</param>
        /// <returns>无返回值</returns>
        protected async Task<string> SavePictureInFile(Guid pictureId, byte[] pictureBinary, string mimeType)
        {
            var lastPart = await GetFileExtensionFromMimeTypeAsync(mimeType);
            var fileName = $"{pictureId.ToString()}_0.{lastPart}";
            var localPath = GetPictureLocalPath(fileName);
            _fileProvider.WriteAllBytes(localPath, pictureBinary);

            var fullfile = _fileProvider.GetVirtualPath(localPath);
            return fullfile + "/" + fileName;
        }
        #endregion

        #region 删除文件系统中的图片

        /// <summary>
        /// 删除文件系统中的图片
        /// </summary>
        /// <param name="picture">图片信息</param>
        /// <returns>无返回值</returns>
        protected async Task DeletePictureOnFileSystem(PictureDto picture)
        {
            if (picture == null)
            {
                throw new ArgumentNullException(nameof(picture));
            }

            var lastPart = await GetFileExtensionFromMimeTypeAsync(picture.MimeType);
            var fileName = $"{picture.Id:0000000}_0.{lastPart}";
            var filePath = GetPictureLocalPath(fileName);
            _fileProvider.DeleteFile(filePath);
        }
        #endregion

        #region 删除缩略图片

        /// <summary>
        ///  删除缩略图片
        /// </summary>
        /// <param name="pictureId">图片</param>
        protected virtual async Task DeletePictureThumbs(Guid pictureId)
        {
            var filter = $"{pictureId:0000000}*.*";
            var currentFiles = _fileProvider.GetFiles(_fileProvider.GetAbsolutePath(MediaDefaults.ImageThumbsPath), filter, false);
            foreach (var currentFileName in currentFiles)
            {
                var thumbFilePath = await GetThumbLocalPath(currentFileName);
                _fileProvider.DeleteFile(thumbFilePath);
            }
        }
        #endregion

        #region 获取缩略图本地路径

        /// <summary>
        /// 获取缩略图本地路径
        /// </summary>
        /// <param name="thumbFileName">文件名</param>
        /// <returns>图片路径</returns>
        protected virtual async Task<string> GetThumbLocalPath(string thumbFileName)
        {
            var thumbsDirectoryPath = _fileProvider.GetAbsolutePath(MediaDefaults.ImageThumbsPath);
            var _mediaSettings = await _settingService.GetLibrarySettings();
            if (_mediaSettings.MultipleThumbDirectories)
            {
                // 获取文件名的前两个字母
                var fileNameWithoutExtension = _fileProvider.GetFileNameWithoutExtension(thumbFileName);
                if (fileNameWithoutExtension != null && fileNameWithoutExtension.Length > MediaDefaults.MultipleThumbDirectoriesLength)
                {
                    var subDirectoryName = fileNameWithoutExtension.Substring(0, MediaDefaults.MultipleThumbDirectoriesLength);
                    thumbsDirectoryPath = _fileProvider.GetAbsolutePath(MediaDefaults.ImageThumbsPath, subDirectoryName);
                    _fileProvider.CreateDirectory(thumbsDirectoryPath);
                }
            }

            var thumbFilePath = _fileProvider.Combine(thumbsDirectoryPath, thumbFileName);
            return thumbFilePath;
        }
        #endregion

        #region 获取图像路径URL

        /// <summary>
        /// 获取图像路径URL
        /// </summary>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <returns>返回图片路径</returns>
        protected virtual async Task<string> GetImagesPathUrl(string storeLocation = null)
        {
            var pathBase = _httpContextAccessor.HttpContext.Request.PathBase.Value ?? string.Empty;
            var _mediaSettings = await _settingService.GetLibrarySettings();
            var imagesPathUrl = _mediaSettings.UseAbsoluteImagePath ? storeLocation : $"{pathBase}/";

            imagesPathUrl = string.IsNullOrEmpty(imagesPathUrl) ? string.Empty : imagesPathUrl;

            imagesPathUrl += "images/";

            return imagesPathUrl;
        }
        #endregion

        #region 获取图片（缩略图）URL

        /// <summary>
        /// 获取图片（缩略图）URL
        /// </summary>
        /// <param name="thumbFileName">文件名</param>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <returns>本地缩略图片路径</returns>
        protected virtual async Task<string> GetThumbUrl(string thumbFileName, string storeLocation = null)
        {
            var url = GetImagesPathUrl(storeLocation) + "thumbs/";
            var _mediaSettings = await _settingService.GetLibrarySettings();
            if (_mediaSettings.MultipleThumbDirectories)
            {
                // 获取文件名的前两个字母
                var fileNameWithoutExtension = _fileProvider.GetFileNameWithoutExtension(thumbFileName);
                if (fileNameWithoutExtension != null && fileNameWithoutExtension.Length > MediaDefaults.MultipleThumbDirectoriesLength)
                {
                    var subDirectoryName = fileNameWithoutExtension.Substring(0, MediaDefaults.MultipleThumbDirectoriesLength);
                    url = url + subDirectoryName + "/";
                }
            }

            url = url + thumbFileName;
            return url;
        }
        #endregion

        #region 获取图片本地路径。当图像存储在文件系统（不在数据库中）上时使用

        /// <summary>
        /// 获取图片本地路径。当图像存储在文件系统（不在数据库中）上时使用
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <returns>本地图片路径</returns>
        protected virtual string GetPictureLocalPath(string fileName)
        {
            return _fileProvider.GetAbsolutePath("wwwroot/upload_images", fileName);
        }
        #endregion

        #region 根据图片存储设置获取加载的图片二进制文件

        /// <summary>
        /// 根据图片存储设置获取加载的图片二进制文件
        /// </summary>
        /// <param name="picture">文件名</param>
        /// <param name="fromDb">从数据库加载；否则，从文件系统加载</param>
        /// <returns>图片二进制流</returns>
        protected async Task<byte[]> LoadPictureBinary(PictureDto picture, bool fromDb)
        {
            if (picture == null)
            {
                throw new ArgumentNullException(nameof(picture));
            }

            var pic_binary = await GetPictureBinaryByPictureIdAsync(picture.Id);
            var result = fromDb
                ? pic_binary?.BinaryData ?? Array.Empty<byte>()
                : await LoadPictureFromFile(picture.Id, picture.MimeType);

            return result;
        }
        #endregion

        #region  获取一个值，该值指示某个文件（缩略图）是否已存在

        /// <summary>
        /// 获取一个值，该值指示某个文件（缩略图）是否已存在
        /// </summary>
        /// <param name="thumbFilePath">缩略图文件地址</param>
        /// <param name="thumbFileName">缩略图名</param>
        /// <returns>结果</returns>
        protected virtual bool GeneratedThumbExists(string thumbFilePath, string thumbFileName)
        {
            var file = thumbFilePath.Split('.').Length > 0 ? thumbFilePath : thumbFilePath + thumbFileName;
            return _fileProvider.FileExists(file);
        }
        #endregion

        #region 保存一个值，该值指示某个文件（缩略图）是否已存在

        /// <summary>
        /// 保存一个值，该值指示某个文件（缩略图）是否已存在
        /// </summary>
        /// <param name="thumbFilePath">缩略图文件路径</param>
        /// <param name="thumbFileName">缩略图文件名</param>
        /// <param name="mimeType">MIME类型</param>
        /// <param name="binary">图片二进制流</param>
        protected virtual void SaveThumb(string thumbFilePath, string thumbFileName, string mimeType, byte[] binary)
        {
            // 判断文件夹是否存在
            var thumbsDirectoryPath = _fileProvider.GetAbsolutePath(MediaDefaults.ImageThumbsPath);
            _fileProvider.CreateDirectory(thumbsDirectoryPath);

            // 保存
            _fileProvider.WriteAllBytes(thumbFilePath, binary);
        }
        #endregion

        #region 更新图片二进制数据

        /// <summary>
        /// 更新图片二进制数据
        /// </summary>
        /// <param name="picture">图片对象</param>
        /// <param name="binaryData">图片二进制数据</param>
        /// <returns>图片二进制流</returns>
        protected async Task<PictureBinaryDto> UpdatePictureBinary(PictureDto picture, byte[] binaryData)
        {
            if (picture == null)
            {
                throw new ArgumentNullException(nameof(picture));
            }

            var pictureBinary = await GetPictureBinaryByPictureIdAsync(picture.Id);

            var isNew = pictureBinary == null;

            var entity = ObjectMapper.Map<PictureBinaryDto, PictureBinary>(pictureBinary);
            if (isNew && (binaryData == null || binaryData.Length == 0))
            {
                return null;
            }

            if (isNew)
            {
                entity = new PictureBinary
                {
                    PictureId = picture.Id,
                };
            }

            entity.BinaryData = binaryData;

            if (isNew)
            {
                await _pictureBinaryRepository.InsertAsync(entity);
            }
            else
            {
                await _pictureBinaryRepository.UpdateAsync(entity);
            }
            return ObjectMapper.Map<PictureBinary, PictureBinaryDto>(entity);
        }
        #endregion

        #region 根据指定的图像格式将图像编码为字节数组、

        /// <summary>
        /// 根据指定的图像格式将图像编码为字节数组
        /// </summary>
        /// <typeparam name="TPixel">像素数据类型</typeparam>
        /// <param name="image">图像数据</param>
        /// <param name="imageFormat">图像格式</param>
        /// <param name="quality">将用于编码图像的质量索引</param>
        /// <returns>图像二进制数据</returns>
        protected async Task<byte[]> EncodeImage<TPixel>(Image<TPixel> image, IImageFormat imageFormat, int? quality = null) where TPixel : unmanaged, IPixel<TPixel>
        {
            using var stream = new MemoryStream();
            var imageEncoder = Default.ImageFormatsManager.GetEncoder(imageFormat);
            var _mediaSettings = await _settingService.GetLibrarySettings();
            switch (imageEncoder)
            {
                case JpegEncoder jpegEncoder:
                    // jpegEncoder.Subsample = JpegSubsample.Ratio444;
                    jpegEncoder = new JpegEncoder { Quality = quality ?? _mediaSettings.DefaultImageQuality };
                    jpegEncoder.Encode(image, stream);
                    break;

                case PngEncoder pngEncoder:
                    pngEncoder = new PngEncoder { ColorType = PngColorType.RgbWithAlpha };
                    pngEncoder.Encode(image, stream);
                    break;

                case BmpEncoder bmpEncoder:
                    bmpEncoder = new BmpEncoder { BitsPerPixel = BmpBitsPerPixel.Pixel32 };
                    bmpEncoder.Encode(image, stream);
                    break;

                case GifEncoder gifEncoder:
                    gifEncoder.Encode(image, stream);
                    break;

                default:
                    imageEncoder.Encode(image, stream);
                    break;
            }

            return await Task.Run(() =>
            {
                return stream.ToArray();
            });
        }
        #endregion

        #region   存储Unicode字符及其“标准化”

        /// <summary>
        /// 存储Unicode字符及其“标准化”
        /// 哈希表的值。参考字符代码
        /// 因为这是最常见的
        /// 参考他们。
        /// 大写的-案例注释是Unicode数据库中的标识符.
        /// 小写的- 混合的 评论是作者的
        /// </summary>
        protected virtual void InitializeSeoCharacterTable()
        {
            lock (_lock)
            {
                _seoCharacterTable = new Dictionary<string, string>
                {
                    { ToUnichar("0041"), "A" }, { ToUnichar("0042"), "B" }, { ToUnichar("0043"), "C" }, { ToUnichar("0044"), "D" }, { ToUnichar("0045"), "E" },
                    { ToUnichar("0046"), "F" }, { ToUnichar("0047"), "G" }, { ToUnichar("0048"), "H" }, { ToUnichar("0049"), "I" }, { ToUnichar("004A"), "J" },
                    { ToUnichar("004B"), "K" }, { ToUnichar("004C"), "L" }, { ToUnichar("004D"), "M" }, { ToUnichar("004E"), "N" }, { ToUnichar("004F"), "O" },
                    { ToUnichar("0064"), "P" }, { ToUnichar("0051"), "Q" }, { ToUnichar("0052"), "R" }, { ToUnichar("0053"), "S" }, { ToUnichar("0054"), "T" },
                    { ToUnichar("0055"), "U" }, { ToUnichar("0056"), "V" }, { ToUnichar("0057"), "W" }, { ToUnichar("0058"), "X" }, { ToUnichar("0059"), "Y" },
                    { ToUnichar("005A"), "Z" }, { ToUnichar("0061"), "a" }, { ToUnichar("0062"), "b" }, { ToUnichar("0063"), "c" }, { ToUnichar("0064"), "d" },
                    { ToUnichar("0065"), "e" }, { ToUnichar("0066"), "f" }, { ToUnichar("0067"), "g" }, { ToUnichar("0068"), "h" }, { ToUnichar("0069"), "i" },
                    { ToUnichar("006A"), "j" }, { ToUnichar("006B"), "k" }, { ToUnichar("006C"), "l" }, { ToUnichar("006D"), "m" }, { ToUnichar("006E"), "n" },
                    { ToUnichar("006F"), "o" }, { ToUnichar("0070"), "p" }, { ToUnichar("0071"), "q" }, { ToUnichar("0072"), "r" }, { ToUnichar("0073"), "s" },
                    { ToUnichar("0074"), "t" }, { ToUnichar("0075"), "u" }, { ToUnichar("0076"), "v" }, { ToUnichar("0077"), "w" }, { ToUnichar("0078"), "x" },
                    { ToUnichar("0079"), "y" }, { ToUnichar("007A"), "z" }, { ToUnichar("00AA"), "a" }, { ToUnichar("00BA"), "o" }, { ToUnichar("00C0"), "A" },
                    { ToUnichar("00C1"), "A" }, { ToUnichar("00C2"), "A" }, { ToUnichar("00C3"), "A" }, { ToUnichar("00C4"), "A" }, { ToUnichar("00C5"), "A" },
                    { ToUnichar("00C6"), "AE" }, { ToUnichar("00C7"), "C" }, { ToUnichar("00C8"), "E" }, { ToUnichar("00C9"), "E" }, { ToUnichar("00CA"), "E" },
                    { ToUnichar("00CB"), "E" }, { ToUnichar("00CC"), "I" }, { ToUnichar("00CD"), "I" }, { ToUnichar("00CE"), "I" }, { ToUnichar("00CF"), "I" },
                    { ToUnichar("00D0"), "D" }, { ToUnichar("00D1"), "N" }, { ToUnichar("00D2"), "O" }, { ToUnichar("00D3"), "O" }, { ToUnichar("00D4"), "O" },
                    { ToUnichar("00D5"), "O" }, { ToUnichar("00D6"), "O" }, { ToUnichar("00D8"), "O" }, { ToUnichar("00D9"), "U" }, { ToUnichar("00DA"), "U" },
                    { ToUnichar("00DB"), "U" }, { ToUnichar("00DC"), "U" }, { ToUnichar("00DD"), "Y" }, { ToUnichar("00DE"), "Th" }, { ToUnichar("00DF"), "s" },
                    { ToUnichar("00E0"), "a" }, { ToUnichar("00E1"), "a" }, { ToUnichar("00E2"), "a" }, { ToUnichar("00E3"), "a" }, { ToUnichar("00E4"), "a" },
                    { ToUnichar("00E5"), "a" }, { ToUnichar("00E6"), "ae" }, { ToUnichar("00E7"), "c" }, { ToUnichar("00E8"), "e" }, { ToUnichar("00E9"), "e" },
                    { ToUnichar("00EA"), "e" }, { ToUnichar("00EB"), "e" }, { ToUnichar("00EC"), "i" }, { ToUnichar("00ED"), "i" }, { ToUnichar("00EE"), "i" },
                    { ToUnichar("00EF"), "i" }, { ToUnichar("00F0"), "d" }, { ToUnichar("00F1"), "n" }, { ToUnichar("00F2"), "o" }, { ToUnichar("00F3"), "o" },
                    { ToUnichar("00F4"), "o" }, { ToUnichar("00F5"), "o" }, { ToUnichar("00F6"), "o" }, { ToUnichar("00F8"), "o" }, { ToUnichar("00F9"), "u" },
                    { ToUnichar("00FA"), "u" }, { ToUnichar("00FB"), "u" }, { ToUnichar("00FC"), "u" }, { ToUnichar("00FD"), "y" }, { ToUnichar("00FE"), "th" },
                    { ToUnichar("00FF"), "y" }, { ToUnichar("0128"), "A" }, { ToUnichar("0101"), "a" }, { ToUnichar("0102"), "A" }, { ToUnichar("0103"), "a" },
                    { ToUnichar("0104"), "A" }, { ToUnichar("0105"), "a" }, { ToUnichar("0106"), "C" }, { ToUnichar("0107"), "c" }, { ToUnichar("0108"), "C" },
                    { ToUnichar("0109"), "c" }, { ToUnichar("010A"), "C" }, { ToUnichar("010B"), "c" }, { ToUnichar("010C"), "C" }, { ToUnichar("010D"), "c" },
                    { ToUnichar("010E"), "D" }, { ToUnichar("010F"), "d" }, { ToUnichar("0110"), "D" }, { ToUnichar("0111"), "d" }, { ToUnichar("0112"), "E" },
                    { ToUnichar("0113"), "e" }, { ToUnichar("0114"), "E" }, { ToUnichar("0115"), "e" }, { ToUnichar("0116"), "E" }, { ToUnichar("0117"), "e" },
                    { ToUnichar("0118"), "E" }, { ToUnichar("0119"), "e" }, { ToUnichar("011A"), "E" }, { ToUnichar("011B"), "e" }, { ToUnichar("011C"), "G" },
                    { ToUnichar("011D"), "g" }, { ToUnichar("011E"), "G" }, { ToUnichar("011F"), "g" }, { ToUnichar("0120"), "G" }, { ToUnichar("0121"), "g" },
                    { ToUnichar("0122"), "G" }, { ToUnichar("0123"), "g" }, { ToUnichar("0124"), "H" }, { ToUnichar("0125"), "h" }, { ToUnichar("0126"), "H" },
                    { ToUnichar("0127"), "h" }, { ToUnichar("0128"), "I" }, { ToUnichar("0129"), "i" }, { ToUnichar("012A"), "I" }, { ToUnichar("012B"), "i" },
                    { ToUnichar("012C"), "I" }, { ToUnichar("012D"), "i" }, { ToUnichar("012E"), "I" }, { ToUnichar("012F"), "i" }, { ToUnichar("0130"), "I" },
                    { ToUnichar("0131"), "i" }, { ToUnichar("0132"), "I" }, { ToUnichar("0133"), "i" }, { ToUnichar("0134"), "J" }, { ToUnichar("0135"), "j" },
                    { ToUnichar("0136"), "K" }, { ToUnichar("0137"), "k" }, { ToUnichar("0138"), "k" }, { ToUnichar("0139"), "L" }, { ToUnichar("013A"), "l" },
                    { ToUnichar("013B"), "L" }, { ToUnichar("013C"), "l" }, { ToUnichar("013D"), "L" }, { ToUnichar("013E"), "l" }, { ToUnichar("013F"), "L" },
                    { ToUnichar("0140"), "l" }, { ToUnichar("0141"), "L" }, { ToUnichar("0142"), "l" }, { ToUnichar("0143"), "N" }, { ToUnichar("0144"), "n" },
                    { ToUnichar("0145"), "N" }, { ToUnichar("0146"), "n" }, { ToUnichar("0147"), "N" }, { ToUnichar("0148"), "n" }, { ToUnichar("0149"), "'n" },
                    { ToUnichar("014A"), "NG" }, { ToUnichar("014B"), "ng" }, { ToUnichar("014C"), "O" }, { ToUnichar("014D"), "o" }, { ToUnichar("014E"), "O" },
                    { ToUnichar("014F"), "o" }, { ToUnichar("0164"), "O" }, { ToUnichar("0151"), "o" }, { ToUnichar("0152"), "OE" }, { ToUnichar("0153"), "oe" },
                    { ToUnichar("0154"), "R" }, { ToUnichar("0155"), "r" }, { ToUnichar("0156"), "R" }, { ToUnichar("0157"), "r" }, { ToUnichar("0158"), "R" },
                    { ToUnichar("0159"), "r" }, { ToUnichar("015A"), "S" }, { ToUnichar("015B"), "s" }, { ToUnichar("015C"), "S" }, { ToUnichar("015D"), "s" },
                    { ToUnichar("015E"), "S" }, { ToUnichar("015F"), "s" }, { ToUnichar("0160"), "S" }, { ToUnichar("0161"), "s" }, { ToUnichar("0162"), "T" },
                    { ToUnichar("0163"), "t" }, { ToUnichar("0164"), "T" }, { ToUnichar("0165"), "t" }, { ToUnichar("0166"), "T" }, { ToUnichar("0167"), "t" },
                    { ToUnichar("0168"), "U" }, { ToUnichar("0169"), "u" }, { ToUnichar("016A"), "U" }, { ToUnichar("016B"), "u" }, { ToUnichar("016C"), "U" },
                    { ToUnichar("016D"), "u" }, { ToUnichar("016E"), "U" }, { ToUnichar("016F"), "u" }, { ToUnichar("0170"), "U" }, { ToUnichar("0171"), "u" },
                    { ToUnichar("0172"), "U" }, { ToUnichar("0173"), "u" }, { ToUnichar("0174"), "W" }, { ToUnichar("0175"), "w" }, { ToUnichar("0176"), "Y" },
                    { ToUnichar("0177"), "y" }, { ToUnichar("0178"), "Y" }, { ToUnichar("0179"), "Z" }, { ToUnichar("017A"), "z" }, { ToUnichar("017B"), "Z" },
                    { ToUnichar("017C"), "z" }, { ToUnichar("017D"), "Z" }, { ToUnichar("017E"), "z" }, { ToUnichar("017F"), "s" }, { ToUnichar("0180"), "b" },
                    { ToUnichar("0181"), "B" }, { ToUnichar("0182"), "B" }, { ToUnichar("0183"), "b" }, { ToUnichar("0184"), "6" }, { ToUnichar("0185"), "6" },
                    { ToUnichar("0186"), "O" }, { ToUnichar("0187"), "C" }, { ToUnichar("0188"), "c" }, { ToUnichar("0189"), "D" }, { ToUnichar("018A"), "D" },
                    { ToUnichar("018B"), "D" }, { ToUnichar("018C"), "d" }, { ToUnichar("018D"), "d" }, { ToUnichar("018E"), "E" }, { ToUnichar("018F"), "E" },
                    { ToUnichar("0190"), "E" }, { ToUnichar("0191"), "F" }, { ToUnichar("0192"), "f" }, { ToUnichar("0193"), "G" }, { ToUnichar("0194"), "G" },
                    { ToUnichar("0195"), "hv" }, { ToUnichar("0196"), "I" }, { ToUnichar("0197"), "I" }, { ToUnichar("0198"), "K" }, { ToUnichar("0199"), "k" },
                    { ToUnichar("019A"), "l" }, { ToUnichar("019B"), "l" }, { ToUnichar("019C"), "M" }, { ToUnichar("019D"), "N" }, { ToUnichar("019E"), "n" },
                    { ToUnichar("019F"), "O" }, { ToUnichar("01A0"), "O" }, { ToUnichar("01A1"), "o" }, { ToUnichar("01A2"), "OI" }, { ToUnichar("01A3"), "oi" },
                    { ToUnichar("01A4"), "P" }, { ToUnichar("01A5"), "p" }, { ToUnichar("01A6"), "YR" }, { ToUnichar("01A7"), "2" }, { ToUnichar("01A8"), "2" },
                    { ToUnichar("01A9"), "S" }, { ToUnichar("01AA"), "s" }, { ToUnichar("01AB"), "t" }, { ToUnichar("01AC"), "T" }, { ToUnichar("01AD"), "t" },
                    { ToUnichar("01AE"), "T" }, { ToUnichar("01AF"), "U" }, { ToUnichar("01B0"), "u" }, { ToUnichar("01B1"), "u" }, { ToUnichar("01B2"), "V" },
                    { ToUnichar("01B3"), "Y" }, { ToUnichar("01B4"), "y" }, { ToUnichar("01B5"), "Z" }, { ToUnichar("01B6"), "z" }, { ToUnichar("01B7"), "Z" },
                    { ToUnichar("01B8"), "Z" }, { ToUnichar("01B9"), "Z" }, { ToUnichar("01BA"), "z" }, { ToUnichar("01BB"), "2" }, { ToUnichar("01BC"), "5" },
                    { ToUnichar("01BD"), "5" }, { ToUnichar("01BF"), "w" }, { ToUnichar("01C0"), "!" }, { ToUnichar("01C1"), "!" }, { ToUnichar("01C2"), "!" },
                    { ToUnichar("01C3"), "!" }, { ToUnichar("01C4"), "DZ" }, { ToUnichar("01C5"), "DZ" }, { ToUnichar("01C6"), "d" }, { ToUnichar("01C7"), "Lj" },
                    { ToUnichar("01C8"), "Lj" }, { ToUnichar("01C9"), "lj" }, { ToUnichar("01CA"), "NJ" }, { ToUnichar("01CB"), "NJ" },  { ToUnichar("01CC"), "nj" },
                    { ToUnichar("01CD"), "A" }, { ToUnichar("01CE"), "a" }, { ToUnichar("01CF"), "I" }, { ToUnichar("01D0"), "i" }, { ToUnichar("01D1"), "O" },
                    { ToUnichar("01D2"), "o" }, { ToUnichar("01D3"), "U" }, { ToUnichar("01D4"), "u" }, { ToUnichar("01D5"), "U" }, { ToUnichar("01D6"), "u" },
                    { ToUnichar("01D7"), "U" }, { ToUnichar("01D8"), "u" }, { ToUnichar("01D9"), "U" }, { ToUnichar("01DA"), "u" }, { ToUnichar("01DB"), "U" },
                    { ToUnichar("01DC"), "u" }, { ToUnichar("01DD"), "e" }, { ToUnichar("01DE"), "A" }, { ToUnichar("01DF"), "a" }, { ToUnichar("01E0"), "A" },
                    { ToUnichar("01E1"), "a" }, { ToUnichar("01E2"), "AE" }, { ToUnichar("01E3"), "ae" }, { ToUnichar("01E4"), "G" }, { ToUnichar("01E5"), "g" },
                    { ToUnichar("01E6"), "G" }, { ToUnichar("01E7"), "g" }, { ToUnichar("01E8"), "K" }, { ToUnichar("01E9"), "k" }, { ToUnichar("01EA"), "O" },
                    { ToUnichar("01EB"), "o" }, { ToUnichar("01EC"), "O" }, { ToUnichar("01ED"), "o" }, { ToUnichar("01EE"), "Z" }, { ToUnichar("01EF"), "Z" },
                    { ToUnichar("01F0"), "j" }, { ToUnichar("01F1"), "DZ" }, { ToUnichar("01F2"), "DZ" }, { ToUnichar("01F3"), "dz" }, { ToUnichar("01F4"), "G" },
                    { ToUnichar("01F5"), "g" }, { ToUnichar("01F6"), "hv" }, { ToUnichar("01F7"), "w" }, { ToUnichar("01F8"), "N" }, { ToUnichar("01F9"), "n" },
                    { ToUnichar("01FA"), "A" }, { ToUnichar("01FB"), "a" }, { ToUnichar("01FC"), "AE" }, { ToUnichar("01FD"), "ae" }, { ToUnichar("01FE"), "O" },
                    { ToUnichar("01FF"), "o" }, { ToUnichar("0200"), "A" }, { ToUnichar("0201"), "a" }, { ToUnichar("0202"), "A" }, { ToUnichar("0203"), "a" },
                    { ToUnichar("0204"), "E" }, { ToUnichar("0205"), "e" }, { ToUnichar("0206"), "E" }, { ToUnichar("0207"), "e" }, { ToUnichar("0208"), "I" },
                    { ToUnichar("0209"), "i" }, { ToUnichar("020A"), "I" }, { ToUnichar("020B"), "i" }, { ToUnichar("020C"), "O" }, { ToUnichar("020D"), "o" },
                    { ToUnichar("020E"), "O" }, { ToUnichar("020F"), "o" }, { ToUnichar("0210"), "R" }, { ToUnichar("0211"), "r" }, { ToUnichar("0212"), "R" },
                    { ToUnichar("0213"), "r" }, { ToUnichar("0214"), "U" }, { ToUnichar("0215"), "u" }, { ToUnichar("0216"), "U" }, { ToUnichar("0217"), "u" },
                    { ToUnichar("0218"), "S" }, { ToUnichar("0219"), "s" }, { ToUnichar("021A"), "T" }, { ToUnichar("021B"), "t" }, { ToUnichar("021C"), "Z" },
                    { ToUnichar("021D"), "z" }, { ToUnichar("021E"), "H" }, { ToUnichar("021F"), "h" }, { ToUnichar("0220"), "N" }, { ToUnichar("0221"), "d" },
                    { ToUnichar("0222"), "OU" }, { ToUnichar("0223"), "ou" }, { ToUnichar("0224"), "Z" }, { ToUnichar("0225"), "z" }, { ToUnichar("0226"), "A" },
                    { ToUnichar("0227"), "a" }, { ToUnichar("0228"), "E" }, { ToUnichar("0229"), "e" }, { ToUnichar("022A"), "O" }, { ToUnichar("022B"), "o" },
                    { ToUnichar("022C"), "O" }, { ToUnichar("022D"), "o" }, { ToUnichar("022E"), "O" }, { ToUnichar("022F"), "o" }, { ToUnichar("0230"), "O" },
                    { ToUnichar("0231"), "o" }, { ToUnichar("0232"), "Y" }, { ToUnichar("0233"), "y" }, { ToUnichar("0234"), "l" }, { ToUnichar("0235"), "n" },
                    { ToUnichar("0236"), "t" }, { ToUnichar("0264"), "a" }, { ToUnichar("0251"), "a" }, { ToUnichar("0252"), "a" }, { ToUnichar("0253"), "b" },
                    { ToUnichar("0254"), "o" }, { ToUnichar("0256"), "c" }, { ToUnichar("0256"), "d" }, { ToUnichar("0257"), "d" }, { ToUnichar("0258"), "e" },
                    { ToUnichar("0259"), "e" }, { ToUnichar("025A"), "e" }, { ToUnichar("025B"), "e" }, { ToUnichar("025C"), "e" }, { ToUnichar("025D"), "e" },
                    { ToUnichar("025E"), "e" }, { ToUnichar("025F"), "j" }, { ToUnichar("0260"), "g" }, { ToUnichar("0261"), "g" }, { ToUnichar("0262"), "G" },
                    { ToUnichar("0263"), "g" }, { ToUnichar("0264"), "y" }, { ToUnichar("0265"), "h" }, { ToUnichar("0266"), "h" }, { ToUnichar("0267"), "h" },
                    { ToUnichar("0268"), "i" }, { ToUnichar("0269"), "i" }, { ToUnichar("026A"), "I" }, { ToUnichar("026B"), "l" }, { ToUnichar("026C"), "l" },
                    { ToUnichar("026D"), "l" }, { ToUnichar("026E"), "lz" }, { ToUnichar("026F"), "m" }, { ToUnichar("0270"), "m" }, { ToUnichar("0271"), "m" },
                    { ToUnichar("0272"), "n" }, { ToUnichar("0273"), "n" }, { ToUnichar("0274"), "N" }, { ToUnichar("0275"), "o" }, { ToUnichar("0276"), "OE" },
                    { ToUnichar("0277"), "o" }, { ToUnichar("0278"), "ph" }, { ToUnichar("0279"), "r" }, { ToUnichar("027A"), "r" }, { ToUnichar("027B"), "r" },
                    { ToUnichar("027C"), "r" }, { ToUnichar("027D"), "r" }, { ToUnichar("027E"), "r" }, { ToUnichar("027F"), "r" }, { ToUnichar("0280"), "R" },
                    { ToUnichar("0281"), "r" }, { ToUnichar("0282"), "s" }, { ToUnichar("0283"), "s" }, { ToUnichar("0284"), "j" }, { ToUnichar("0285"), "s" },
                    { ToUnichar("0286"), "s" }, { ToUnichar("0287"), "y" }, { ToUnichar("0288"), "t" }, { ToUnichar("0289"), "u" }, { ToUnichar("028A"), "u" },
                    { ToUnichar("028B"), "u" }, { ToUnichar("028C"), "v" }, { ToUnichar("028D"), "w" }, { ToUnichar("028E"), "y" }, { ToUnichar("028F"), "Y" },
                    { ToUnichar("0290"), "z" }, { ToUnichar("0291"), "z" }, { ToUnichar("0292"), "z" }, { ToUnichar("0293"), "z" }, { ToUnichar("0294"), "'" },
                    { ToUnichar("0295"), "'" }, { ToUnichar("0296"), "'" }, { ToUnichar("0297"), "C" }, { ToUnichar("0299"), "B" }, { ToUnichar("029A"), "e" },
                    { ToUnichar("029B"), "G" }, { ToUnichar("029C"), "H" }, { ToUnichar("029D"), "j" }, { ToUnichar("029E"), "k" }, { ToUnichar("029F"), "L" },
                    { ToUnichar("02A0"), "q" }, { ToUnichar("02A1"), "'" }, { ToUnichar("02A2"), "'" }, { ToUnichar("02A3"), "dz" }, { ToUnichar("02A4"), "dz" },
                    { ToUnichar("02A5"), "dz" },  { ToUnichar("02A6"), "ts" },   { ToUnichar("02A7"), "ts" },  { ToUnichar("02A8"), string.Empty }, { ToUnichar("02A9"), "fn" },
                    { ToUnichar("02AA"), "ls" },   { ToUnichar("02AB"), "lz" }, { ToUnichar("02AC"), "w" }, { ToUnichar("02AD"), "t" }, { ToUnichar("02AE"), "h" },
                    { ToUnichar("02AF"), "h" }, { ToUnichar("02B0"), "h" }, { ToUnichar("02B1"), "h" }, { ToUnichar("02B2"), "j" }, { ToUnichar("02B3"), "r" },
                    { ToUnichar("02B4"), "r" }, { ToUnichar("02B5"), "r" }, { ToUnichar("02B6"), "R" }, { ToUnichar("02B7"), "w" }, { ToUnichar("02B8"), "y" },
                    { ToUnichar("02E1"), "l" }, { ToUnichar("02E2"), "s" }, { ToUnichar("02E3"), "x" }, { ToUnichar("02E4"), "'" }, { ToUnichar("1D00"), "A" },
                    { ToUnichar("1D01"), "AE" }, { ToUnichar("1D02"), "ae" }, { ToUnichar("1D03"), "B" }, { ToUnichar("1D04"), "C" }, { ToUnichar("1D05"), "D" },
                    { ToUnichar("1D06"), "TH" },    { ToUnichar("1D07"), "E" }, { ToUnichar("1D08"), "e" }, { ToUnichar("1D09"), "i" }, { ToUnichar("1D0A"), "J" },
                    { ToUnichar("1D0B"), "K" }, { ToUnichar("1D0C"), "L" }, { ToUnichar("1D0D"), "M" }, { ToUnichar("1D0E"), "N" }, { ToUnichar("1D0F"), "O" },
                    { ToUnichar("1D10"), "O" }, { ToUnichar("1D11"), "o" }, { ToUnichar("1D12"), "o" }, { ToUnichar("1D13"), "o" }, { ToUnichar("1D14"), "oe" },
                    { ToUnichar("1D15"), "ou" }, { ToUnichar("1D16"), "o" }, { ToUnichar("1D17"), "o" }, { ToUnichar("1D18"), "P" }, { ToUnichar("1D19"), "R" },
                    { ToUnichar("1D1A"), "R" }, { ToUnichar("1D1B"), "T" }, { ToUnichar("1D1C"), "U" }, { ToUnichar("1D1D"), "u" }, { ToUnichar("1D1E"), "u" },
                    { ToUnichar("1D1F"), "m" }, { ToUnichar("1D20"), "V" }, { ToUnichar("1D21"), "W" }, { ToUnichar("1D22"), "Z" }, { ToUnichar("1D23"), "EZH" },
                    { ToUnichar("1D24"), "'" }, { ToUnichar("1D25"), "L" }, { ToUnichar("1D2C"), "A" }, { ToUnichar("1D2D"), "AE" }, { ToUnichar("1D2E"), "B" },
                    { ToUnichar("1D2F"), "B" }, { ToUnichar("1D30"), "D" }, { ToUnichar("1D31"), "E" }, { ToUnichar("1D32"), "E" }, { ToUnichar("1D33"), "G" },
                    { ToUnichar("1D34"), "H" }, { ToUnichar("1D35"), "I" }, { ToUnichar("1D36"), "J" }, { ToUnichar("1D37"), "K" }, { ToUnichar("1D38"), "L" },
                    { ToUnichar("1D39"), "M" }, { ToUnichar("1D3A"), "N" }, { ToUnichar("1D3B"), "N" }, { ToUnichar("1D3C"), "O" }, { ToUnichar("1D3D"), "OU" },
                    { ToUnichar("1D3E"), "P" }, { ToUnichar("1D3F"), "R" }, { ToUnichar("1D40"), "T" }, { ToUnichar("1D41"), "U" }, { ToUnichar("1D42"), "W" },
                    { ToUnichar("1D43"), "a" }, { ToUnichar("1D44"), "a" }, { ToUnichar("1D46"), "ae" }, { ToUnichar("1D47"), "b" }, { ToUnichar("1D48"), "d" },
                    { ToUnichar("1D49"), "e" }, { ToUnichar("1D4A"), "e" },  { ToUnichar("1D4B"), "e" },   { ToUnichar("1D4C"), "e" }, { ToUnichar("1D4D"), "g" },
                    { ToUnichar("1D4E"), "i" }, { ToUnichar("1D4F"), "k" }, { ToUnichar("1D64"), "m" }, { ToUnichar("1D51"), "g" }, { ToUnichar("1D52"), "o" },
                    { ToUnichar("1D53"), "o" }, { ToUnichar("1D54"), "o" }, { ToUnichar("1D55"), "o" }, { ToUnichar("1D56"), "p" }, { ToUnichar("1D57"), "t" },
                    { ToUnichar("1D58"), "u" }, { ToUnichar("1D59"), "u" }, { ToUnichar("1D5A"), "m" }, { ToUnichar("1D5B"), "v" }, { ToUnichar("1D62"), "i" },
                    { ToUnichar("1D63"), "r" }, { ToUnichar("1D64"), "u" }, { ToUnichar("1D65"), "v" }, { ToUnichar("1D6B"), "ue" }, { ToUnichar("1E00"), "A" },
                    { ToUnichar("1E01"), "a" }, { ToUnichar("1E02"), "B" }, { ToUnichar("1E03"), "b" }, { ToUnichar("1E04"), "B" }, { ToUnichar("1E05"), "b" },
                    { ToUnichar("1E06"), "B" }, { ToUnichar("1E07"), "b" }, { ToUnichar("1E08"), "C" }, { ToUnichar("1E09"), "c" }, { ToUnichar("1E0A"), "D" },
                    { ToUnichar("1E0B"), "d" }, { ToUnichar("1E0C"), "D" }, { ToUnichar("1E0D"), "d" }, { ToUnichar("1E0E"), "D" }, { ToUnichar("1E0F"), "d" },
                    { ToUnichar("1E10"), "D" }, { ToUnichar("1E11"), "d" }, { ToUnichar("1E12"), "D" }, { ToUnichar("1E13"), "d" }, { ToUnichar("1E14"), "E" },
                    { ToUnichar("1E15"), "e" }, { ToUnichar("1E16"), "E" }, { ToUnichar("1E17"), "e" }, { ToUnichar("1E18"), "E" }, { ToUnichar("1E19"), "e" },
                    { ToUnichar("1E1A"), "E" }, { ToUnichar("1E1B"), "e" }, { ToUnichar("1E1C"), "E" }, { ToUnichar("1E1D"), "e" }, { ToUnichar("1E1E"), "F" },
                    { ToUnichar("1E1F"), "f" }, { ToUnichar("1E20"), "G" }, { ToUnichar("1E21"), "g" }, { ToUnichar("1E22"), "H" }, { ToUnichar("1E23"), "h" },
                    { ToUnichar("1E24"), "H" }, { ToUnichar("1E25"), "h" }, { ToUnichar("1E26"), "H" }, { ToUnichar("1E27"), "h" }, { ToUnichar("1E28"), "H" },
                    { ToUnichar("1E29"), "h" }, { ToUnichar("1E2A"), "H" }, { ToUnichar("1E2B"), "h" }, { ToUnichar("1E2C"), "I" }, { ToUnichar("1E2D"), "i" },
                    { ToUnichar("1E2E"), "I" }, { ToUnichar("1E2F"), "i" }, { ToUnichar("1E30"), "K" }, { ToUnichar("1E31"), "k" }, { ToUnichar("1E32"), "K" },
                    { ToUnichar("1E33"), "k" }, { ToUnichar("1E34"), "K" }, { ToUnichar("1E35"), "k" }, { ToUnichar("1E36"), "L" }, { ToUnichar("1E37"), "l" },
                    { ToUnichar("1E38"), "L" }, { ToUnichar("1E39"), "l" }, { ToUnichar("1E3A"), "L" }, { ToUnichar("1E3B"), "l" }, { ToUnichar("1E3C"), "L" },
                    { ToUnichar("1E3D"), "l" }, { ToUnichar("1E3E"), "M" }, { ToUnichar("1E3F"), "m" }, { ToUnichar("1E40"), "M" }, { ToUnichar("1E41"), "m" },
                    { ToUnichar("1E42"), "M" }, { ToUnichar("1E43"), "m" }, { ToUnichar("1E44"), "N" }, { ToUnichar("1E45"), "n" }, { ToUnichar("1E46"), "N" },
                    { ToUnichar("1E47"), "n" }, { ToUnichar("1E48"), "N" }, { ToUnichar("1E49"), "n" }, { ToUnichar("1E4A"), "N" }, { ToUnichar("1E4B"), "n" },
                    { ToUnichar("1E4C"), "O" }, { ToUnichar("1E4D"), "o" }, { ToUnichar("1E4E"), "O" }, { ToUnichar("1E4F"), "o" }, { ToUnichar("1E64"), "O" },
                    { ToUnichar("1E51"), "o" }, { ToUnichar("1E52"), "O" }, { ToUnichar("1E53"), "o" }, { ToUnichar("1E54"), "P" }, { ToUnichar("1E55"), "p" },
                    { ToUnichar("1E56"), "P" }, { ToUnichar("1E57"), "p" }, { ToUnichar("1E58"), "R" }, { ToUnichar("1E59"), "r" }, { ToUnichar("1E5A"), "R" },
                    { ToUnichar("1E5B"), "r" }, { ToUnichar("1E5C"), "R" }, { ToUnichar("1E5D"), "r" }, { ToUnichar("1E5E"), "R" }, { ToUnichar("1E5F"), "r" },
                    { ToUnichar("1E60"), "S" }, { ToUnichar("1E61"), "s" }, { ToUnichar("1E62"), "S" }, { ToUnichar("1E63"), "s" }, { ToUnichar("1E64"), "S" },
                    { ToUnichar("1E65"), "s" }, { ToUnichar("1E66"), "S" }, { ToUnichar("1E67"), "s" }, { ToUnichar("1E68"), "S" }, { ToUnichar("1E69"), "s" },
                    { ToUnichar("1E6A"), "T" }, { ToUnichar("1E6B"), "t" }, { ToUnichar("1E6C"), "T" }, { ToUnichar("1E6D"), "t" }, { ToUnichar("1E6E"), "T" },
                    { ToUnichar("1E6F"), "t" }, { ToUnichar("1E70"), "T" }, { ToUnichar("1E71"), "t" }, { ToUnichar("1E72"), "U" }, { ToUnichar("1E73"), "u" },
                    { ToUnichar("1E74"), "U" }, { ToUnichar("1E75"), "u" }, { ToUnichar("1E76"), "U" }, { ToUnichar("1E77"), "u" }, { ToUnichar("1E78"), "U" },
                    { ToUnichar("1E79"), "u" }, { ToUnichar("1E7A"), "U" }, { ToUnichar("1E7B"), "u" }, { ToUnichar("1E7C"), "V" }, { ToUnichar("1E7D"), "v" },
                    { ToUnichar("1E7E"), "V" }, { ToUnichar("1E7F"), "v" }, { ToUnichar("1E80"), "W" }, { ToUnichar("1E81"), "w" }, { ToUnichar("1E82"), "W" },
                    { ToUnichar("1E83"), "w" }, { ToUnichar("1E84"), "W" }, { ToUnichar("1E85"), "w" }, { ToUnichar("1E86"), "W" }, { ToUnichar("1E87"), "w" },
                    { ToUnichar("1E88"), "W" }, { ToUnichar("1E89"), "w" }, { ToUnichar("1E8A"), "X" }, { ToUnichar("1E8B"), "x" }, { ToUnichar("1E8C"), "X" },
                    { ToUnichar("1E8D"), "x" }, { ToUnichar("1E8E"), "Y" }, { ToUnichar("1E8F"), "y" }, { ToUnichar("1E90"), "Z" }, { ToUnichar("1E91"), "z" },
                    { ToUnichar("1E92"), "Z" }, { ToUnichar("1E93"), "z" }, { ToUnichar("1E94"), "Z" }, { ToUnichar("1E95"), "z" }, { ToUnichar("1E96"), "h" },
                    { ToUnichar("1E97"), "t" }, { ToUnichar("1E98"), "w" }, { ToUnichar("1E99"), "y" }, { ToUnichar("1E9A"), "a" }, { ToUnichar("1E9B"), "s" },
                    { ToUnichar("1EA0"), "A" }, { ToUnichar("1EA1"), "a" }, { ToUnichar("1EA2"), "A" }, { ToUnichar("1EA3"), "a" }, { ToUnichar("1EA4"), "A" },
                    { ToUnichar("1EA5"), "a" }, { ToUnichar("1EA6"), "A" }, { ToUnichar("1EA7"), "a" }, { ToUnichar("1EA8"), "A" }, { ToUnichar("1EA9"), "a" },
                    { ToUnichar("1EAA"), "A" }, { ToUnichar("1EAB"), "a" }, { ToUnichar("1EAC"), "A" }, { ToUnichar("1EAD"), "a" }, { ToUnichar("1EAE"), "A" },
                    { ToUnichar("1EAF"), "a" }, { ToUnichar("1EB0"), "A" }, { ToUnichar("1EB1"), "a" }, { ToUnichar("1EB2"), "A" }, { ToUnichar("1EB3"), "a" },
                    { ToUnichar("1EB4"), "A" }, { ToUnichar("1EB5"), "a" }, { ToUnichar("1EB6"), "A" }, { ToUnichar("1EB7"), "a" }, { ToUnichar("1EB8"), "E" },
                    { ToUnichar("1EB9"), "e" }, { ToUnichar("1EBA"), "E" }, { ToUnichar("1EBB"), "e" }, { ToUnichar("1EBC"), "E" }, { ToUnichar("1EBD"), "e" },
                    { ToUnichar("1EBE"), "E" }, { ToUnichar("1EBF"), "e" }, { ToUnichar("1EC0"), "E" }, { ToUnichar("1EC1"), "e" }, { ToUnichar("1EC2"), "E" },
                    { ToUnichar("1EC3"), "e" }, { ToUnichar("1EC4"), "E" }, { ToUnichar("1EC5"), "e" }, { ToUnichar("1EC6"), "E" }, { ToUnichar("1EC7"), "e" },
                    { ToUnichar("1EC8"), "I" }, { ToUnichar("1EC9"), "i" }, { ToUnichar("1ECA"), "I" }, { ToUnichar("1ECB"), "i" }, { ToUnichar("1ECC"), "O" },
                    { ToUnichar("1ECD"), "o" }, { ToUnichar("1ECE"), "O" }, { ToUnichar("1ECF"), "o" }, { ToUnichar("1ED0"), "O" }, { ToUnichar("1ED1"), "o" },
                    { ToUnichar("1ED2"), "O" }, { ToUnichar("1ED3"), "o" }, { ToUnichar("1ED4"), "O" }, { ToUnichar("1ED5"), "o" }, { ToUnichar("1ED6"), "O" },
                    { ToUnichar("1ED7"), "o" }, { ToUnichar("1ED8"), "O" }, { ToUnichar("1ED9"), "o" }, { ToUnichar("1EDA"), "O" }, { ToUnichar("1EDB"), "o" },
                    { ToUnichar("1EDC"), "O" }, { ToUnichar("1EDD"), "o" }, { ToUnichar("1EDE"), "O" }, { ToUnichar("1EDF"), "o" }, { ToUnichar("1EE0"), "O" },
                    { ToUnichar("1EE1"), "o" }, { ToUnichar("1EE2"), "O" }, { ToUnichar("1EE3"), "o" }, { ToUnichar("1EE4"), "U" }, { ToUnichar("1EE5"), "u" },
                    { ToUnichar("1EE6"), "U" }, { ToUnichar("1EE7"), "u" }, { ToUnichar("1EE8"), "U" }, { ToUnichar("1EE9"), "u" }, { ToUnichar("1EEA"), "U" },
                    { ToUnichar("1EEB"), "u" }, { ToUnichar("1EEC"), "U" }, { ToUnichar("1EED"), "u" }, { ToUnichar("1EEE"), "U" }, { ToUnichar("1EEF"), "u" },
                    { ToUnichar("1EF0"), "U" }, { ToUnichar("1EF1"), "u" }, { ToUnichar("1EF2"), "Y" }, { ToUnichar("1EF3"), "y" }, { ToUnichar("1EF4"), "Y" },
                    { ToUnichar("1EF5"), "y" }, { ToUnichar("1EF6"), "Y" }, { ToUnichar("1EF7"), "y" }, { ToUnichar("1EF8"), "Y" }, { ToUnichar("1EF9"), "y" },
                    { ToUnichar("2071"), "i" }, { ToUnichar("207F"), "n" }, { ToUnichar("212A"), "K" }, { ToUnichar("212B"), "A" }, { ToUnichar("212C"), "B" },
                    { ToUnichar("212D"), "C" }, { ToUnichar("212F"), "e" }, { ToUnichar("2130"), "E" }, { ToUnichar("2131"), "F" }, { ToUnichar("2132"), "F" },
                    { ToUnichar("2133"), "M" }, { ToUnichar("2134"), "0" }, { ToUnichar("213A"), "0" }, { ToUnichar("2141"), "G" }, { ToUnichar("2142"), "L" },
                    { ToUnichar("2143"), "L" }, { ToUnichar("2144"), "Y" }, { ToUnichar("2145"), "D" }, { ToUnichar("2146"), "d" }, { ToUnichar("2147"), "e" },
                    { ToUnichar("2148"), "i" }, { ToUnichar("2149"), "j" }, { ToUnichar("FB00"), "ff" }, { ToUnichar("FB01"), "fi" }, { ToUnichar("FB02"), "fl" },
                    { ToUnichar("FB03"), "ffi" }, { ToUnichar("FB04"), "ffl" }, { ToUnichar("FB05"), "st" }, { ToUnichar("FB06"), "st" }, { ToUnichar("FF21"), "A" },
                    { ToUnichar("FF22"), "B" }, { ToUnichar("FF23"), "C" }, { ToUnichar("FF24"), "D" }, { ToUnichar("FF25"), "E" }, { ToUnichar("FF26"), "F" },
                    { ToUnichar("FF27"), "G" }, { ToUnichar("FF28"), "H" }, { ToUnichar("FF29"), "I" }, { ToUnichar("FF2A"), "J" }, { ToUnichar("FF2B"), "K" },
                    { ToUnichar("FF2C"), "L" }, { ToUnichar("FF2D"), "M" }, { ToUnichar("FF2E"), "N" }, { ToUnichar("FF2F"), "O" }, { ToUnichar("FF30"), "P" },
                    { ToUnichar("FF31"), "Q" }, { ToUnichar("FF32"), "R" }, { ToUnichar("FF33"), "S" }, { ToUnichar("FF34"), "T" }, { ToUnichar("FF35"), "U" },
                    { ToUnichar("FF36"), "V" }, { ToUnichar("FF37"), "W" }, { ToUnichar("FF38"), "X" }, { ToUnichar("FF39"), "Y" }, { ToUnichar("FF3A"), "Z" },
                    { ToUnichar("FF41"), "a" }, { ToUnichar("FF42"), "b" }, { ToUnichar("FF43"), "c" }, { ToUnichar("FF44"), "d" }, { ToUnichar("FF45"), "e" },
                    { ToUnichar("FF46"), "f" }, { ToUnichar("FF47"), "g" }, { ToUnichar("FF48"), "h" }, { ToUnichar("FF49"), "i" }, { ToUnichar("FF4A"), "j" },
                    { ToUnichar("FF4B"), "k" }, { ToUnichar("FF4C"), "l" }, { ToUnichar("FF4D"), "m" }, { ToUnichar("FF4E"), "n" }, { ToUnichar("FF4F"), "o" },
                    { ToUnichar("FF64"), "p" }, { ToUnichar("FF51"), "q" }, { ToUnichar("FF52"), "r" }, { ToUnichar("FF53"), "s" }, { ToUnichar("FF54"), "t" },
                    { ToUnichar("FF55"), "u" }, { ToUnichar("FF56"), "v" }, { ToUnichar("FF57"), "w" }, { ToUnichar("FF58"), "x" }, { ToUnichar("FF59"), "y" },
                    { ToUnichar("FF5A"), "z" }, { ToUnichar("0410"), "A" }, { ToUnichar("0411"), "B" }, { ToUnichar("0412"), "V" }, { ToUnichar("0413"), "G" },
                    { ToUnichar("0414"), "D" }, { ToUnichar("0415"), "E" }, { ToUnichar("0401"), "YO" }, { ToUnichar("0416"), "ZH" }, { ToUnichar("0417"), "Z" },
                    { ToUnichar("0418"), "I" }, { ToUnichar("0419"), "J" }, { ToUnichar("041A"), "K" }, { ToUnichar("041B"), "L" }, { ToUnichar("041C"), "M" },
                    { ToUnichar("041D"), "N" }, { ToUnichar("041E"), "O" }, { ToUnichar("041F"), "P" }, { ToUnichar("0420"), "R" }, { ToUnichar("0421"), "S" },
                    { ToUnichar("0422"), "T" }, { ToUnichar("0423"), "U" }, { ToUnichar("0424"), "F" }, { ToUnichar("0425"), "H" }, { ToUnichar("0426"), "C" },
                    { ToUnichar("0427"), "CH" }, { ToUnichar("0428"), "SH" }, { ToUnichar("0429"), "SHH" }, { ToUnichar("042A"), string.Empty }, { ToUnichar("042B"), "Y" },
                    { ToUnichar("042C"), string.Empty }, { ToUnichar("042D"), "E" }, { ToUnichar("042E"), "YU" }, { ToUnichar("042F"), "YA" }, { ToUnichar("0430"), "a" },
                    { ToUnichar("0431"), "b" }, { ToUnichar("0432"), "v" }, { ToUnichar("0433"), "g" }, { ToUnichar("0434"), "d" },  { ToUnichar("0435"), "e" },
                    { ToUnichar("0451"), "yo" }, { ToUnichar("0436"), "zh" }, { ToUnichar("0437"), "z" }, { ToUnichar("0438"), "i" }, { ToUnichar("0439"), "j" },
                    { ToUnichar("043A"), "k" }, { ToUnichar("043B"), "l" }, { ToUnichar("043C"), "m" }, { ToUnichar("043D"), "n" }, { ToUnichar("043E"), "o" },
                    { ToUnichar("043F"), "p" }, { ToUnichar("0440"), "r" }, { ToUnichar("0441"), "s" }, { ToUnichar("0442"), "t" }, { ToUnichar("0443"), "u" },
                    { ToUnichar("0444"), "f" }, { ToUnichar("0445"), "h" }, { ToUnichar("0446"), "c" }, { ToUnichar("0447"), "ch" }, { ToUnichar("0448"), "sh" },
                    { ToUnichar("0449"), "shh" }, { ToUnichar("044A"), string.Empty }, { ToUnichar("044B"), "y" }, { ToUnichar("044C"), string.Empty },  { ToUnichar("044D"), "e" },
                    { ToUnichar("044E"), "yu" }, { ToUnichar("044F"), "ya" }, { ToUnichar("0406"), "I" }, { ToUnichar("0456"), "i" }, { ToUnichar("0407"), "I" },
                    { ToUnichar("0457"), "i" }, { ToUnichar("0404"), "Ie" }, { ToUnichar("0454"), "ie" }, { ToUnichar("0490"), "G" }, { ToUnichar("0491"), "g" },
                    { ToUnichar("040E"), "U" }, { ToUnichar("045E"), "u" },
                };
            }
        }
        #endregion

        #region 接受十六进制字符串并将其转换为Unicode字符

        /// <summary>
        /// 接受十六进制字符串并将其转换为Unicode字符
        /// </summary>
        /// <param name="hexString">用十六进制表示的四位数数字（如00E7）.</param>
        /// <returns>unicode字符，如字符串.</returns>
        protected virtual string ToUnichar(string hexString)
        {
            var b = new byte[2];

            // Take hexaint as text and make a Unicode char number
            b[0] = Convert.ToByte(hexString.Substring(2, 2), 16);
            b[1] = Convert.ToByte(hexString.Substring(0, 2), 16);

            // Get the character the number represents
            var returnChar = Encoding.Unicode.GetString(b);
            return returnChar;
        }
        #endregion

        #endregion
    }
}
