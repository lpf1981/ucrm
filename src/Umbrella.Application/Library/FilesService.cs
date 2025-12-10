using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Settings;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Library
{
    [RemoteService(IsEnabled = false)]
    public class FilesService : CrudAppService<Files, FilesDto, Guid, PagedFilesDto,
        CreateFilesDto, FilesDto>, IFilesService
    {
        #region Fields

        private readonly DownloadService _downloadService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IDefaultFileProvider _fileProvider;
        private readonly IRepository<FilesBinary, Guid> _filesBinaryRepository;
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
        /// <param name="filesBinaryRepository">图片二进制</param>
        /// <param name="settingService">设置</param>
        /// <param name="repository">图片</param>
        public FilesService(
            DownloadService downloadService,
            IHttpContextAccessor httpContextAccessor,
            IDefaultFileProvider fileProvider,
            IRepository<FilesBinary, Guid> filesBinaryRepository,
            LibrarySettingService settingService,
            IRepository<Files, Guid> repository)
            : base(repository)
        {
            _downloadService = downloadService;
            _httpContextAccessor = httpContextAccessor;
            _fileProvider = fileProvider;
            _settingService = settingService;
            _filesBinaryRepository = filesBinaryRepository;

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

        #region 获取图片本地路径/URL方法

        /// <summary>
        /// 获取图片信息
        /// </summary>
        /// <param name="input">图片ID</param>
        /// <returns>返回图片信息</returns>
        public override async Task<FilesDto> GetAsync(Guid input)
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
                string lastPart = "";
                switch (mimeType)
                {
                    case "audio/mpeg":
                        lastPart = "mp3";
                        break;
                    case "video/mp4":
                        lastPart = "mp4";
                        break;
                    case "video/mpeg":
                        lastPart = "mpeg";
                        break;
                    case "audio/wav":
                        lastPart = "wav";
                        break;
                    case "audio/mp4a-latm":
                        lastPart = "m4a";
                        break;
                    case "video/webm":
                        lastPart = "webm";
                        break;
                    case "text/plain":
                        lastPart = "txt";
                        break;
                    default:
                        var parts = mimeType.Split('/');
                        lastPart = parts[parts.Length - 1];
                        break;
                }

                return lastPart;
            });
        }
        #endregion


        #region 根据文件存储设置获取加载的文件二进制文件

        /// <summary>
        /// 根据文件存储设置获取加载的文件二进制文件
        /// </summary>
        /// <param name="file">图片</param>
        /// <returns>图片二进制流</returns>
        public async Task<byte[]> LoadFilesBinaryAsync(FilesDto files)
        {
            return await LoadFilesBinary(files, StoreInDb);
        }
        #endregion

        #region 根据图片存储设置获取加载的图片二进制文件

        /// <summary>
        /// 根据图片存储设置获取加载的图片二进制文件
        /// </summary>
        /// <param name="file">图片</param>
        /// <returns>图片二进制流</returns>
        public async Task<byte[]> LoadFilesBinaryAsync(Guid filesId)
        {
            var file = await GetAsync(filesId);
            return await LoadFilesBinary(file, StoreInDb);
        }
        #endregion

        #region 获取图片URL

        /// <summary>
        /// 获取图片URL
        /// </summary>
        /// <param name="fileId">图片标识符</param>
        /// <param name="targetSize">目标图片大小（最长边）</param>
        /// <param name="showDefaultfile">指示是否显示默认图片的值</param>
        /// <param name="storeLocation">存储位置URL；null用于自动确定当前存储位置</param>
        /// <param name="defaultfileType">默认图片类型</param>
        /// <returns>图片URL</returns>
        public async Task<string> GetFileUrlAsync(Guid fileId)
        {
            var file = await GetFileByIdAsync(fileId);
            return file.VirtualPath;
        }
        #endregion

        #endregion

        #region CRUD methods

        #region 得到文件信息

        /// <summary>
        /// 得到文件信息
        /// </summary>
        /// <param name="fileId">文件ID</param>
        /// <returns>返回文件信息</returns>
        public async Task<FilesDto> GetFileByIdAsync(Guid fileId)
        {
            if (fileId == Guid.Empty)
            {
                return null;
            }

            return await base.GetAsync(fileId);
        }
        #endregion

        #region 删除文件

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="fileId">文件ID</param>
        /// <returns>无返回值</returns>
        public async Task DeleteFileAsync(Guid fileId)
        {
            var pic = await GetAsync(fileId);
            await DeleteFileAsync(pic);
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="file">要删除的文件</param>
        /// <returns>无返回值</returns>
        public async Task DeleteFileAsync(FilesDto file)
        {
            if (file == null)
            {
                throw new ArgumentNullException("");
            }

            // 从文件系统中删除数据
            if (!StoreInDb)
            {
                await DeleteFileOnFileSystem(file);
            }
            // 从数据库里删除
            await DeleteByIdAsync(file.Id);
        }
        #endregion

        #region 获取文件分页

        /// <summary>
        /// 获取文件分页
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<FilesDto>> GetFilesAsync(PagedFilesDto input)
        {
            var query = await Repository.GetQueryableAsync();

            if (!string.IsNullOrEmpty(input.VirtualPath))
            {
                query = input.VirtualPath.EndsWith('/') ? query.Where(p => p.VirtualPath.StartsWith(input.VirtualPath) || p.VirtualPath == input.VirtualPath.TrimEnd('/')) : query.Where(p => p.VirtualPath == input.VirtualPath);
            }

            var total = query.Count();

            query = query.OrderByDescending(p => p.Id);

            var unsortedlist = query.ToList();

            IList<FilesDto> list = ObjectMapper.Map<List<Files>, List<FilesDto>>(unsortedlist);

            // 分页
            return new PagedResultDto<FilesDto>(total, list as IReadOnlyList<FilesDto>);
        }
        #endregion

        #region 获取一组文件

        /// <summary>
        /// 获取一组文件
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<List<FilesDto>> GetFilesAsync(List<Guid> input)
        {
            var query = (await Repository.GetQueryableAsync()).Where(c => input.Contains(c.Id)).ToList();

            List<FilesDto> list = ObjectMapper.Map<List<Files>, List<FilesDto>>(query);

            return list;
        }
        #endregion

        #region 插入文件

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
        public async Task<FilesDto> InsertFileAsync(
            byte[] fileBinary,
            string mimeType,
            string seoFilename,
            string altAttribute = null,
            string titleAttribute = null,
            string virtualPath = null,
            bool isNew = true)
        {
            try
            {
                mimeType = mimeType ?? string.Empty;
                mimeType = EnsureMaximumLength(mimeType, 20);

                seoFilename = EnsureMaximumLength(seoFilename, 128);

                long timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                var lastPart = await GetFileExtensionFromMimeTypeAsync(mimeType);
                var fileName = $"{timestamp}_0.{lastPart}";
                if (!StoreInDb)
                {
                    virtualPath = await SaveFileInDisk(fileName, fileBinary);
                    //result.VirtualPath = virtualPath + "/" + filename;
                    //await Repository.UpdateAsync(result);
                }
                var file = new CreateFilesDto
                {
                    MimeType = mimeType,
                    SeoFilename = seoFilename,
                    AltAttribute = altAttribute,
                    TitleAttribute = titleAttribute,
                    IsNew = isNew,
                    StoreInDb = StoreInDb,
                    TenantId = CurrentTenant.Id,
                    FileSize = fileBinary.Length,
                    OriginalName = fileName,
                    VirtualPath= virtualPath
                };
                var result = await base.CreateAsync(file);
                //await UnitOfWorkManager.Current.SaveChangesAsync();
                //var entity = ObjectMapper.Map<Files, FilesDto>(result);
                if (StoreInDb)
                {
                    await UpdateFileBinary(result, StoreInDb ? fileBinary : Array.Empty<byte>());
                }

                return result;
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region 插入文件

        /// <summary>
        /// 插入文件
        /// </summary>
        /// <param name="formFile">提交的文件内容</param>
        /// <param name="defaultFileName">默认文件名</param>
        /// <param name="virtualPath">虚拟路径</param>
        /// <returns>文件实体</returns>
        public async Task<FilesDto> InsertFileAsync(IFormFile formFile, string defaultFileName = "", string virtualPath = "")
        {
            var ext = new List<string> { ".wav", ".mp3", ".mp4", ".jpg", ".jpe", ".jfif", ".pjpeg", ".pjp", ".png", ".tiff", ".tif", ".mpeg", ".mpga", ".m4a", ".webm", ".txt",".jsonl" } as IReadOnlyCollection<string>;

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

            if (ext.All(ext => !ext.Equals(fileExtension, StringComparison.CurrentCultureIgnoreCase)))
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

            virtualPath = _fileProvider.GetVirtualPath(virtualPath);
            var bits = _downloadService.GetDownloadBits(formFile);
            var filename = _fileProvider.GetFileNameWithoutExtension(fileName);
            var file = await InsertFileAsync(bits, contentType, filename, null, null, virtualPath);

            if (string.IsNullOrEmpty(virtualPath))
            {
                return file;
            }

            return file;
        }
        #endregion

        #region 更新文件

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
        public async Task<FilesDto> UpdateFileAsync(
            Guid fileId,
            byte[] fileBinary,
            string mimeType,
            string seoFilename,
            string altAttribute = null,
            string titleAttribute = null,
            bool isNew = true)
        {
            mimeType = EnsureMaximumLength(mimeType, 20);

            seoFilename = EnsureMaximumLength(seoFilename, 128);

            var file = await GetFileByIdAsync(fileId);
            if (file == null)
            {
                return null;
            }

            file.MimeType = mimeType;
            file.SeoFilename = seoFilename;
            file.AltAttribute = altAttribute;
            file.TitleAttribute = titleAttribute;
            file.IsNew = isNew;

            await UpdateAsync(fileId, file);
            await UpdateFileBinary(file, StoreInDb ? fileBinary : Array.Empty<byte>());

            if (!StoreInDb)
            {
                await SaveFileInDisk(file.OriginalName, fileBinary);
            }

            return file;
        }
        #endregion

        #region 更新文件

        /// <summary>
        /// 更新文件
        /// </summary>
        /// <param name="file">要更新的文件</param>
        /// <returns>文件</returns>
        public async Task<FilesDto> UpdateFileAsync(FilesDto file)
        {
            if (file == null)
            {
                return null;
            }

            var seoFilename = EnsureMaximumLength(file.SeoFilename, 128);

            file.SeoFilename = seoFilename;

            await UpdateAsync(file.Id, file);
            var pircturBinary = await GetFilesBinaryByFileIdAsync(file.Id);
            await UpdateFileBinary(file, StoreInDb ? pircturBinary.BinaryData : Array.Empty<byte>());

            if (!StoreInDb)
            {
                await SaveFileInDisk(file.OriginalName, pircturBinary.BinaryData);
            }

            return file;
        }
        #endregion

        #region 按文件标识符获取文件二进制

        /// <summary>
        /// 按文件标识符获取文件二进制
        /// </summary>
        /// <param name="fileId">文件Id</param>
        /// <returns>文件二进制流</returns>
        public async Task<FilesBinaryDto> GetFilesBinaryByFileIdAsync(Guid fileId)
        {
            var result = (await _filesBinaryRepository.GetQueryableAsync()).FirstOrDefault(pb => pb.FileId == fileId);

            return ObjectMapper.Map<FilesBinary, FilesBinaryDto>(result);
        }
        #endregion

        //#region 更新图片的SEO文件名

        ///// <summary>
        ///// 更新图片的SEO文件名
        ///// </summary>
        ///// <param name="fileId">图片标识符</param>
        ///// <param name="seoFilename">SEO文件名</param>
        ///// <returns>图片</returns>
        //public async Task<FilesDto> SetSeoFilenameAsync(Guid fileId, string seoFilename)
        //{
        //    var file = await GetFileByIdAsync(fileId);
        //    if (file == null)
        //    {
        //        return null;
        //    }

        //    // 如果已更改，请更新
        //    if (seoFilename != file.SeoFilename)
        //    {
        //        var picbinary = await LoadFilesBinaryAsync(file);

        //        // 更新图片
        //        file = await UpdateFilesAsync(file.Id, picbinary, file.MimeType, seoFilename, file.AltAttribute, file.TitleAttribute, true, false);
        //    }

        //    return file;
        //}
        //#endregion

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

        #region 从磁盘加载文件

        /// <summary>
        /// 从磁盘加载文件
        /// </summary>
        /// <param name="pictureId">文件ID</param>
        /// <param name="mimeType">MIME类型</param>
        /// <returns>文件二进制流</returns>
        protected async Task<byte[]> LoadFileFromDisk(string fileName)
        {
            var filePath = GetFileLocalPath(fileName);

            return _fileProvider.ReadAllBytes(filePath.Item1);
        }
        #endregion

        #region 在系统中保存文件

        /// <summary>
        /// 在系统中保存文件
        /// </summary>
        /// <param name="fileId">文件ID</param>
        /// <param name="fileBinary">文件二进制流</param>
        /// <param name="mimeType">MIME类型</param>
        /// <returns>无返回值</returns>
        protected async Task<string> SaveFileInDisk(string fileName, byte[] fileBinary)
        {
            var path = GetFileLocalPath(fileName);
            _fileProvider.WriteAllBytes(path.Item1, fileBinary);
            return path.Item2;
        }
        #endregion

        #region 删除文件系统中的文件

        /// <summary>
        /// 删除文件系统中的文件
        /// </summary>
        /// <param name="file">文件信息</param>
        /// <returns>无返回值</returns>
        protected async Task DeleteFileOnFileSystem(FilesDto file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            var filePath = GetFileLocalPath(file.OriginalName);
            _fileProvider.DeleteFile(filePath.Item1);
        }
        #endregion

        #region 更新文件二进制数据

        /// <summary>
        /// 更新文件二进制数据
        /// </summary>
        /// <param name="file">文件对象</param>
        /// <param name="binaryData">文件二进制数据</param>
        /// <returns>文件二进制流</returns>
        protected async Task<FilesBinaryDto> UpdateFileBinary(FilesDto file, byte[] binaryData)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            var fileBinary = await GetFilesBinaryByFileIdAsync(file.Id);

            var isNew = fileBinary == null;

            var entity = ObjectMapper.Map<FilesBinaryDto, FilesBinary>(fileBinary);
            if (isNew && (binaryData == null || binaryData.Length == 0))
            {
                return null;
            }

            if (isNew)
            {
                entity = new FilesBinary
                {
                    FileId = file.Id,
                };
            }

            entity.BinaryData = binaryData;

            if (isNew)
            {
                await _filesBinaryRepository.InsertAsync(entity);
            }
            else
            {
                await _filesBinaryRepository.UpdateAsync(entity);
            }

            return ObjectMapper.Map<FilesBinary, FilesBinaryDto>(entity);
        }
        #endregion

        #region 获取文件本地路径。当文件存储在文件系统（不在数据库中）上时使用

        /// <summary>
        /// 获取文件本地路径。当文件存储在文件系统（不在数据库中）上时使用
        /// </summary>
        /// <param name="fileName">文件名</param>
        /// <returns>本地文件路径</returns>
        protected virtual (string,string) GetFileLocalPath(string fileName)
        {
            var _path = "files/" + DateTime.Now.ToShortDateString();
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), _path);
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }
            string url = uploadPath.Replace(Directory.GetCurrentDirectory(),"").Replace("\\","/")+"/"+ fileName;
            return (_fileProvider.GetAbsolutePath(_path, fileName), url);
        }
        #endregion

        #region 根据文件存储设置获取加载的文件二进制文件

        /// <summary>
        /// 根据文件存储设置获取加载的文件二进制文件
        /// </summary>
        /// <param name="file">文件名</param>
        /// <param name="fromDb">从数据库加载；否则，从文件系统加载</param>
        /// <returns>文件二进制流</returns>
        protected async Task<byte[]> LoadFilesBinary(FilesDto file, bool fromDb)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            var pic_binary = await GetFilesBinaryByFileIdAsync(file.Id);
            var result = fromDb
                ? pic_binary?.BinaryData ?? Array.Empty<byte>()
                : await LoadFileFromDisk(file.OriginalName);

            return result;
        }
        #endregion

        #endregion
    }
}
