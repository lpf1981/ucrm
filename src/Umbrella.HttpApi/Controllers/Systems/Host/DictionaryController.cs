using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Enums;
using Umbrella.Models.Systems.Host;
using Umbrella.Systems;
using Volo.Abp.Account.Localization;
using Volo.Abp.Application.Dtos;
using System.Linq;

namespace Umbrella.Controllers.Systems.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/systems/[controller]/[action]")]
    public class DictionaryController : UmbrellaController
    {
        #region Fileds
        private readonly IDictionaryDataAppService _dictionaryDataAppService;
        private readonly IDictionaryTypeAppService _dictionaryTypeAppService;
        #endregion

        #region Constructor
        public DictionaryController(IDictionaryDataAppService dictionaryDataAppService, IDictionaryTypeAppService dictionaryTypeAppService)
        {
            LocalizationResource = typeof(AccountResource);

            _dictionaryDataAppService = dictionaryDataAppService;
            _dictionaryTypeAppService = dictionaryTypeAppService;
        }
        #endregion

        #region Methods

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-simple-list")]
        public async Task<Result<List<DictionaryDataDto>>> GetSimpleList(int scopeType)
        {

            var result = await _dictionaryDataAppService.GetListAsync((int)CommonStatusTypes.Enable, false, default);
            return Result<List<DictionaryDataDto>>.Success(result);
        }

        /// <summary>
        /// 分页查询字典项
        /// </summary>
        [HttpGet]
        [ActionName("get-page-list")]
        public async Task<Result<PagedResultDto<DictionaryDataDto>>> GetPagedListAsync([FromQuery] SearchDictionaryDataRequest input)
        {
            //获取数据列表
            PagedDictionaryDataDto page = new PagedDictionaryDataDto()
            {
                MaxResultCount = input.PageSize,
                SkipCount = (input.PageNo - 1) * input.PageSize,
                Label = input.Name,
                DictType = input.DictType,
                Status = input.Status,
                StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
            };
            var result = await _dictionaryDataAppService.GetPagedListAsync(page);
            return Result<PagedResultDto<DictionaryDataDto>>.Success(result);
        }

        #region 获取信息
        /// <summary>
        /// 获取信息
        /// </summary>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<DictionaryDataDto>> GetAsync([FromQuery] Guid id)
        {
            var result = await _dictionaryDataAppService.GetAsync(id);
            return Result<DictionaryDataDto>.Success(result);
        }
        #endregion

        [HttpGet]
        [ActionName("get-all-list")]
        public async Task<Result<List<DictionaryDataDto>>> GetAllListAsync()
        {
            var result = await _dictionaryDataAppService.GetListAsync();
            return Result<List<DictionaryDataDto>>.Success(result);
        }

        /// <summary>
        /// 创建字典
        /// </summary>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateDictionaryDataDto input)
        {
            var result = await _dictionaryDataAppService.CreateAsync(input);
            return Result<Guid>.Success(result);
        }

        /// <summary>
        /// 删除字典
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            var result = await _dictionaryDataAppService.DeleteAsync(id);
            return Result<bool>.Success(result);
        }

        /// <summary>
        /// 更新字典
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] DictionaryDataDto input)
        {
            var result = await _dictionaryDataAppService.UpdateAsync(input);
            return Result<bool>.Success(result);
        }

        ///// <summary>
        ///// 设置字典明细状态
        ///// </summary>
        //[HttpPut]
        //[ActionName("SetStatus")]
        //public async Task SetStatus([FromBody] SetDetailStatusModel input)
        //{
        //    await _dictionaryDataAppService.SetStatus(input.DataDictionaryId, input.DataDictionayDetailId, input.IsEnabled);
        //}


        [HttpGet]
        [ActionName("list-type-simple")]
        public async Task<Result<List<DictionaryTypeVo>>> GetTypeSimpleList()
        {
            var result = await _dictionaryTypeAppService.GetListAsync();
            List<DictionaryTypeVo> list = new List<DictionaryTypeVo>();
            foreach (var m in result)
            {
                list.Add(new DictionaryTypeVo { 
                 Name = m.Name,
                 Type = m.DictType,
                });
            }
            return Result<List<DictionaryTypeVo>>.Success(list);
        }
        /// <summary>
        /// 分页查询字典类型
        /// </summary>
        [HttpGet]
        [ActionName("get-type-list")]
        public async Task<Result<PagedResultDto<DictionaryTypeDto>>> GetPagedTypeListAsync([FromQuery] SearchDictionaryTypeRequest input)
        {
            //获取数据列表
            PagedDictionaryTypeDto page = new PagedDictionaryTypeDto()
            {
                MaxResultCount = input.PageSize,
                SkipCount = (input.PageNo - 1) * input.PageSize,
                DicType = input.Type.ToString(),
                Name = input.Name,
                Sorting = input.Sorting,
                Status = input.Status,
                StartDate = input.CreateTime != null ? input.CreateTime[0] : null,
                EndDate = input.CreateTime != null && input.CreateTime.Count() > 1 ? input.CreateTime[1] : null,
            };
            var result = await _dictionaryTypeAppService.GetPagedListAsync(page);
            return Result<PagedResultDto<DictionaryTypeDto>>.Success(result);
        }

        /// <summary>
        /// 新增字典类型
        /// </summary>
        [HttpPost]
        [ActionName("create-type-async")]
        public async Task<Result<Guid?>> CreateDetailAsync([FromBody] CreateDictionaryTypeDto input)
        {
            var result = await _dictionaryTypeAppService.CreateAsync(input);
            return Result<Guid?>.Success(result);
        }

        /// <summary>
        /// 更新字典类型
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-type-async")]
        public async Task<Result<bool>> UpdateDetailAsync([FromBody] DictionaryTypeDto input)
        {
            var result = await _dictionaryTypeAppService.UpdateAsync(input);
            return Result<bool>.Success(result);
        }

        /// <summary>
        /// 删除字典
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-type-async")]
        public async Task<Result<bool>> DeleteTypeAsync([FromQuery] Guid id)
        {
            var result = await _dictionaryTypeAppService.DeleteAsync(id);
            return Result<bool>.Success(result);
        }

        #region 获取信息
        /// <summary>
        /// 获取信息
        /// </summary>
        [HttpGet]
        [ActionName("get-type-async")]
        public async Task<Result<DictionaryTypeDto>> GetTypeAsync([FromQuery] Guid id)
        {
            var result = await _dictionaryTypeAppService.GetAsync(id);
            return Result<DictionaryTypeDto>.Success(result);
        }
        #endregion

        #endregion
    }
}
