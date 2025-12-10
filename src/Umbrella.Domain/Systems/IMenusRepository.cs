using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Systems
{
    public interface IMenusRepository : IRepository<Menus, Guid>
    {

        /// <summary>
        /// 查询子菜单数量
        /// </summary>
        /// <param name="parentId"></param>
        /// <returns></returns>
        Task<int> SelectCountByParentId(Guid parentId);

        /// <summary>
        /// 校验父菜单是否合法
        /// </summary>
        /// <param name="parentId">父菜单编号</param>
        /// <param name="childId">当前菜单编号</param>
        /// <returns>1. 不能设置自己为父菜单  2. 父菜单不存在 3. 父菜单必须是 {@link MenuTypes} 菜单类型</returns>
        Task<int> ValidateParentRoot(Guid? parentId, Guid? childId);

        /// <summary>
        /// 校验菜单是否合法
        /// </summary>
        /// <param name="parentId">父菜单编号</param>
        /// <param name="name">名称</param>
        /// <param name="id">当前菜单编号</param>
        /// <returns>1. 已经存在数据 2. ID不能为空</returns>
        Task<int> Validate(Guid? parentId, string name, Guid? id, int type);

        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> IsExist(Guid id);

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        Task<List<Menus>> GetListAsync(string? name, int? menuType, int? scopeType, int? status);

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<Menus>> GetListAsync(List<Guid> ids, MenuTypes? type, MenuScopeTypes? scopeType);

        /// <summary>
        /// 获取数据列表
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        Task<List<Menus>> GetListAsync(MenuTypes? type, MenuScopeTypes? scopeType);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="name"></param>
        /// <param name="menuType"></param>
        /// <param name="menuScopeType"></param>
        /// <param name="Sorting"></param>
        /// <param name="maxResultCount"></param>
        /// <param name="skipCount"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<UmbrellaPagedResult<Menus>> GetPagedListAsync(string name, int? menuType, int? menuScopeType, int? status, string Sorting, int maxResultCount = 10, int skipCount = 0, bool includeDetails = false, CancellationToken cancellationToken = default);

    }
}
