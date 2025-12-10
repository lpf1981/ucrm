using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Swashbuckle.AspNetCore.Annotations;
using System;
using System.Threading.Tasks;
using Umbrella.Models.Systems;
using Umbrella.Models.Users.Admin;
using Umbrella.Social;
using Umbrella.Users;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Users.Admin;

[ApiExplorerSettings(GroupName = "Core.Admin")]
[Route("admin/users/[controller]/[action]")]
public class TenantController : UmbrellaController
{
    #region Fileds
    private readonly IVoloTenantAppService _voloTenantAppService;
    #endregion

    #region Constructor
    public TenantController(IVoloTenantAppService voloTenantAppService)
    {
        _voloTenantAppService = voloTenantAppService;
    }
    #endregion

    #region Methods

    [HttpGet]
    [ActionName("getTenantByName")]
    [SwaggerOperation(summary: "通过名称获取租户信息", Tags = new[] { "Tenants" })]
    public async Task<Result<TenantInfoDto>> FindTenantByNameAsync([FromQuery] FindTenantByNameModel input)
    {
        var result = await _voloTenantAppService.FindTenantByNormailizedNameAsync(input.Name);
        return Result<TenantInfoDto>.Success(result);
    }

    [HttpGet]
    [ActionName("by-name")]
    [SwaggerOperation(summary: "通过名称获取租户信息", Tags = new[] { "Tenants" })]
    public async Task<Result<TenantResponse>> GetAsync([FromQuery] string name)
    {
        var tenant = await _voloTenantAppService.FindTenantByNormailizedNameAsync(name);
        if (tenant == null|| !tenant.Success)
        {
            return Result<TenantResponse>.Error($"Tenant not found: {name}");
        }
        var result = new TenantResponse
        {
            TenantId = tenant.Id,
            Name = tenant.Name,
            Success = true
        };
        return Result<TenantResponse>.Success(result);
    }

    [HttpGet]
    [ActionName("getbywebsite")]
    [SwaggerOperation(summary: "通过名称获取租户信息", Tags = new[] { "Tenants" })]
    public async Task<Result<string?>> FindTenantByWebsiteAsync([FromQuery] FindTenantByNameModel input)
    {
        var reslut = await _voloTenantAppService.FindTenantByNormailizedNameAsync(input.Website);

        return Result<string?>.Success("当前租户ID：" + CurrentTenant.Id.ToString());
    }

    [HttpPost]
    [ActionName("getConnectionString")]
    [SwaggerOperation(summary: "获取租户连接字符串", Tags = new[] { "Tenants" })]
    public async Task<Result<string>> GetDefaultConnectionStringAsync([FromBody] Guid input)
    {
        var result = await _voloTenantAppService.GetDefaultConnectionStringAsync(input);

        return Result<string>.Success(result);
    }

    #endregion
}
