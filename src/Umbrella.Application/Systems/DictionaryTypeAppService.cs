using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    [RemoteService(IsEnabled = false)]
    public class DictionaryTypeAppService : ApplicationService, IDictionaryTypeAppService
    {
        #region Fields
        /// <summary>
        /// </summary>
        private readonly IDictionaryTypeRepository _dictionaryTypeRepository;
        private readonly IDictionaryDataRepository _dictionaryDataRepository;
        #endregion

        #region Constructor
        public DictionaryTypeAppService(
            IDictionaryTypeRepository dictionaryTypeRepository,
            IDictionaryDataRepository dictionaryDataRepository)
        {
            _dictionaryTypeRepository = dictionaryTypeRepository;
            _dictionaryDataRepository = dictionaryDataRepository;
        }
        #endregion

        #region 分页查询字典项明细

        /// <summary>
        /// 分页查询字典项明细
        /// </summary>
        public virtual async Task<PagedResultDto<DictionaryTypeDto>> GetPagedListAsync(
            PagedDictionaryTypeDto input)
        {

            var result = await _dictionaryTypeRepository.GetPagedListAsync(input.Name, input.DicType, input.Status, input.StartDate,input.EndDate, input.SkipCount, input.MaxResultCount,  input.Sorting, false, default);

            return new PagedResultDto<DictionaryTypeDto>(
                result.TotalCount,
                ObjectMapper.Map<List<DictionaryType>, List<DictionaryTypeDto>>(result.Items));
        }
        #endregion

        public async Task<DictionaryTypeDto> GetAsync(Guid id)
        {
            var entity = await _dictionaryTypeRepository.GetAsync(id);
            return ObjectMapper.Map<DictionaryType, DictionaryTypeDto>(entity);
        }

        public async Task<DictionaryTypeDto> GetAsync(string type)
        {
            var entity = await _dictionaryTypeRepository.GetAsync(type);
            return ObjectMapper.Map<DictionaryType, DictionaryTypeDto>(entity);
        }

        #region 新增字典明细
        /// <summary>
        /// 新增字典明细
        /// </summary>
        public async Task<Guid?> CreateAsync(CreateDictionaryTypeDto input)
        {
            // 校验字典类型的名字的唯一性
            // 校验字典类型的类型的唯一性
            if (await _dictionaryTypeRepository.IsExist(null, input.Name,input.DictType) != (int)ExistStatusTypes.NotExists)
            {
                return null;
            }
          
            var entity = ObjectMapper.Map<CreateDictionaryTypeDto, DictionaryType>(input);
            var result = await _dictionaryTypeRepository.InsertAsync(entity);
            return result.Id;
        }
        #endregion

        #region 更新字典明细
        /// <summary>
        /// 更新字典明细
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public virtual async Task<bool> UpdateAsync(DictionaryTypeDto input)
        {
            var entity = await _dictionaryTypeRepository.GetAsync(input.Id);
            ObjectMapper.Map(input,entity);
            var result = await _dictionaryTypeRepository.UpdateAsync(entity);
            return result.Id == input.Id;
        }
        #endregion

        #region 删除字典明细
        /// <summary>
        /// 删除字典明细
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public virtual async Task<bool> DeleteAsync(Guid input)
        {
            try
            {
                await _dictionaryTypeRepository.DeleteAsync(input);
                await _dictionaryDataRepository.DeleteAsync(c => c.DictionaryTypeId == input);
                return true;
            }
            catch {
                return false;
            }
            
        }
        #endregion

        #region 获取全部的数据

        /// <summary>
        /// 获取全部的数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<DictionaryTypeDto>> GetListAsync()
        {
            var result = await _dictionaryTypeRepository.GetListAsync();

            return ObjectMapper.Map<List<DictionaryType>, List<DictionaryTypeDto>>(result);
        }
        #endregion
    }
}
