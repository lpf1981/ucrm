using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using Umbrella.Library;

namespace Umbrella.Controllers;

[ApiExplorerSettings(GroupName = "Core.Api")]
[Route("Files/[action]")]
public class FilesController : UmbrellaController
{
    #region fileds
    private readonly IHostingEnvironment _hostingEnvironment;
    private readonly IPictureService _pictureService;
    private readonly IFilesService _filesService;
    private readonly IConfiguration _configuration;
    #endregion

    #region Constructor
    public FilesController(IPictureService pictureService, IFilesService filesService,IHostingEnvironment hostingEnvironment, IConfiguration configuration)
    {
        _pictureService = pictureService;
        _filesService = filesService;
        _hostingEnvironment = hostingEnvironment;
        _configuration = configuration;
    }
    #endregion

    #region Methods

    /// <summary>
    /// 上传图片
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<UploadApiResult> UploadImage(IFormFile file)
    {
        var result = await _pictureService.InsertPictureAsync(file);
        if (result != null)
        {
            string baseUrl = _configuration["App:FileBaseUrl"];
            return new UploadApiResult()
            {
                Code = 0,
                Data = new UploadResponse() { Url = baseUrl+ result.VirtualPath}
            };
        }
        // string webRootPath = Request.Host.Value;
        //result.WebUrl = webRootPath + result.WebUrl;
        return new UploadApiResult()
        {
            Code = 500,
            Message = "Error"
        };
    }

    /// <summary>
    /// 上传文件
    /// </summary>
    /// <param name="file"></param>
    /// <returns></returns>
    [HttpPost]
    [DisableRequestSizeLimit]
    public async Task<UploadApiResult> UploadFiles(IFormFile file)
    {
        var result =await _filesService.InsertFileAsync(file, virtualPath:"files");
        if (result != null)
        {
            return new UploadApiResult() {
                Code = 200,
                Data = new UploadResponse() { Url = result.VirtualPath } 
            };
        }
        return new UploadApiResult()
        {
            Code = 500,
            Message = "Error"
        };
    }

    #endregion
}

