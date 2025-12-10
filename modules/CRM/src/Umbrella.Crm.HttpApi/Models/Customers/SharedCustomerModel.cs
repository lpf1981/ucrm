using System;
using System.Collections.Generic;
using Umbrella.Crm.Customers;
using Volo.Abp.Identity;

namespace Umbrella.Crm.Models.Customers
{
    public class SharedCustomerModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 客户数据列表
        /// </summary>
        public List<CustomerInfoDto> Customer { get; set; }

        /// <summary>
        /// 用户数据列表
        /// </summary>
        public List<IdentityUser> User { get; set; }
    }
}
