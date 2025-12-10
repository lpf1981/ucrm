using System;
using System.Threading.Tasks;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.DependencyInjection;
using Volo.Abp.PermissionManagement;

namespace Umbrella
{
    public class RepairHostAdminPermissions : ITransientDependency
    {
        private readonly IPermissionDefinitionManager _permissionDefinitionManager;
        private readonly IPermissionGrantRepository _permissionGrantRepository;

        public RepairHostAdminPermissions(
            IPermissionDefinitionManager permissionDefinitionManager,
            IPermissionGrantRepository permissionGrantRepository)
        {
            _permissionDefinitionManager = permissionDefinitionManager;
            _permissionGrantRepository = permissionGrantRepository;
        }

        public async Task RepairAsync()
        {
            var permissions = await _permissionDefinitionManager.GetPermissionsAsync();

            foreach (var p in permissions)
            {
                await _permissionGrantRepository.InsertAsync(new PermissionGrant(
                    Guid.NewGuid(),
                    p.Name,
                    "R",          // Provider = Role
                    "admin"       // Host Admin 角色
                ));
            }
        }
    }

}
