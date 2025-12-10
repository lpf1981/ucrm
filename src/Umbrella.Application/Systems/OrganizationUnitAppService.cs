using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Umbrella.Systems;

//[Authorize(Policy = UmbrellaPermissions.OrganizationUnitManagement.Default)]
[RemoteService(IsEnabled = false)]
public class OrganizationUnitAppService : ApplicationService, IOrganizationUnitAppService
{
    #region Fields
    private readonly OrganizationUnitManager _organizationUnitManager;
    private readonly IdentityUserManager _identityUserManager;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;
    private readonly IRepository<IdentityUserOrganizationUnit> _userOrgRepository;
    private readonly IRepository<OrganizationUnit> _repository;
    #endregion

    #region Constructor
    public OrganizationUnitAppService(
        OrganizationUnitManager OrganizationUnitManager,
        IdentityUserManager identityUserManager,
        IOrganizationUnitRepository organizationUnitRepository,
        IRepository<IdentityUserOrganizationUnit> userOrgRepository,
        IRepository<OrganizationUnit> repository)
    {
        _organizationUnitManager = OrganizationUnitManager;
        _identityUserManager = identityUserManager;
        _organizationUnitRepository = organizationUnitRepository;
        _userOrgRepository = userOrgRepository;
        _repository = repository;
    }
    #endregion

    #region Methods

    #region 获取组织机构树结构

    /// <summary>
    /// 获取组织机构树结构
    /// </summary>
    /// <returns></returns>
    public virtual async Task<List<TreeDto>> GetTreeAsync()
    {
        var organizationUnits = await _organizationUnitRepository.GetListAsync();
        var organizationUnitDtos = ObjectMapper.Map<List<OrganizationUnit>, List<OrganizationUnitDto>>(organizationUnits);
        return ConvertToTree(organizationUnitDtos);
    }
    #endregion

    #region 获取组织机构
    /// <summary>
    /// 获取组织机构
    /// </summary>
    public async Task<OrganizationUnitDto> GetAsync(Guid input)
    {
        var result = await _organizationUnitRepository.GetAsync(input);
        return ObjectMapper.Map<OrganizationUnit, OrganizationUnitDto>(result);
    }
    #endregion

    #region 创建组织机构

    /// <summary>
    /// 创建组织机构
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    //[Authorize(UmbrellaPermissions.OrganizationUnitManagement.Create)]
    public virtual async Task<Guid> CreateAsync(CreateOrganizationUnitDto input)
    {
        if (!input.ParentId.HasValue)
        {
            input.ParentId = Guid.Empty;
        }
        // 校验父部门的有效性
        await ValidateParentDept(null, input.ParentId);
        // 校验部门名的唯一性
        await ValidateDeptNameUnique(null, input.ParentId, input.DisplayName);

        var entity = new OrganizationUnit
        (
            GuidGenerator.Create(),
            input.DisplayName,
            (input.ParentId.HasValue && input.ParentId != Guid.Empty) ? input.ParentId : null,
            CurrentTenant.Id
        );
        entity.SetProperty("LeaderUserId", input.LeaderUserId);
        entity.SetProperty("Status", input.Status);
        entity.SetProperty("Phone", input.Phone);
        entity.SetProperty("Email", input.Email);
        entity.SetProperty("SortIndex", input.SortIndex);
        await _organizationUnitManager.CreateAsync(entity);
        var result = await _organizationUnitRepository.InsertAsync(entity, autoSave: true);
        return result.Id;
    }
    #endregion

    #region 删除组织机构

    /// <summary>
    /// 删除组织机构
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    //[Authorize(UmbrellaPermissions.OrganizationUnitManagement.Delete)]
    public virtual async Task<bool> DeleteAsync(Guid input)
    {
        try
        {
            // 校验是否存在
            await ValidateDeptExists(input);
            // 校验是否有子部门
            if ((await _repository.GetQueryableAsync()).Where(c => c.ParentId == input).Count() > 0)
            {
                throw new Exception("DEPARTMENT_EXITS_CHILDREN");
            }

            await _organizationUnitManager.DeleteAsync(input);
            return true;
        }
        catch
        {
            return false;
        }
    }
    #endregion

    #region 编辑组织机构

