using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Finances;

namespace Umbrella.Crm.HttpApi.Customers.Admin
{
    /// <summary>
    /// 合同控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class ContractController : UmbrellaCrmController
    {
        #region Fields
        private readonly ICustomersAppService _customersService;
        private readonly IContractAppService _contractService;
        private readonly IContactBusinessAppService _contactBusinessAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="customersService">客户</param>
        public ContractController(ICustomersAppService customersService, IContractAppService contractService)
        {
            _customersService = customersService;
            _contractService = contractService;
        }
        #endregion

        #region Methods

        #region 创建合同

        /// <summary>
        /// 创建合同
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>数据ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Guid> CreateAsync([FromBody] CreateContractDto input)
        {
            return await _contractService.CreateAsync(input);
        }
        #endregion

        #region 更新合同

        /// <summary>
        /// 更新合同
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns>操作成功返回true,否则false</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<bool> UpdateAsync([FromBody] ContractDto input)
        {
            return await _contractService.UpdateAsync(input);
        }
        #endregion

        #region 删除合同

        /// <summary>
        /// 删除合同
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>操作成功返回true,否则false</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<bool> DeleteAsync([FromBody] Guid id)
        {
            return await _contractService.DeleteAsync(id);
        }
        #endregion

        #region 获得联系人

        /// <summary>
        /// 获得联系人
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回结果</returns>
        [HttpGet]
        [ActionName("get-async")]
        public async Task<ContractDto> GetAsync([FromBody] Guid id)
        {
            var contact = await _contractService.GetAsync(id);
            return contact;
        }
        #endregion
        #endregion
    }
}
