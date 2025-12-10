using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Directories
{
    public interface IAddressAttributeRepository : IRepository<AddressAttribute, Guid>
    {

        #region  获取所有地址属性

        /// <summary>
        /// 获取所有地址属性
        /// </summary>
        /// <returns>地址属性</returns>
        Task<List<AddressAttribute>> GetAllAddressAttributes();
        #endregion

        #region 获取选定的地址属性

        /// <summary>
        /// 获取选定的地址属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>所选地址属性</returns>
        Task<List<AddressAttribute>> ParseAddressAttributes(string attributesXml);
        #endregion

        #region 获取地址属性值

        /// <summary>
        /// 获取地址属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>地址属性值</returns>
        Task<List<AddressAttributeValue>> ParseAddressAttributeValues(string attributesXml);
        #endregion

        #region 获取所选地址属性值

        /// <summary>
        /// 获取所选地址属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <param name="addressAttributeId">地址属性标识符</param>
        /// <returns>地址属性值</returns>
        Task<List<string>> ParseValues(string attributesXml, Guid addressAttributeId);
        #endregion
    }
}
