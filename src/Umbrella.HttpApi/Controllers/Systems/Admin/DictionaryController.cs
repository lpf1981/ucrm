using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Systems.Admin;
using Umbrella.Systems;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Controllers.Systems.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/systems/[controller]/[action]")]
    public class DictionaryController : UmbrellaController
    {
        #region Fileds
        protected IDictionaryDataAppService _dictionarydataService { get; }
        #endregion

        #region Constructor
        public DictionaryController(
             IDictionaryDataAppService dictionarydataService)
        {
            _dictionarydataService = dictionarydataService;
        }
        #endregion

        #region Methods

        #region 获取信息
        /// <summary>
        /// 获取信息
        /// </summary>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<DictionaryDataDto>> GetAsync(Guid id)
        {
            var result = await _dictionarydataService.GetAsync(id);
            return Result<DictionaryDataDto>.Success(result);
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-simple-list")]
        public async Task<Result<List<DictionaryDataDto>>> GetSimpleList()
        {
            var result = await _dictionarydataService.GetListAsync((int)CommonStatusTypes.Enable, false, default);
            return Result<List<DictionaryDataDto>>.Success(result);
        }

        #region 分页查询
        /// <summary>
        /// 分页查询
        /// </summary>
        [HttpGet]
        [ActionName("get-page-list")]
        public async Task<Result<PagedResultDto<DictionaryDataDto>>> GetPagedListAsync([FromQuery] PagedDataDictionaryModel input)
        {
            PagedDictionaryDataDto paged = new PagedDictionaryDataDto();
            paged.MaxResultCount = input.PageSize;
            paged.SkipCount = (input.PageNo - 1) * input.PageSize;
            var list = await _dictionarydataService.GetPagedListAsync(paged);
            return Result<PagedResultDto<DictionaryDataDto>>.Success(list);
        }
        #endregion

        #region 获得全部字典数据列表
        /// <summary>
        /// 获得全部字典数据列表
        /// </summary>
        [HttpGet]
        [ActionName("get-list-async")]
        public async Task<Result<List<DictionaryDataDto>>> GetListAsync()
        {
            var list = await _dictionarydataService.GetListAsync();
            return Result<List<DictionaryDataDto>>.Success(list);
        }
        #endregion

        #endregion
    }
}