    /// <summary>
    /// 编辑组织机构
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    //[Authorize(UmbrellaPermissions.OrganizationUnitManagement.Update)]
    public virtual async Task<bool> UpdateAsync(OrganizationUnitDto input)
    {
        try
        {
            // 校验自己存在
            await ValidateDeptExists(input.Id);
            // 校验父部门的有效性
            await ValidateParentDept(input.Id, input.ParentId);
            // 校验部门名的唯一性
            await ValidateDeptNameUnique(input.Id, input.ParentId, input.DisplayName);


            var entity = await _organizationUnitRepository.FindAsync(input.Id);
            if (entity != null)
            {
                ObjectMapper.Map(input, entity);
                entity.SetProperty("LeaderUserId", input.LeaderUserId);
                entity.SetProperty("Status", input.Status);
                entity.SetProperty("Phone", input.Phone);
                entity.SetProperty("Email", input.Email);
                entity.SetProperty("SortIndex", input.SortIndex);
                await _organizationUnitManager.UpdateAsync(entity);
            }
            return true;
        }
        catch
        {
            return false;
        }

    }
    #endregion

    #region 向组织机构添加角色

    /// <summary>
    /// 向组织机构添加角色
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    //[Authorize(UmbrellaPermissions.OrganizationUnitManagement.Create)]
    public virtual async Task AddRoleToOrganizationUnitAsync(CreateRoleToOrganizationUnitDto input)
    {
        foreach (var roleId in input.RoleId)
        {
            await _organizationUnitManager.AddRoleToOrganizationUnitAsync(roleId, input.OrganizationUnitId);
        }
    }
    #endregion

    #region 向组织机构删除角色

    /// <summary>
    /// 向组织机构删除角色
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    //[Authorize(UmbrellaPermissions.OrganizationUnitManagement.Delete)]
    public virtual async Task RemoveRoleFromOrganizationUnitAsync(RemoveRoleToOrganizationUnitDto input)
    {
        await _organizationUnitManager.RemoveRoleFromOrganizationUnitAsync(input.RoleId, input.OrganizationUnitId);
    }
    #endregion

    #region 向组织机构添加用户

    /// <summary>
    /// 向组织机构添加用户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    //[Authorize(UmbrellaPermissions.OrganizationUnitManagement.Create)]
    public virtual async Task AddUserToOrganizationUnitAsync(CreateUserToOrganizationUnitDto input)
    {
        foreach (var userId in input.UserId)
        {
            await _identityUserManager.AddToOrganizationUnitAsync(userId, input.OrganizationUnitId);
        }
    }
    #endregion

    #region 向组织机构删除用户

    /// <summary>
    /// 向组织机构删除用户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    //[Authorize(UmbrellaPermissions.OrganizationUnitManagement.Delete)]
    public virtual async Task RemoveUserFromOrganizationUnitAsync(RemoveUserToOrganizationUnitDto input)
    {
        await _identityUserManager.RemoveFromOrganizationUnitAsync(input.UserId, input.OrganizationUnitId);
    }
    #endregion

    #region 分页获取组织机构下用户

    /// <summary>
    /// 分页获取组织机构下用户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="BusinessException"></exception>
    public virtual async Task<PagedResultDto<OrganizationUnitUserDto>> GetUsersAsync(PagedOrganizationUnitUserDto input)
    {
        var listResult = new List<OrganizationUnitUserDto>();
        var organizationUnit = await _organizationUnitRepository.FindAsync(input.OrganizationUnitId);
        if (organizationUnit == null) throw new BusinessException("OrganizationUnitNotExist");

        var count = await _organizationUnitRepository.GetMembersCountAsync(organizationUnit, filter: input.Filter);
        if (count > 0)
        {
            var list = await _organizationUnitRepository.GetMembersAsync
            (
                organizationUnit,
                maxResultCount: input.MaxResultCount,
                skipCount: input.SkipCount,
                filter: input.Filter
            );
            listResult = ObjectMapper.Map<List<IdentityUser>, List<OrganizationUnitUserDto>>(list);
        }

        return new PagedResultDto<OrganizationUnitUserDto>(count, listResult);
    }
    #endregion

    #region 获取列表

    /// <summary>
    /// 获取列表
    /// </summary>
    /// <returns></returns>
    public async Task<List<OrganizationUnitDto>> GetListAsync(string name, int? status)
    {
        var query = await _repository.GetQueryableAsync();
        var list = query.WhereIf(!string.IsNullOrEmpty(name), c=>c.DisplayName == name)
                              .WhereIf(status.HasValue,c=> EF.Property<int?>(c, "Status") == status).ToList();
        list.OrderBy(c => c.Id);
        return ObjectMapper.Map<List<OrganizationUnit>, List<OrganizationUnitDto>>(list);
    }
    #endregion

    #region 获取列表

    /// <summary>
    /// 获取列表
    /// </summary>
    /// <returns></returns>
    public async Task<List<OrganizationUnitDto>> GetListAsync(List<Guid> ids)
    {
        if (!ids.Any() || ids.Count == 0)
        {
            return new List<OrganizationUnitDto>();
        }
        var result = await _organizationUnitRepository.GetListAsync(ids);
        return ObjectMapper.Map<List<OrganizationUnit>, List<OrganizationUnitDto>>(result);
    }
    #endregion

