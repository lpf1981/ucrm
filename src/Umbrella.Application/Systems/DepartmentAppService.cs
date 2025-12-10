using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    public class DepartmentAppService : ApplicationService, IDepartmentAppService
    {
        #region Fields
        /// <summary>
        /// </summary>
        private readonly IDepartmentRepository _departmentRepository;
        #endregion

        #region Constructor
        public DepartmentAppService(
            IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }
        #endregion

        #region Methods

        #region

        public async Task<Guid> CreateAsync(CreateDepartmentDto input)
        {
            if (!input.ParentId.HasValue)
            {
                input.ParentId = Guid.Empty;
            }
            // 校验父部门的有效性
            await ValidateParentDept(null, input.ParentId);
            // 校验部门名的唯一性
            await ValidateDeptNameUnique(null, input.ParentId, input.DepartmentName);

            // 插入部门
            var entity = ObjectMapper.Map<CreateDepartmentDto, Department>(input);
            var result = await _departmentRepository.InsertAsync(entity);
            return result.Id;
        }
        #endregion

        #region

        public async Task<bool> UpdateAsync(DepartmentDto input)
        {
            if (!input.ParentId.HasValue)
            {
                input.ParentId = Guid.Empty;
            }
            // 校验自己存在
            await ValidateDeptExists(input.Id);
            // 校验父部门的有效性
            await ValidateParentDept(input.Id, input.ParentId);
            // 校验部门名的唯一性
            await ValidateDeptNameUnique(input.Id, input.ParentId, input.DepartmentName);

            // 更新部门
            var entity = await _departmentRepository.GetAsync(input.Id);
            ObjectMapper.Map<DepartmentDto, Department>(input, entity);
            var result = await _departmentRepository.UpdateAsync(entity);

            return result != null ? result.Id == input.Id ? true : false : false;
        }
        #endregion

        #region 
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 校验是否存在
            await ValidateDeptExists(id);
            // 校验是否有子部门
            if (await _departmentRepository.GetCountByParentId(id) > 0)
            {
                throw new Exception("DEPARTMENT_EXITS_CHILDREN");
            }
            // 删除部门
            await _departmentRepository.DeleteAsync(id);
            return true;
        }
        #endregion

        #region
        public async Task<DepartmentDto> GetAsync(Guid id)
        {
            var entity = await _departmentRepository.GetAsync(id);
            return ObjectMapper.Map<Department, DepartmentDto>(entity);
        }
        #endregion

        #region
        public async Task<List<DepartmentDto>> GetListAsync(List<Guid> ids)
        {
            if (!ids.Any() || ids.Count == 0)
            {
                return new List<DepartmentDto>();
            }
            var result = await _departmentRepository.GetListAsync(ids);
            return ObjectMapper.Map<List<Department>, List<DepartmentDto>>(result);
        }
        #endregion

        #region
        public async Task<List<DepartmentDto>> GetListAsync(DepartmentRequestDto input)
        {
            var list = await _departmentRepository.GetListAsync(input.Name, input.Status);
            list.OrderBy(c => c.SortIndex);
            return ObjectMapper.Map<List<Department>, List<DepartmentDto>>(list);
        }
        #endregion

        #region
        public async Task<List<DepartmentDto>> GetChildList(List<Guid> ids)
        {
            List<DepartmentDto> children = new List<DepartmentDto>();
            // 遍历每一层
            List<Guid> parentIds = ids;
            for (int i = 0; i < 1000; i++)
            {
                // 使用 1000 避免 bug 场景下，存在死循环
                // 查询当前层，所有的子部门
                List<Department> depts = await _departmentRepository.GetListByParentId(parentIds);
                // 1. 如果没有子部门，则结束遍历
                if (depts == null || !depts.Any())
                {
                    break;
                }
                // 2. 如果有子部门，继续遍历
                children.AddRange(ObjectMapper.Map<List<Department>, List<DepartmentDto>>(depts));
                parentIds = depts.Select(d => d.Id).ToList();
            }
            return children;
        }
        #endregion

        #region
        public async Task<List<DepartmentDto>> GetDeptListByLeaderUserId(Guid id)
        {
            var result = await _departmentRepository.GetListByLeaderUserId(id);

            return ObjectMapper.Map<List<Department>, List<DepartmentDto>>(result);
        }
        #endregion

        #region 

        public async Task<List<Guid>> GetChildDeptIdList(Guid id)
        {
            List<DepartmentDto> children = await GetChildList(new List<Guid>() { id });
            return children.Select(d => d.Id).ToList();
        }
        #endregion

        #endregion

        #region Untity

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
            var parentDept = await _departmentRepository.GetAsync(parentId.Value);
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

                parentDept = await _departmentRepository.GetAsync(parentId.Value);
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
            var dept = await _departmentRepository.GetByParentIdAndName(_parentId, name);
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
        public async Task ValidateDeptExists(Guid? id)
        {
            if (!id.HasValue)
            {
                return;
            }

            var dept =await _departmentRepository.GetAsync(id.Value);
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
        private async Task<Dictionary<Guid, DepartmentDto>> GetDeptMap(List<Guid> ids)
        {
            List<DepartmentDto> list = await GetListAsync(ids);
            return list.ToDictionary(dept => dept.Id);
        }
        #endregion

        #region 验证数据

        /// <summary>
        /// 验证数据
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task ValidateDeptList(List<Guid> ids)
        {
            if (ids == null || !ids.Any())
            {
                return;
            }

            // 获取部门信息
            Dictionary<Guid, DepartmentDto> deptMap = await GetDeptMap(ids);

            // 校验
            foreach (var id in ids)
            {
                if (!deptMap.TryGetValue(id, out DepartmentDto dept))
                {
                    throw new Exception(L["DEPT_NOT_FOUND"]);
                }

                if (dept.Status != (int)CommonStatusTypes.Enable)
                {
                    throw new Exception(string.Format(L["DEPT_NOT_ENABLE"], dept.DepartmentName));
                }
            }
        }

        #endregion

        #endregion
    }
}
