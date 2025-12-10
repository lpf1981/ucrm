using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Directories;
using Umbrella.Models.Users.Admin;

namespace Umbrella.Controllers.Users.Admin
{
    [ApiExplorerSettings(GroupName = "Core.Admin")]
    [Route("admin/users/[controller]/[action]")]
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

        #region 获得用户收件地址列表
        /// <summary>
        /// 获得用户收件地址列表
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-list-async")]
        public async Task<Result<List<AddressResponse>>> GetListAsync([FromQuery] Guid userId)
        {
            var result = await _addressAppService.GetAddressesByCustomerIdAsync(userId);
            List<AddressResponse> list = new List<AddressResponse>();
            foreach (var address in result)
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
                list.Add(response);
            }
            return Result<List<AddressResponse>>.Success(list);
        }
        #endregion

        #endregion
    }
}