    #region 获取列表
    /// <summary>
    /// 获取列表
    /// </summary>
    /// <returns></returns>
    public async Task<Dictionary<Guid, List<string>>>  GetListByUserAsync(List<Guid> userIds)
    {
        if (!userIds.Any() || userIds.Count == 0)
        {
            return null;
        }
        var mappings = await _userOrgRepository.GetListAsync(x => userIds.Contains(x.UserId));

        var orgIds = mappings.Select(x => x.OrganizationUnitId).Distinct().ToList();
        var orgs = await _organizationUnitRepository.GetListAsync(orgIds);

        var orgDict = orgs.ToDictionary(o => o.Id, o => o.DisplayName);

        return mappings
            .GroupBy(m => m.UserId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(m => orgDict[m.OrganizationUnitId]).ToList()
            );
    }
    #endregion

    #region 分页获取组织机构下角色

    /// <summary>
    /// 分页获取组织机构下角色
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="BusinessException"></exception>
    public virtual async Task<PagedResultDto<OrganizationUnitRoleDto>> GetRolesAsync(PagedOrganizationUnitRoleDto input)
    {
        var listResult = new List<OrganizationUnitRoleDto>();
        var organizationUnit = await _organizationUnitRepository.FindAsync(input.OrganizationUnitId);
        if (organizationUnit == null) throw new BusinessException("OrganizationUnitNotExist");

        var count = await _organizationUnitRepository.GetRolesCountAsync(organizationUnit);
        if (count > 0)
        {
            var list = await _organizationUnitRepository.GetRolesAsync(organizationUnit, maxResultCount: input.MaxResultCount, skipCount: input.SkipCount);
            listResult = ObjectMapper.Map<List<IdentityRole>, List<OrganizationUnitRoleDto>>(list);
        }

        return new PagedResultDto<OrganizationUnitRoleDto>(count, listResult);
    }
    #endregion

    #region 获取不在组织机构的用户

    /// <summary>
    /// 获取不在组织机构的用户
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="BusinessException"></exception>
    public virtual async Task<PagedResultDto<OrganizationUnitMapUserDto>> GetUnAddUsersAsync(PagedOrganizationUnitMapUserDto input)
    {
        var listResult = new List<OrganizationUnitMapUserDto>();
        var organizationUnit = await _organizationUnitRepository.FindAsync(input.OrganizationUnitId);
        if (organizationUnit == null) throw new BusinessException("OrganizationUnitNotExist");
        var count = await _organizationUnitRepository.GetUnaddedUsersCountAsync(organizationUnit, input.Filter);
        if (count > 0)
        {
            var users = await _organizationUnitRepository.GetUnaddedUsersAsync
            (
                organizationUnit,
                maxResultCount: input.MaxResultCount,
                skipCount: input.SkipCount,
                filter: input.Filter
            );
            listResult = ObjectMapper.Map<List<IdentityUser>, List<OrganizationUnitMapUserDto>>(users);
        }

        return new PagedResultDto<OrganizationUnitMapUserDto>(count, listResult);
    }
    #endregion

    #region 获取不在组织机构的角色

    /// <summary>
    /// 获取不在组织机构的角色
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="BusinessException"></exception>
    public virtual async Task<PagedResultDto<OrganizationUnitMapRoleDto>> GetUnAddRolessAsync(PagedOrganizationUnitMapRoleDto input)
    {
        var listResult = new List<OrganizationUnitMapRoleDto>();
        var organizationUnit = await _organizationUnitRepository.FindAsync(input.OrganizationUnitId);
        if (organizationUnit == null) throw new BusinessException("OrganizationUnitNotExist");
        var count = await _organizationUnitRepository.GetUnaddedRolesCountAsync(organizationUnit, input.Filter);
        if (count > 0)
        {
            var roles = await _organizationUnitRepository.GetUnaddedRolesAsync
            (
                organizationUnit,
                maxResultCount: input.MaxResultCount,
                skipCount: input.SkipCount,
                filter: input.Filter
            );
            listResult = ObjectMapper.Map<List<IdentityRole>, List<OrganizationUnitMapRoleDto>>(roles);
        }

        return new PagedResultDto<OrganizationUnitMapRoleDto>(count, listResult);
    }
    #endregion

    #region 分页获取数据

    /// <summary>
    /// 分页获取数据
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public Task<PagedResultDto<OrganizationUnitDto>> GetPagedListAsync(PagedOrganizationUnitDto input)
    {
        throw new NotImplementedException();
    }
    #endregion

