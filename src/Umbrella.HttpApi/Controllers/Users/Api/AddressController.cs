using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Directories;
using Umbrella.Models.Users.Admin;
using Umbrella.Users;

namespace Umbrella.Controllers.Users.Api
{
    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("api/users/[controller]/[action]")]
    public class AddressController : UmbrellaController
    {
        #region Fileds
        private readonly IAddressAppService _addressAppService;
        #endregion

        #region Constructor
        public AddressController(
             IAddressAppService addressAppService)
        {
            _addressAppService = addressAppService;
        }
        #endregion

        #region Methods

        #region 创建用户收件地址
        /// <summary>
        /// 创建用户收件地址
        /// </summary>
        /// <param name="input">创建信息</param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("create-async")]
        [Authorize]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateAddressInfoDto input)
        {
            var result = await _addressAppService.CreateAsync(input);
            return Result<Guid>.Success(result);
        }
        #endregion

        #region 更新用户收件地址

        /// <summary>
        /// 更新用户收件地址
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update-async")]
        [Authorize]
        public async Task<Result<bool>> UpdateAsync([FromBody] AddressInfoDto input)
        {
            var result = await _addressAppService.UpdateAsync(CurrentUser.Id, input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 删除用户收件地址

        /// <summary>
        /// 删除用户收件地址
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpDelete]
        [ActionName("delete-async")]
        [Authorize]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            var result = await _addressAppService.DeleteAsync(CurrentUser.Id, id);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 获得用户收件地址

        /// <summary>
        /// 获得用户收件地址
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-async")]
        [Authorize]
        public async Task<Result<AddressResponse>> GetAddress([FromQuery] Guid id)
        {
            var address = await _addressAppService.GetAsync(id);
            AddressResponse response = null;
            if (address.UserId != CurrentUser.Id)
            {
                return Result<AddressResponse>.Error(L[""]);
            }

            response = DataConvert(address);
            return Result<AddressResponse>.Success(response);
        }
        #endregion

        #region 获得默认的用户收件地址

        /// <summary>
        /// 获得默认的用户收件地址
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-default")]
        [Authorize]
        public async Task<Result<AddressResponse>> GetDefaultUserAddress()
        {
            var address = await _addressAppService.GetDefaultAddress(CurrentUser.Id);
            var result = DataConvert(address);

            return Result<AddressResponse>.Success(result);
        }
        #endregion

        #region 获得用户收件地址列表

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-list")]
        public async Task<Result<List<AddressResponse>>> GetAddressList()
        {
            var result = await _addressAppService.GetAddressesByCustomerIdAsync(CurrentUser.Id.Value);
            List<AddressResponse> list = new List<AddressResponse>();
            foreach (var address in result)
            {
                AddressResponse response = DataConvert(address);
                list.Add(response);
            }
            return Result<List<AddressResponse>>.Success(list);
        }
        #endregion

        #endregion

        #region Utility
        private AddressResponse DataConvert(AddressInfoDto address)
        {
            AddressResponse response = new AddressResponse()
            {
                CreateTime = address.CreationTime,
                AreaId = address.CityId.Value,
                DefaultStatus = address.DefaultStatus,
                DetailAddress = string.Format("{0}-{1}-{2}{3}", address.ProvinceName, address.CityName, address.RegionName, address.Address1),
                Id = address.Id,
                Mobile = address.Mobile,
                Name = address.Name,
            };
            return response;
        }
        #endregion
    }
}
