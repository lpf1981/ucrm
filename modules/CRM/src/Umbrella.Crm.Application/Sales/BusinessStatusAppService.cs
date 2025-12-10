using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 商机状态业务类
    /// </summary>
    public class BusinessStatusAppService : UmbrellaCrmAppService, IBusinessStatusAppService
    {
        #region Fields
        private readonly IBusinessStatusRepository _businessStatusRepository;
        private readonly IBusinessStatusTypeRepository _businessStatusTypeRepository;
        private readonly IBusinessRepository _businessRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="AddressAttributeRepository">项目模块</param>
        /// <param name="repository">项目</param>
        public BusinessStatusAppService(IBusinessStatusRepository businessStatusRepository, IBusinessStatusTypeRepository businessStatusTypeRepository, IBusinessRepository businessRepository)
        {
            _businessStatusRepository = businessStatusRepository;
            _businessStatusTypeRepository = businessStatusTypeRepository;
            _businessRepository = businessRepository;
        }
        #endregion

        #region Methods

        #region BusinessStatus

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>数据ID</returns>
        public async Task<Guid> CreateAsync(BusinessStatusModel input)
        {
            // 1.1 检验名称是否存在
            await ValidateBusinessStatusTypeNameUnique(input.TypeName, null);
            // 1.2 设置状态的排序
            int sort = 0;
            foreach (var status in input.Statuses)
            {
                status.SortIndex = sort++;
            }

            // 2.1 插入类型
            var result = await _businessStatusTypeRepository.InsertAsync(new BusinessStatusType
            {
                Name = input.TypeName,
                SortIndex = sort,
                TenantId = CurrentTenant.Id,
                DeptIds = string.Join(',', input.DeptIds),
            });
            // 2.2 插入状态
            var statuses = ObjectMapper.Map<List<BusinessStatusDto>, List<BusinessStatus>>(input.Statuses).Select(s =>
            {
                s.TenantId = CurrentTenant.Id;
                return s;
            }).ToList();

            await _businessStatusRepository.InsertManyAsync(statuses);
            return result.Id;
        }
        #endregion

        #region 更新

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="updateReqVO"></param>
        public async Task<bool> UpdateAsync(BusinessStatusModel input)
        {
            // 1.1 校验存在
            var result = await ValidateBusinessStatusTypeExists(input.TypeId);
            // 1.2 校验名称是否存在
            await ValidateBusinessStatusTypeNameUnique(input.TypeName, input.TypeId);
            // 1.3 设置状态的排序
            int sort = 0;
            foreach (var status in input.Statuses)
            {
                status.SortIndex = sort++;
            }
            // 1.4 已经使用，无法更新
            if (await _businessRepository.GetCountByStatusTypeIdAsync(input.TypeId) > 0)
            {
                throw new Exception("BUSINESS_STATUS_UPDATE_FAIL_USED");
            }

            // 2.1 更新类型

            await _businessStatusTypeRepository.UpdateAsync(result);
            // 2.2 更新状态
            await UpdateBusinessStatus(input.TypeId, input.Statuses);

            return true;
        }
        #endregion

        #region 删除

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 1.1 校验存在
            var data = await _businessStatusRepository.GetAsync(id);
            if (data != null)
            {
                throw new Exception(L[string.Empty]);
            }
            // 1.2 已经使用，无法删除
            if (await _businessRepository.GetCountByStatusAsync(id) > 0)
            {
                throw new Exception(L["BUSINESS_STATUS_DELETE_FAIL_USED"]);
            }

            // 2.2 删除状态
            await _businessStatusRepository.DeleteAsync(id);
            return true;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BusinessStatusDto> GetAsync(Guid id)
        {
            var result = await _businessStatusRepository.GetAsync(id);
            return ObjectMapper.Map<BusinessStatus, BusinessStatusDto>(result);
        }
        #endregion

        #region 查询列表
        /// <summary>
        /// 查询列表
        /// <returns>返回分页列表</returns>
        public async Task<List<BusinessStatusDto>> GetListAsync()
        {
            var result = await _businessStatusRepository.GetListAsync();
            return ObjectMapper.Map<List<BusinessStatus>, List<BusinessStatusDto>>(result);
        }
        #endregion

        #region 查询列表
        /// <summary>
        /// 查询列表
        /// </summary>s
        /// <param name="ids"></param>
        /// <returns>返回分页列表</returns>
        public async Task<List<BusinessStatusDto>> GetListAsync(List<Guid> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return null;
            }
            var result = await _businessStatusRepository.GetListAsync(c => ids.Contains(c.Id));
            return ObjectMapper.Map<List<BusinessStatus>, List<BusinessStatusDto>>(result);
        }
        #endregion

        #region 分页查询列表

        /// <summary>
        /// 分页查询列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<BusinessStatusDto>> GetPagedListAsync(PagedBusinessStatusDto input)
        {
            var result = await _businessStatusRepository.GetPagedListAsync(input.Keyword, input.SkipCount, input.MaxResultCount, input.Sorting, false, default);

            var list = ObjectMapper.Map<List<BusinessStatus>, List<BusinessStatusDto>>(result.Items);

            return new PagedResultDto<BusinessStatusDto>(result.TotalCount, list);
        }
        #endregion

        #region 判断数据是否存在
        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns></returns>
        public async Task<bool> IsExist(Guid id)
        {
            var result = await _businessStatusRepository.AnyAsync(c => c.Id == id);
            return result;
        }
        #endregion

        #region
        public async Task<List<BusinessStatusDto>> GetBusinessStatusListByTypeId(Guid typeId)
        {
            var list = await _businessStatusRepository.GetListByTypeAsync(typeId);
            return ObjectMapper.Map<List<BusinessStatus>, List<BusinessStatusDto>>(list);
        }
        #endregion

        #region
        public async Task<BusinessStatusDto> ValidateBusinessStatus(Guid statusTypeId, Guid statusId)
        {
            var status = await _businessStatusRepository.GetByTypeIdAndId(statusTypeId, statusId);
            if (status == null)
            {
                throw new Exception("BUSINESS_STATUS_NOT_EXISTS");
            }
            return ObjectMapper.Map<BusinessStatus, BusinessStatusDto>(status); ;
        }
        #endregion

        #endregion

        #region BusinessStatusType

        #region
        public async Task<bool> DeleteBusinessStatusType(Guid id)
        {
            // 1.1 校验存在
            ValidateBusinessStatusTypeExists(id);
            // 1.2 已经使用，无法更新
            if (await _businessRepository.GetCountByStatusTypeIdAsync(id) > 0)
            {
                throw new Exception("BUSINESS_STATUS_DELETE_FAIL_USED");
            }

            // 2.1 删除类型
            await _businessStatusTypeRepository.DeleteAsync(id);
            // 2.2 删除状态
            await _businessStatusRepository.DeleteByTypeId(id);

            return true;
        }
        #endregion

        #region
        public async Task<BusinessStatusTypeDto> GetBusinessStatusType(Guid id)
        {
            var result = await _businessStatusTypeRepository.GetAsync(id);
            return ObjectMapper.Map<BusinessStatusType, BusinessStatusTypeDto>(result);
        }
        #endregion

        #region
        public async Task ValidateBusinessStatusType(Guid id)
        {
            ValidateBusinessStatusTypeExists(id);
        }
        #endregion

        #region
        public async Task<List<BusinessStatusTypeDto>> GetBusinessStatusTypeList()
        {
            var list = await _businessStatusTypeRepository.GetListAsync();
            return ObjectMapper.Map<List<BusinessStatusType>, List<BusinessStatusTypeDto>>(list);
        }
        #endregion

        #region
        public async Task<PagedResultDto<BusinessStatusTypeDto>> GetPagedBusinessStatusTypeList(PagedBusinessStatusTypeDto input)
        {
            var result = await _businessStatusTypeRepository.GetPagedListAsync(input.Keyword, input.SkipCount, input.MaxResultCount, input.Sorting, false, default);

            var list = ObjectMapper.Map<List<BusinessStatusType>, List<BusinessStatusTypeDto>>(result.Items);

            return new PagedResultDto<BusinessStatusTypeDto>(result.TotalCount, list);
        }
        #endregion

        #region
        public async Task<List<BusinessStatusTypeDto>> GetBusinessStatusTypeList(List<Guid> ids)
        {
            if (ids.Count == 0)
            {
                return new List<BusinessStatusTypeDto>();
            }
            var list = await _businessStatusTypeRepository.GetListAsync(ids);

            return ObjectMapper.Map<List<BusinessStatusType>, List<BusinessStatusTypeDto>>(list);
        }
        #endregion
        #endregion

        #endregion

        #region Utility

        private async Task<BusinessStatusType> ValidateBusinessStatusTypeExists(Guid id)
        {
            var result = await _businessStatusTypeRepository.GetAsync(id);
            if (result == null)
            {
                throw new Exception("BUSINESS_STATUS_TYPE_NOT_EXISTS");
            }
            return result;
        }

        private async Task UpdateBusinessStatus(Guid typeId, List<BusinessStatusDto> newList)
        {
            var oldList = await _businessStatusRepository.GetListByTypeAsync(typeId);
            var oldMap = oldList.ToDictionary(x => x.Id);
            var newMap = newList.Where(x => x.Id != Guid.Empty).ToDictionary(x => x.Id);

            var toInsert = newList
                .Where(x => x.Id == Guid.Empty || !oldMap.ContainsKey(x.Id))
                .Select(x =>
                {
                    var entity = ObjectMapper.Map<BusinessStatusDto, BusinessStatus>(x);
                    entity.TypeId = typeId;
                    return entity;
                }).ToList();

            var toUpdate = newList
                .Where(x => x.Id != Guid.Empty && oldMap.ContainsKey(x.Id))
                .Where(x => !Equals(x, ObjectMapper.Map<BusinessStatus, BusinessStatusDto>(oldMap[x.Id]))) // 自定义比较逻辑
                .Select(x =>
                {
                    var entity = ObjectMapper.Map<BusinessStatusDto, BusinessStatus>(x);
                    entity.TypeId = typeId;
                    return entity;
                }).ToList();

            var toDelete = oldList
                .Where(o => !newMap.ContainsKey(o.Id))
                .ToList();

            // 批量执行
            if (toInsert.Any())
            {
                await _businessStatusRepository.InsertManyAsync(toInsert);
            }

            if (toUpdate.Any())
            {
                await _businessStatusRepository.UpdateManyAsync(toUpdate);
            }

            if (toDelete.Any())
            {
                await _businessStatusRepository.DeleteManyAsync(toDelete);
            }
        }

        private async Task ValidateBusinessStatusTypeNameUnique(string name, Guid? id)
        {
            var statusType = await _businessStatusTypeRepository.FirstOrDefaultAsync(c => c.Name == name);
            if (statusType == null || statusType.Id == id)
            {
                return;
            }
            throw new Exception("BUSINESS_STATUS_TYPE_NAME_EXISTS");
        }
        #endregion
    }
}
