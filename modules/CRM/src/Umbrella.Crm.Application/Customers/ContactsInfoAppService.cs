using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Sales;
using Umbrella.Tools;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Customers.Services
{
    /// <summary>
    /// 联系人业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class ContactsInfoAppService : UmbrellaCrmAppService, IContactsInfoAppService
    {
        #region Fields

        /// <summary>
        /// 项目模块
        /// </summary>
        private readonly IContactsInfoRepository _contactsInfoRepository;
        private readonly IOpportunitiesRelationshipAppService _opportunitiesRelationshipAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="contactsInfoRepository">联系人仓储</param>
        public ContactsInfoAppService(
            IContactsInfoRepository contactsInfoRepository,
            IOpportunitiesRelationshipAppService opportunitiesRelationshipAppService)
        {
            _contactsInfoRepository = contactsInfoRepository;
            _opportunitiesRelationshipAppService = opportunitiesRelationshipAppService;
        }
        #endregion

        #region Methods

        #region 按条件查询信息

        /// <summary>
        /// 按条件查询信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<ContactsInfoDto>> GetPagedListAsync(PagedContactsInfoDto input)
        {

            var result = await _contactsInfoRepository.GetPagedListAsync(input.Keyword, input.PhoneNumber, input.CustomerId, input.Mobile, input.Email, input.QQ, input.WeChat, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<ContactsInfo>, List<ContactsInfoDto>>(result.Items);

            return new PagedResultDto<ContactsInfoDto>(result.TotalCount, list);

        }
        #endregion

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        public async Task<Guid> CreateAsync(CreateContactsInfoDto input)
        {
            if (await _contactsInfoRepository.IsExist(input.ContactName, input.MobilePhone))
            {
                throw new UserFriendlyException(string.Empty);
            }

            var data = ObjectMapper.Map<CreateContactsInfoDto, ContactsInfo>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _contactsInfoRepository.InsertAsync(data);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        public async Task<ContactsInfoDto> GetAsync(Guid id)
        {

            var result = await _contactsInfoRepository.GetAsync(id);
            return ObjectMapper.Map<ContactsInfo, ContactsInfoDto>(result);

        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(ContactsInfoDto input)
        {
            var entity = await _contactsInfoRepository.GetAsync(input.Id);
            ObjectMapper.Map(input, entity);
            var result = await _contactsInfoRepository.UpdateAsync(entity);
            return true;
        }
        #endregion

        #region 删除数据

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                await _contactsInfoRepository.DeleteAsync(id);
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #region 转移数据

        /// <summary>
        /// 转移数据
        /// </summary>
        /// <param name="input">转移的数据</param>
        /// <param name="userId">用户ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task TransferContact(ContactTransferDto input, Guid userId)
        {
            // 1 校验联系人是否存在
            var contact = await _contactsInfoRepository.GetAsync(input.ContactId);
            if (contact == null)
            {
                throw new Exception(L[string.Empty]);
            }

            // 2.1 数据权限转移
            OpportunitiesTransferLogDto trans = new OpportunitiesTransferLogDto
            {
                DataType = (int)DataTypes.CRM_CONTACT,
                DataId = input.ContactId,
                ToTransferUserId = input.NewOwnerUserId,
            };
            await _opportunitiesRelationshipAppService.TransferRelationship(trans, userId);

        }
        #endregion

        #region 根据ID获取数据列表

        /// <summary>
        /// 根据ID获取数据列表
        /// </summary>
        /// <param name="ids">ID列表</param>
        /// <returns>返回数据列表</returns>
        public async Task<List<ContactsInfoDto>> GetListAsync(List<Guid> ids)
        {
            var list = await _contactsInfoRepository.GetListAsync(c => ids.Contains(c.Id));
            return ObjectMapper.Map<List<ContactsInfo>, List<ContactsInfoDto>>(list);
        }
        #endregion

        #region 根据客户ID统计数量

        /// <summary>
        /// 根据客户ID统计数量
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public async Task<int> GetCountByCustomerAsync(Guid customerId)
        {
            return await _contactsInfoRepository.CountAsync(c => c.CustomerId == customerId);
        }
        #endregion

        #endregion

    }
}
