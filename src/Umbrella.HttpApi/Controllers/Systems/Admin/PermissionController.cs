using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Threading.Tasks;
using Umbrella.Systems;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Systems.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/systems/[controller]/[action]")]
    public class PermissionController : UmbrellaController
    {
        #region Fileds
        private readonly IRolePermissionAppService _rolePermissionAppService;
        #endregion

        #region Constructor
        public PermissionController(IRolePermissionAppService rolePermissionAppService)
        {
            _rolePermissionAppService = rolePermissionAppService;
        }
        #endregion

        #region Methods

        [HttpPost]
        [ActionName("get-tree")]
        [SwaggerOperation(summary: "获取角色权限", Tags = new[] { "Permissions" })]
        public async Task<Result<PermissionDto>> GetPermissionAsync(GetPermissionDto input)
        {
            var result = await _rolePermissionAppService.GetPermissionAsync(input);

            return Result<PermissionDto>.Success(result);
        }

        [HttpPost]
        [ActionName("update-async")]
        [SwaggerOperation(summary: "更新角色", Tags = new[] { "Permissions" })]
        public async Task<Result<bool>> UpdatePermissionAsync(UpdateRolePermissionsDto input)
        {
            await _rolePermissionAppService.UpdatePermissionAsync(input);

            return Result<bool>.Success(true);
        }

        [HttpGet]
        [ActionName("get-unread-count")]
        public async Task<Result<int>> GetUnreadNotifyMessageCount()
        {
            return Result<int>.Success(100);
        }
        #endregion
    }
}
