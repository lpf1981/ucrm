using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Directories
{
    public interface IAddressAttributeValueRepository : IRepository<AddressAttributeValue, Guid>
    {
        /// <summary>
        /// 根据属性ID获取下面的所有值
        /// </summary>
        /// <param name="addressAttributeId">属性ID</param>
        /// <returns>返回值列表</returns>
        Task<List<AddressAttributeValue>> GetAddressAttributeValues(Guid addressAttributeId);
    }
}
