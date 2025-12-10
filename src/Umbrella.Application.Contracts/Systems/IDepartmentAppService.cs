using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public interface IDepartmentAppService : IApplicationService
    {
        /// <summary>
        /// 添加部门信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<Guid> CreateAsync(CreateDepartmentDto input);

        /// <summary>
        /// 更新部门信息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(DepartmentDto input);

        /// <summary>
        /// 删除部门信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取部门信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<DepartmentDto> GetAsync(Guid id);

        /// <summary>
        /// 根据ID列表获取数据
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<DepartmentDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 根据查询条件获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<List<DepartmentDto>> GetListAsync(DepartmentRequestDto input);

        /// <summary>
        /// 获取子部门信息
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<DepartmentDto>> GetChildList(List<Guid> ids);

        /// <summary>
        /// 根据部门负责人获取信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<List<DepartmentDto>> GetDeptListByLeaderUserId(Guid id);

        /// <summary>
        /// 获取子部门ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<List<Guid>> GetChildDeptIdList(Guid id);

    }
}
