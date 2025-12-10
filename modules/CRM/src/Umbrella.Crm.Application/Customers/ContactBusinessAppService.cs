using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Sales;
using Volo.Abp;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 联系人和商机关联业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class ContactBusinessAppService : UmbrellaCrmAppService, IContactBusinessAppService
    {
        #region Fields
        private readonly IContactsInfoRepository _contactsInfoRepository;
        private readonly IBusinessAppService _businessAppService;
        private readonly IContactBusinessRepository _contactBusinessRepository;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="contactsInfoRepository">联系人仓储</param>
        public ContactBusinessAppService(
            IContactsInfoRepository contactsInfoRepository,
            IBusinessAppService businessAppService,
            IContactBusinessRepository contactBusinessRepository)
        {
            _contactsInfoRepository = contactsInfoRepository;
            _businessAppService = businessAppService;
            _contactBusinessRepository = contactBusinessRepository;
        }
        #endregion

        #region Methods

        #region 创建数据

        /// <summary>
        /// 创建数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<Guid> CreateAsync(CreateContactBusinessDto input)
        {
            var data = ObjectMapper.Map<CreateContactBusinessDto, ContactBusiness>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _contactBusinessRepository.InsertAsync(data);
            return result.Id;
        }
        #endregion

        #region 批量插入

        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task CreateManyAsync(ContactBusinessVo input)
        {
            var contact = await _contactsInfoRepository.GetAsync(input.ContactId);
            if (contact == null)
            {
                throw new Exception(L["CONTACT_NOT_EXISTS"]);
            }

            // 遍历处理，考虑到一般数量不会太多，代码处理简单
            List<ContactBusiness> saveList = new List<ContactBusiness>();

            input.BusinessIds.ForEach(async businessId =>
            {
                var business = await _businessAppService.GetAsync(businessId);
                if (business == null)
                {
                    throw new Exception(L["BUSINESS_NOT_EXISTS"]);
                }

                // 关联判重
                if (await _contactBusinessRepository.GetAsync(input.ContactId, businessId) != null)
                {
                    return;
                }

                saveList.Add(new ContactBusiness()
                {
                    ContactId = input.ContactId,
                    BusinessId = businessId,
                    TenantId = CurrentTenant.Id.Value,
                });
            });

            // 批量插入
            if (saveList != null && saveList.Count > 0)
            {
                await _contactBusinessRepository.InsertManyAsync(saveList);
            }
        }
        #endregion

        #region 批量插入

        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task CreateManyAsync2(ContactBusinessVo2 input)
        {
            var business = _businessAppService.GetAsync(input.BusinessId);
            if (business == null)
            {
                throw new Exception(L["BUSINESS_NOT_EXISTS"]);
            }

            // 遍历处理，考虑到一般数量不会太多，代码处理简单
            List<ContactBusiness> saveList = new List<ContactBusiness>();
            input.ContactIds.ForEach(async contactId =>
            {
                var contact = await _contactsInfoRepository.GetAsync(contactId);
                if (contact == null)
                {
                    throw new Exception(L["CONTACT_NOT_EXISTS"]);
                }

                // 关联判重
                if (await _contactBusinessRepository.GetAsync(contactId, input.BusinessId) != null)
                {
                    return;
                }
                saveList.Add(new ContactBusiness()
                {
                    ContactId = contactId,
                    BusinessId = input.BusinessId,
                    TenantId = CurrentTenant.Id.Value,
                });
            });

            // 批量插入
            if (saveList != null && saveList.Count > 0)
            {
                await _contactBusinessRepository.InsertManyAsync(saveList);
            }
        }
        #endregion

        #region 批量删除

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task DeleteBusinessListAsync(ContactBusinessVo input)
        {
            var toDelete = await _contactBusinessRepository.GetListAsync(c => c.ContactId == input.ContactId && input.BusinessIds.Contains(c.BusinessId));

            // 直接删除
            if (toDelete.Any())
            {
                await _contactBusinessRepository.DeleteManyAsync(toDelete);
            }
        }
        #endregion

        #region 批量删除

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task DeleteContactListAsync(ContactBusinessVo2 input)
        {
            var toDelete = await _contactBusinessRepository.GetListAsync(c => c.BusinessId == input.BusinessId && input.ContactIds.Contains(c.ContactId));

            // 直接删除
            if (toDelete.Any())
            {
                await _contactBusinessRepository.DeleteManyAsync(toDelete);
            }
        }
        #endregion

        #region 删除指定合同下的关联

        /// <summary>
        /// 删除指定合同下的关联
        /// </summary>
        /// <param name="contactId"></param>
        /// <returns></returns>
        public async Task DeleteByContactAsync(Guid contactId)
        {
            var toDelete = await _contactBusinessRepository.GetListAsync(c => c.ContactId == contactId);

            // 直接删除
            if (toDelete.Any())
            {
                await _contactBusinessRepository.DeleteManyAsync(toDelete);
            }
        }
        #endregion

        #region 获取合同下的列表

        /// <summary>
        /// 获取合同下的列表
        /// </summary>
        /// <param name="contactId"></param>
        /// <returns></returns>
        public async Task<List<ContactBusinessDto>> GetListByContactAsync(Guid contactId)
        {
            var list = await _contactBusinessRepository.GetListAsync(c => c.ContactId == contactId);
            return ObjectMapper.Map<List<ContactBusiness>, List<ContactBusinessDto>>(list);

        }
        #endregion

        #region 获取机会关联的列表

        /// <summary>
        /// 获取机会关联的列表
        /// </summary>
        /// <param name="businessId"></param>
        /// <returns></returns>
        public async Task<List<ContactBusinessDto>> GetListByBusinessAsync(Guid businessId)
        {
            var list = await _contactBusinessRepository.GetListAsync(c => c.BusinessId == businessId);
            return ObjectMapper.Map<List<ContactBusiness>, List<ContactBusinessDto>>(list);

        }
        #endregion

        #endregion
    }
}
