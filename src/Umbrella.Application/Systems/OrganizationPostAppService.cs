using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Validation;

namespace Umbrella.Systems
{
    [RemoteService(IsEnabled = false)]
    public class OrganizationPostAppService : ApplicationService, IOrganizationPostAppService
    {
        #region Fields
        /// <summary>
        /// </summary>
        private readonly IOrganizationPostRepository _organizationPostRepository;
        #endregion

        #region Constructor
        public OrganizationPostAppService(
            IOrganizationPostRepository organizationPostRepository)
        {
            _organizationPostRepository = organizationPostRepository;
        }
        #endregion

        #region Methods

        #region 添加部门职位

        /// <summary>
        /// 添加部门职位
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<Guid> CreateAsync(CreateOrganizationPostDto input)
        {
            // 校验正确性
            await ValidatePostForCreateOrUpdate(Guid.Empty, input.PostName, input.PostCode);

            // 插入岗位
            var entity = ObjectMapper.Map<CreateOrganizationPostDto, OrganizationPost>(input);
            var result = await _organizationPostRepository.InsertAsync(entity);
            return result.Id;
        }
        #endregion

        #region 修改部门职位

        /// <summary>
        /// 修改部门职位
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(OrganizationPostDto input)
        {
            // 校验正确性
            await ValidatePostForCreateOrUpdate(input.Id, input.PostName, input.PostCode);

            // 更新岗位
            var entity = await _organizationPostRepository.GetAsync(input.Id);
            ObjectMapper.Map<OrganizationPostDto, OrganizationPost>(input, entity);
            var result = await _organizationPostRepository.UpdateAsync(entity);
            return result != null ? result.Id == input.Id ? true : false : false;
        }
        #endregion

        #region 删除部门职位

        /// <summary>
        /// 删除部门职位
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 校验是否存在
            await ValidatePostExists(id);
            // 删除部门
            try
            {
                await _organizationPostRepository.DeleteAsync(id);
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 获取职位列表

        /// <summary>
        /// 获取职位列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<OrganizationPostDto>> GetListAsync(List<Guid> ids)
        {
            if (!ids.Any() || ids.Count == 0)
            {
                return new List<OrganizationPostDto>();
            }
            var result = await _organizationPostRepository.GetListAsync(c => ids.Contains(c.Id));

            return ObjectMapper.Map<List<OrganizationPost>, List<OrganizationPostDto>>(result);
        }
        #endregion

        #region 根据ID和状态获取职位列表

        /// <summary>
        /// 根据ID和状态获取职位列表
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="statuses"></param>
        /// <returns></returns>
        [DisableValidation]
        public async Task<List<OrganizationPostDto>> GetListByIdAndStateAsync(List<Guid>? ids, List<int>? statuses)
        {
            var result = await _organizationPostRepository.GetListAsync(ids, statuses);

            return ObjectMapper.Map<List<OrganizationPost>, List<OrganizationPostDto>>(result);
        }
        #endregion

        #region 分页获取职位列表

        /// <summary>
        /// 分页获取职位列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<OrganizationPostDto>> GetPagedListAsync(PagedDepartmentPostDto input)
        {
            var result = await _organizationPostRepository.GetPagedListAsync(input.Code, input.Name, input.Status, input.StartDate, input.EndDate,  input.SkipCount, input.MaxResultCount, input.Sorting, false, default);

            var list = ObjectMapper.Map<List<OrganizationPost>, List<OrganizationPostDto>>(result.Items);

            return new PagedResultDto<OrganizationPostDto>(result.TotalCount, list);
        }
        #endregion

        #region 获取职位详情

        /// <summary>
        /// 获取职位详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<OrganizationPostDto> GetAsync(Guid id)
        {
            var result = await _organizationPostRepository.GetAsync(id);
            return ObjectMapper.Map<OrganizationPost, OrganizationPostDto>(result);
        }
        #endregion

        #endregion

        #region Utility

        private async Task ValidatePostForCreateOrUpdate(Guid id, string name, string code)
        {
            // 校验自己存在
            await ValidatePostExists(id);
            // 校验岗位名的唯一性
            await ValidatePostNameUnique(id, name);
            // 校验岗位编码的唯一性
            await ValidatePostCodeUnique(id, code);
        }

        #region 判断数据是否一致

        /// <summary>
        /// 判断数据是否一致
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <exception cref="Exception"></exception>
        private async Task ValidatePostNameUnique(Guid? id, string name)
        {
            var post = await _organizationPostRepository.GetByName(name);
            if (post == null)
            {
                return;
            }
            // 如果 id 为空，说明不用比较是否为相同 id 的岗位
            if (!id.HasValue || id == Guid.Empty)
            {
                throw new Exception(L["POST_NAME_DUPLICATE"]);
            }
            if (post.Id != id)
            {
                throw new Exception(L["POST_NAME_DUPLICATE"]);
            }
        }
        #endregion

        #region 判断数据是否一致

        /// <summary>
        /// 判断数据是否一致
        /// </summary>
        /// <param name="id"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task ValidatePostCodeUnique(Guid? id, string code)
        {
            var post = await _organizationPostRepository.GetByCode(code);
            if (post == null)
            {
                return;
            }
            // 如果 id 为空，说明不用比较是否为相同 id 的岗位
            if (!id.HasValue || id == Guid.Empty)
            {
                throw new Exception(L["POST_CODE_DUPLICATE"]);
            }
            if (post.Id != id)
            {
                throw new Exception(L["POST_CODE_DUPLICATE"]);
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
        private async Task ValidatePostExists(Guid? id)
        {
            if (!id.HasValue || id == Guid.Empty)
            {
                return;
            }
            if (await _organizationPostRepository.FirstOrDefaultAsync(c => c.Id == id) == null)
            {
                throw new Exception(L["POST_NOT_FOUND"]);
            }
        }
        #endregion

        #region 判断数据是否存在

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <exception cref="Exception"></exception>
        public async Task ValidatePostList(List<Guid> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return;
            }
            // 获得岗位信息
            var posts = await _organizationPostRepository.GetListAsync(ids, null);
            var postMap = posts.ToDictionary(c => c.Id);
            // 校验
            foreach (var id in ids)
            {
                if (!postMap.TryGetValue(id, out OrganizationPost post))
                {
                    throw new Exception(L["POST_NOT_FOUND"]);
                }

                if (post.Status != (int)CommonStatusTypes.Enable)
                {
                    throw new Exception(string.Format(L["POST_NOT_ENABLE"], post.PostName));
                }
            }
        }
        #endregion


        #endregion
    }
}
