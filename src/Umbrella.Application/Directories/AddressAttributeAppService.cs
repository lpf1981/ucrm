using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Umbrella.Enums;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace Umbrella.Directories
{
    [RemoteService(IsEnabled = false)]
    public class AddressAttributeAppService : ApplicationService, IAddressAttributeAppService
    {
        #region Fields
        private readonly IAddressAttributeRepository _addressAttributeRepository;
        private readonly IAddressAttributeValueRepository _addressAttributeValueRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">地址属性</param>
        /// <param name="addressAttributeValueRepository">地址属性的值</param>
        public AddressAttributeAppService(
            IAddressAttributeRepository addressAttributeRepository,
            IAddressAttributeValueRepository addressAttributeValueRepository)
        {
            _addressAttributeRepository = addressAttributeRepository;
            _addressAttributeValueRepository = addressAttributeValueRepository;
        }

        #endregion

        #region Methods

        #region AddressAttribute

        #region 删除

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid input)
        {
            try
            {
                if (input == Guid.Empty)
                {
                    throw new ArgumentNullException(L[string.Empty]);
                }

                await _addressAttributeRepository.DeleteAsync(input);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        #endregion

        #region  获取所有地址属性

        /// <summary>
        /// 获取所有地址属性
        /// </summary>
        /// <returns>地址属性</returns>
        public async Task<List<AddressAttributeDto>> GetAllAddressAttributesAsync()
        {
            var list = (await _addressAttributeRepository.GetQueryableAsync()).ToList();

            return ObjectMapper.Map<List<AddressAttribute>, List<AddressAttributeDto>>(list);
        }
        #endregion

        #region 获取地址属性

        /// <summary>
        /// 获取地址属性
        /// </summary>
        /// <param name="input">地址属性标识符</param>
        /// <returns>地址属性</returns>
        public async Task<AddressAttributeDto> GetAsync(Guid input)
        {
            if (input == Guid.Empty)
            {
                return null;
            }

            var data = await _addressAttributeRepository.GetAsync(input);

            return ObjectMapper.Map<AddressAttribute, AddressAttributeDto>(data);
        }
        #endregion

        #region 插入地址属性

        /// <summary>
        /// 插入地址属性
        /// </summary>
        /// <param name="input">要添加的地址属性</param>
        /// <returns>返回新增数据</returns>
        public async Task<Guid> CreateAsync(CreateAddressAttributeDto input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }

            var data = ObjectMapper.Map<CreateAddressAttributeDto, AddressAttribute>(input);

            var result = await _addressAttributeRepository.InsertAsync(data);

            return result == null ? Guid.Empty : result.Id;

        }
        #endregion

        #region 更新地址属性

        /// <summary>
        /// 更新地址属性
        /// </summary>
        /// <param name="input">要更新的地址属性</param>
        /// <returns>返回更新后的数据</returns>
        public async Task<bool> UpdateAsync(AddressAttributeDto input)
        {
            try
            {
                if (input == null)
                {
                    throw new ArgumentNullException(L[string.Empty]);
                }
                var data = ObjectMapper.Map<AddressAttributeDto, AddressAttribute>(input);
                await _addressAttributeRepository.UpdateAsync(data);
                return true;
            }
            catch (Exception ex) { }
            return false;
        }
        #endregion

        #region 获取选定的地址属性

        /// <summary>
        /// 获取选定的地址属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>所选地址属性</returns>
        public async Task<IList<AddressAttributeDto>> ParseAddressAttributesAsync(string attributesXml)
        {
           var data =await  _addressAttributeRepository.ParseAddressAttributes(attributesXml);

            return ObjectMapper.Map<List<AddressAttribute>, List<AddressAttributeDto>>(data);
        }
        #endregion

        #region 获取所选地址属性值

        /// <summary>
        /// 获取所选地址属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <param name="addressAttributeId">地址属性标识符</param>
        /// <returns>地址属性值</returns>
        public async Task<List<string>> ParseValuesAsync(string attributesXml, Guid addressAttributeId)
        {
            return await _addressAttributeRepository.ParseValues(attributesXml, addressAttributeId);
        }
        #endregion

        #region 获取用户地址属性

        /// <summary>
        /// 获取用户地址属性
        /// </summary>
        /// <param name="controlId">控件类型ID</param>
        /// <returns>
        /// 返回json类型数据
        /// </returns>
        public virtual async Task<string> ParseCustomAddressAttributesAsync(string attributeValues)
        {
            if (string.IsNullOrEmpty(attributeValues))
                throw new ArgumentNullException("");

            var attributesXml = string.Empty;

            foreach (var attribute in await GetAllAddressAttributesAsync())
            {
                switch (attribute.AttributeControlType)
                {
                    case AttributeControlTypes.DropdownList:
                    case AttributeControlTypes.RadioList:
                        if (!StringValues.IsNullOrEmpty(attributeValues) && int.TryParse(attributeValues, out var value) && value > 0)
                            attributesXml = AddAddressAttribute(attributesXml, attribute, value.ToString());
                        break;

                    case AttributeControlTypes.Checkboxes:
                        foreach (var attributeValue in attributeValues.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            if (int.TryParse(attributeValue, out value) && value > 0)
                                attributesXml = AddAddressAttribute(attributesXml, attribute, value.ToString());
                        }

                        break;

                    case AttributeControlTypes.ReadonlyCheckboxes:
                        //load read-only (already server-side selected) values
                        var addressAttributeValues = await GetAddressAttributeValuesAsync(attribute.Id);
                        foreach (var addressAttributeValue in addressAttributeValues)
                        {
                            if (addressAttributeValue.IsPreSelected)
                                attributesXml = AddAddressAttribute(attributesXml, attribute, addressAttributeValue.Id.ToString());
                        }
                        break;

                    case AttributeControlTypes.TextBox:
                    case AttributeControlTypes.MultilineTextbox:
                        if (!StringValues.IsNullOrEmpty(attributeValues))
                            attributesXml = AddAddressAttribute(attributesXml, attribute, attributeValues.ToString().Trim());
                        break;

                    case AttributeControlTypes.Datepicker:
                    case AttributeControlTypes.ColorSquares:
                    case AttributeControlTypes.ImageSquares:
                    case AttributeControlTypes.FileUpload:
                    default:
                        break;
                }
            }

            return attributesXml;
        }
        #endregion

        #region  添加属性
        /// <summary>
        /// 添加属性
        /// </summary>
        /// <param name="attributesXml">XML格式的属性值</param>
        /// <param name="attribute">处理的对象</param>
        /// <param name="value">值</param>
        /// <returns>返回数据</returns>
        public virtual string AddAddressAttribute(string attributesXml, AddressAttributeDto attribute, string value)
        {
            var result = string.Empty;
            try
            {
                var xmlDoc = new XmlDocument();
                if (string.IsNullOrEmpty(attributesXml))
                {
                    var element1 = xmlDoc.CreateElement("Attributes");
                    xmlDoc.AppendChild(element1);
                }
                else
                {
                    xmlDoc.LoadXml(attributesXml);
                }

                var rootElement = (XmlElement)xmlDoc.SelectSingleNode(@"//Attributes");

                XmlElement attributeElement = null;
                //find existing
                var nodeList1 = xmlDoc.SelectNodes(@"//Attributes/AddressAttribute");
                foreach (XmlNode node1 in nodeList1)
                {
                    if (node1.Attributes?["ID"] == null)
                        continue;

                    var str1 = node1.Attributes["ID"].InnerText.Trim();
                    if (!Guid.TryParse(str1, out var id))
                        continue;

                    if (id != attribute.Id)
                        continue;

                    attributeElement = (XmlElement)node1;
                    break;
                }

                //create new one if not found
                if (attributeElement == null)
                {
                    attributeElement = xmlDoc.CreateElement("AddressAttribute");
                    attributeElement.SetAttribute("ID", attribute.Id.ToString());
                    rootElement.AppendChild(attributeElement);
                }

                var attributeValueElement = xmlDoc.CreateElement("AddressAttributeValue");
                attributeElement.AppendChild(attributeValueElement);

                var attributeValueValueElement = xmlDoc.CreateElement("Value");
                attributeValueValueElement.InnerText = value;
                attributeValueElement.AppendChild(attributeValueValueElement);

                result = xmlDoc.OuterXml;
            }
            catch (Exception exc)
            {
                Debug.Write(exc.ToString());
            }

            return result;
        }
        #endregion

        #region 验证地址属性
        /// <summary>
        /// Validates address attributes
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the warnings
        /// </returns>
        public virtual async Task<List<string>> GetAttributeWarningsAsync(string attributesXml)
        {
            var warnings = new List<string>();

            //ensure it's our attributes
            var attributes1 = await ParseAddressAttributesAsync(attributesXml);

            //validate required address attributes (whether they're chosen/selected/entered)
            var attributes2 = await GetAllAddressAttributesAsync();
            foreach (var a2 in attributes2)
            {
                if (!a2.IsRequired)
                    continue;

                var found = false;
                //selected address attributes
                foreach (var a1 in attributes1)
                {
                    if (a1.Id != a2.Id)
                        continue;

                    var valuesStr =await ParseValuesAsync(attributesXml, a1.Id);

                    found = valuesStr.Any(str1 => !string.IsNullOrEmpty(str1.Trim()));
                }

                if (found)
                    continue;

                //if not found
                var notFoundWarning = string.Format(L["ShoppingCart.SelectAttribute"], L[a2.Name]);

                warnings.Add(notFoundWarning);
            }

            return warnings;
        }
        #endregion

        //#region
        ///// <summary>
        ///// Gets selected address attributes
        ///// </summary>
        ///// <param name="attributesXml">Attributes in XML format</param>
        ///// <returns>
        ///// A task that represents the asynchronous operation
        ///// The task result contains the selected address attributes
        ///// </returns>
        //public virtual async Task<List<AddressAttributeDto>> ParseAddressAttributesAsync(string attributesXml)
        //{
        //    var result = new List<AddressAttributeDto>();
        //    if (string.IsNullOrEmpty(attributesXml))
        //        return result;

        //    var ids = ParseAddressAttributeIds(attributesXml);
        //    foreach (var id in ids)
        //    {
        //        var attribute = await GetAsync(id);
        //        if (attribute != null)
        //            result.Add(attribute);
        //    }

        //    return result;
        //}
        //#endregion

        #endregion

        #region Address Attribute Value

        #region 按地址属性标识符获取地址属性值

        /// <summary>
        /// 按地址属性标识符获取地址属性值
        /// </summary>
        /// <param name="addressAttributeId">地址属性标识符</param>
        /// <returns>地址属性值</returns>
        public async Task<List<AddressAttributeValueDto>> GetAddressAttributeValuesAsync(Guid addressAttributeId)
        {
            var list = await _addressAttributeValueRepository.GetAddressAttributeValues(addressAttributeId);

            return ObjectMapper.Map<List<AddressAttributeValue>, List<AddressAttributeValueDto>>(list);
        }
        #endregion

        #region 获取地址属性值

        /// <summary>
        /// 获取地址属性值
        /// </summary>
        /// <param name="addressAttributeValueId">地址属性值标识符</param>
        /// <returns>地址属性值</returns>
        public async Task<AddressAttributeValueDto> GetAddressAttributeValueByIdAsync(Guid addressAttributeValueId)
        {
            if (addressAttributeValueId == Guid.Empty)
            {
                return null;
            }

            var result = await _addressAttributeValueRepository.GetAsync(addressAttributeValueId);

            return ObjectMapper.Map<AddressAttributeValue, AddressAttributeValueDto>(result);
        }
        #endregion

        #region 插入地址属性值

        /// <summary>
        /// 插入地址属性值
        /// </summary>
        /// <param name="addressAttributeValue">新增的地址属性值</param>
        /// <returns>返回新增的数据ID</returns>
        public async Task<Guid> InsertAddressAttributeValueAsync(CreateAddressAttributeValueDto addressAttributeValue)
        {
            if (addressAttributeValue == null)
            {
                throw new ArgumentNullException(L[string.Empty]);
            }

            var entity = ObjectMapper.Map<CreateAddressAttributeValueDto, AddressAttributeValue>(addressAttributeValue);
            var result = await _addressAttributeValueRepository.InsertAsync(entity);

            return result.Id;
        }
        #endregion

        #region 更新地址属性值

        /// <summary>
        /// 更新地址属性值
        /// </summary>
        /// <param name="addressAttributeValue">地址属性值</param>
        /// <returns>无返回值</returns>
        public async Task<bool> UpdateAddressAttributeValueAsync(AddressAttributeValueDto addressAttributeValue)
        {
            try
            {
                if (addressAttributeValue == null)
                {
                    throw new ArgumentNullException(L[string.Empty]);
                }

                var entity = ObjectMapper.Map<AddressAttributeValueDto, AddressAttributeValue>(addressAttributeValue);

                await _addressAttributeValueRepository.UpdateAsync(entity);
                return true;
            }
            catch (Exception ex) { }
            return false;

        }
        #endregion

        #region 获取地址属性值

        /// <summary>
        /// 获取地址属性值
        /// </summary>
        /// <param name="attributesXml">XML格式的属性</param>
        /// <returns>地址属性值</returns>
        public async Task<List<AddressAttributeValueDto>> ParseAddressAttributeValuesAsync(string attributesXml)
        {
            var data = await _addressAttributeRepository.ParseAddressAttributeValues(attributesXml);

            return ObjectMapper.Map<List<AddressAttributeValue>, List<AddressAttributeValueDto>>(data);
        }
        #endregion



        #endregion

        #endregion

        #region Utilities

        /// <summary>
        /// Gets selected address attribute identifiers
        /// </summary>
        /// <param name="attributesXml">Attributes in XML format</param>
        /// <returns>Selected address attribute identifiers</returns>
        protected virtual IList<Guid> ParseAddressAttributeIds(string attributesXml)
        {
            var ids = new List<Guid>();
            if (string.IsNullOrEmpty(attributesXml))
                return ids;

            try
            {
                var xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(attributesXml);

                foreach (XmlNode node in xmlDoc.SelectNodes(@"//Attributes/AddressAttribute"))
                {
                    if (node.Attributes?["ID"] == null)
                        continue;

                    var str1 = node.Attributes["ID"].InnerText.Trim();
                    if (Guid.TryParse(str1, out var id))
                    {
                        ids.Add(id);
                    }
                }
            }
            catch (Exception exc)
            {
                Debug.Write(exc.ToString());
            }

            return ids;
        }

        #endregion
    }
}
