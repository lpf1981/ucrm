using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    //[Authorize(UmbrellaPermissions.DataDictionaryManagement.Default)]
    [RemoteService(IsEnabled = false)]
    public class DictionaryDataAppService : ApplicationService, IDictionaryDataAppService
    {
        #region Fields
        /// <summary>
        /// </summary>
        private readonly IDictionaryDataRepository _dataDictionaryRepository;
        private readonly IDictionaryTypeRepository _dictionaryTypeRepository;
        #endregion

        #region Constructor
        public DictionaryDataAppService(
            IDictionaryDataRepository dataDictionaryRepository,
            IDictionaryTypeRepository dictionaryTypeRepository)
        {
            _dataDictionaryRepository = dataDictionaryRepository;
            _dictionaryTypeRepository = dictionaryTypeRepository;
        }
        #endregion

        #region Methods

        #region 分页查询字典项
        /// <summary>
        /// 分页查询字典项
        /// </summary>
        public virtual async Task<PagedResultDto<DictionaryDataDto>> GetPagedListAsync(PagedDictionaryDataDto input)
        {
            var result = new PagedResultDto<DictionaryDataDto>();

            var entities = await _dataDictionaryRepository.GetPagedListAsync(input.Label, input.DictType, input.Status, input.SkipCount, input.MaxResultCount,
                 input.Sorting, false);

            result.TotalCount = entities.TotalCount;
            if (result.TotalCount <= 0) return result;
            result.Items = ObjectMapper.Map<List<DictionaryData>, List<DictionaryDataDto>>(entities.Items);

            return result;
        }
        #endregion

        #region 获取列表

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="status"></param>
        /// <param name="includeDetails"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<List<DictionaryDataDto>> GetListAsync(int? status, bool includeDetails = false, CancellationToken cancellationToken = default)
        {
            var result = await _dataDictionaryRepository.GetListAsync(status, false, default);

            return ObjectMapper.Map<List<DictionaryData>, List<DictionaryDataDto>>(result);
        }
        #endregion

        #region 获取全部的字典项

        /// <summary>
        /// 获取全部的字典项
        /// </summary>
        /// <returns></returns>
        public async Task<List<DictionaryDataDto>> GetListAsync()
        {
            var list = await _dataDictionaryRepository.GetListAsync();

            return ObjectMapper.Map<List<DictionaryData>, List<DictionaryDataDto>>(list);
        }
        #endregion

        #region 创建字典数据
        /// <summary>
        /// 创建字典数据
        /// </summary>
        public virtual async Task<Guid> CreateAsync(CreateDictionaryDataDto input)
        {
            if (string.IsNullOrEmpty(input.DictType))
            {
                throw new UserFriendlyException("");
            }
            var type = await _dictionaryTypeRepository.GetAsync(input.DictType);
            if (type == null)
            {
                throw new UserFriendlyException("");
            }
            input.DictionaryTypeId = type.Id;
            var entity = ObjectMapper.Map<CreateDictionaryDataDto, DictionaryData>(input);
            var result = await _dataDictionaryRepository.InsertAsync(entity);
            return result.Id;
        }
        #endregion

        #region 删除字典
        /// <summary>
        /// 删除字典
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public virtual async Task<bool> DeleteAsync(Guid input)
        {
            try
            {
                await _dataDictionaryRepository.DeleteAsync(input);
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #region 更新字典
        /// <summary>
        /// 更新字典
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public virtual async Task<bool> UpdateAsync(DictionaryDataDto input)
        {
            try
            {
                var entity = await _dataDictionaryRepository.GetAsync(input.Id);
                ObjectMapper.Map<DictionaryDataDto, DictionaryData>(input, entity);
                var result = await _dataDictionaryRepository.UpdateAsync(entity);
                return result != null ? result.Id == input.Id ? true : false : false;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #region  获取字典详情

        /// <summary>
        /// 获取字典详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual async Task<DictionaryDataDto> GetAsync(Guid id)
        {
            var entity = await _dataDictionaryRepository.GetAsync(id);
            return ObjectMapper.Map<DictionaryData, DictionaryDataDto>(entity);
        }
        #endregion

        #region 获取统计数量

        /// <summary>
        /// 获取统计数量
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public virtual async Task<long> GetCountAsync(string keyword)
        {
            return await _dataDictionaryRepository.GetPagingCountAsync(keyword, default);
        }
        #endregion

        #endregion
    }
}