    #region  校验部门是否有效

    /// <summary>
    /// 验证数据
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public async Task ValidateDeptListAsync(List<Guid> ids)
    {
        if (ids == null || !ids.Any())
        {
            return;
        }

        // 获取部门信息
        Dictionary<Guid, OrganizationUnitDto> deptMap = await GetDeptMap(ids);

        // 校验
        foreach (var id in ids)
        {
            if (!deptMap.TryGetValue(id, out OrganizationUnitDto dept))
            {
                throw new Exception(L["DEPT_NOT_FOUND"]);
            }

            if (dept.Status != (int)CommonStatusTypes.Enable)
            {
                throw new Exception(string.Format(L["DEPT_NOT_ENABLE"], dept.DisplayName));
            }
        }
    }
    #endregion

    #endregion

    #region Utility

    private List<TreeDto> ConvertToTree(
        List<OrganizationUnitDto> list,
        Guid? Id = null)
    {
        var result = new List<TreeDto>();
        var childList = Children(list, Id);
        foreach (var item in childList)
        {
            var tree = new TreeDto
            {
                Key = item.Id,
                Title = item.DisplayName,
                Children = ConvertToTree(list, item.Id)
            };
            result.Add(tree);
        }

        return result;
    }

    private List<OrganizationUnitDto> Children(
        List<OrganizationUnitDto> list,
        Guid? Id)
    {
        var childList = list.Where(x => x.ParentId == Id).ToList();
        return childList;
    }

    #region Utility

    #region 验证数据

    /// <summary>
    /// 验证数据
    /// </summary>
    /// <param name="id"></param>
    /// <param name="parentId"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    private async Task ValidateParentDept(Guid? id, Guid? parentId)
    {
        if (parentId == null || parentId == Guid.Empty)
        {
            return;
        }
        // 1. 不能设置自己为父部门
        if (id.HasValue && id.Value == parentId.Value)
        {
            throw new Exception(L["DEPT_PARENT_ERROR"]);
        }
        // 2. 父部门不存在
        var parentDept = await _organizationUnitRepository.GetAsync(parentId.Value);
        if (parentDept == null)
        {
            throw new Exception(L["DEPT_PARENT_NOT_EXITS"]);
        }
        // 3. 递归校验父部门，如果父部门是自己的子部门，则报错，避免形成环路
        if (id == null)
        { // id 为空，说明新增，不需要考虑环路
            return;
        }
        for (int i = 0; i < 1000; i++) // 设定合理限制，避免死循环
        {
            // 3.1 校验环路
            parentId = parentDept.ParentId;
            if (id.Value == parentId)
            {
                throw new Exception(L["DEPT_PARENT_IS_CHILD"]);
            }

            // 3.2 继续递归下一级父部门
            if (parentId == null || parentId == Guid.Empty)
            {
                break;
            }

            parentDept = await _organizationUnitRepository.GetAsync(parentId.Value);
            if (parentDept == null)
            {
                break;
            }
        }
    }
    #endregion

    #region  验证数据

    /// <summary>
    /// 验证数据
    /// </summary>
    /// <param name="id"></param>
    /// <param name="parentId"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    private async Task ValidateDeptNameUnique(Guid? id, Guid? parentId, string name)
    {
        var _parentId = parentId ?? Guid.Empty;
        var dept = await _repository.FirstOrDefaultAsync(c => c.ParentId == _parentId && c.DisplayName == name);
        if (dept == null)
        {
            return;
        }

        // 如果 id 为空，说明不用比较是否为相同 id 的部门
        if (!id.HasValue)
        {
            throw new Exception(L["DEPT_NAME_DUPLICATE"]);
        }

        if (dept.Id != id.Value)
        {
            throw new Exception(L["DEPT_NAME_DUPLICATE"]);
        }
    }
    #endregion

    #region 判断数据是否存在

    /// <summary>
    /// 判断数据是否存在
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    private async Task ValidateDeptExists(Guid? id)
    {
        if (!id.HasValue)
        {
            return;
        }

        var dept = await _organizationUnitRepository.GetAsync(id.Value);
        if (dept == null)
        {
            throw new Exception(L["DEPT_NOT_FOUND"]);
        }
    }

    #endregion

    #region 获得指定编号的部门

    /// <summary>
    /// 获得指定编号的部门
    /// </summary>
    /// <param name="ids"></param>
    /// <returns></returns>
    private async Task<Dictionary<Guid, OrganizationUnitDto>> GetDeptMap(List<Guid> ids)
    {
        List<OrganizationUnitDto> list = await GetListAsync(ids);
        return list.ToDictionary(dept => dept.Id);
    }
    #endregion

    #endregion

    #endregion
}
