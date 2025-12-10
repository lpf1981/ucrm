using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Umbrella.Users;
using Volo.Abp;

namespace Umbrella.Controllers.Users.Api
{
    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("api/ai/[controller]/[action]")]
    public class BusinessCardController : UmbrellaController
    {
        #region Fileds
        protected IBusinessCardAppService _businessCardAppService { get; }
        #endregion

        #region Constructor
        public BusinessCardController(
             IBusinessCardAppService businessCardAppService)
        {
            _businessCardAppService = businessCardAppService;
        }
        #endregion

        #region Methods

        #region 添加名片
        /// <summary>
        /// 添加名片
        /// </summary>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateBusinessCardDto input)
        {
            try
            { 
                var result = await _businessCardAppService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }

        }
        #endregion

        #region 更新名片信息
        /// <summary>
        /// 更新名片信息
        /// </summary>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync(BusinessCardDto input)
        {
            var result = await _businessCardAppService.UpdateAsync(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除名片信息
        /// <summary>
        /// 删除名片信息
        /// </summary>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync(Guid input)
        {
           var result= await _businessCardAppService.DeleteAsync(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获取名片信息
        /// <summary>
        /// 获取名片信息
        /// </summary>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<BusinessCardDto>> GetAsync(Guid input)
        {
            var result = await _businessCardAppService.GetAsync(input);
            return Result<BusinessCardDto>.Success(result);
        }
        #endregion

        #endregion
    }
}
