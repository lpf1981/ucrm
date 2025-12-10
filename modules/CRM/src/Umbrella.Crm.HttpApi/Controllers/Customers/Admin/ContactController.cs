using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Models.Customers;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Customers.Admin
{
    /// <summary>
    /// 联系人控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class ContactController : UmbrellaCrmController
    {
        #region Fields
        private readonly IContactsInfoAppService _contactsInfoAppService;
        private readonly IContactBusinessAppService _contactBusinessAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="customersService">客户</param>
        public ContactController(IContactsInfoAppService contactsInfoAppService)
        {
            _contactsInfoAppService = contactsInfoAppService;
        }
        #endregion

        #region Methods

        #region 创建联系人

        /// <summary>
        /// 创建联系人
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>数据ID</returns>
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateContactsInfoDto input)
        {
            try
            {
                var result = await _contactsInfoAppService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }
        #endregion

        #region 更新联系人

        /// <summary>
        /// 更新联系人
        /// </summary>
        /// <param name="input">更新的数据</param>
        /// <returns>操作成功返回True,否则False</returns>
        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] ContactsInfoDto input)
        {
            try
            {
                var result = await _contactsInfoAppService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除联系人

        /// <summary>
        /// 删除联系人
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>操作成功返回True,否则False</returns>
        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _contactsInfoAppService.DeleteAsync(id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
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
        public async Task<Result<ContactsInfoDto>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var contact = await _contactsInfoAppService.GetAsync(id);
                return Result<ContactsInfoDto>.Success(contact);
            }
            catch (Exception ex)
            {
                return Result<ContactsInfoDto>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得联系人的精简列表

        /// <summary>
        /// 获得联系人的精简列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get-simple-all-list")]
        public async Task<Result<List<SimpleContactModel>>> GetSimpleContactList()
        {
            try
            {
                PagedContactsInfoDto page = new PagedContactsInfoDto
                {
                    MaxResultCount = 999,
                    SkipCount = 0,
                };
                var list = await _contactsInfoAppService.GetPagedListAsync(page);
                var result = list.Items.Select(c => new SimpleContactModel
                {
                    Id = c.Id,
                    Name = c.ContactName,
                }).ToList();
                return Result<List<SimpleContactModel>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<List<SimpleContactModel>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得联系人分页

        /// <summary>
        /// 获得联系人分页
        /// </summary>
        /// <param name="input">分页参数</param>
        /// <returns>返回分页数据</returns>
        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<ContactsInfoDto>>> GetPagedListAsync([FromQuery] SearchContactsInfoModel input)
        {
            try
            {
                var page = new PagedContactsInfoDto()
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                    Keyword = input.Name,
                };
                var pageResult = await _contactsInfoAppService.GetPagedListAsync(page);
                return Result<PagedResultDto<ContactsInfoDto>>.Success(pageResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ContactsInfoDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得联系人分页，基于指定客户

        /// <summary>
        /// 获得联系人分页，基于指定客户
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        [HttpGet]
        [ActionName("page-by-customer")]
        public async Task<Result<PagedResultDto<ContactsInfoDto>>> GetContactPageByCustomer([FromQuery] SearchContactByCustomerModel input)
        {
            try
            {
                if (input.CustomerId == Guid.Empty)
                {
                    return Result<PagedResultDto<ContactsInfoDto>>.Error(L[""]);
                }

                var page = new PagedContactsInfoDto()
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                    CustomerId = input.CustomerId,
                };
                var pageResult = await _contactsInfoAppService.GetPagedListAsync(page);
                return Result<PagedResultDto<ContactsInfoDto>>.Success(pageResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ContactsInfoDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 获得联系人分页，基于指定商机

        /// <summary>
        /// 获得联系人分页，基于指定商机
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        [HttpGet]
        [ActionName("page-by-business")]
        public async Task<Result<PagedResultDto<ContactsInfoDto>>> GetContactPageByBusiness([FromQuery] SearchContactByBusinessModel input)
        {
            try
            {
                if (input.BusinessId == Guid.Empty)
                {
                    return Result<PagedResultDto<ContactsInfoDto>>.Error(L["商机编号不能为空"]);
                }

                var page = new PagedContactsInfoDto()
                {
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var pageResult = await _contactsInfoAppService.GetPagedListAsync(page);
                return Result<PagedResultDto<ContactsInfoDto>>.Success(pageResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ContactsInfoDto>>.Error(ex.Message);
            }
        }
        #endregion

        #region 联系人转移

        /// <summary>
        /// 联系人转移
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpPut]
        [ActionName("transfer")]
        public async Task<Result<bool>> TransferContact([FromBody] TransferContactModel input)
        {
            try
            {
                await _contactsInfoAppService.TransferContact(input.Contacts, input.UserId);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 创建联系人与商机的关联

        /// <summary>
        /// 创建联系人与商机的关联
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpPost]
        [ActionName("create-business-list")]
        public async Task<Result<bool>> CreateManyAsync([FromBody] ContactBusinessVo input)
        {
            try
            {
                await _contactBusinessAppService.CreateManyAsync(input);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 创建联系人与商机的关联

        /// <summary>
        /// 创建联系人与商机的关联
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpPost]
        [ActionName("create-business-list2")]
        public async Task<Result<bool>> CreateContactBusinessList2([FromBody] ContactBusinessVo2 input)
        {
            try
            {
                await _contactBusinessAppService.CreateManyAsync2(input);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除联系人与联系人的关联

        /// <summary>
        /// 删除联系人与联系人的关联
        /// </summary>
        /// <param name="input">要删除的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpDelete]
        [ActionName("delete-business-list")]
        public async Task<Result<bool>> DeleteContactBusinessList([FromBody] ContactBusinessVo input)
        {
            try
            {
                await _contactBusinessAppService.DeleteBusinessListAsync(input);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #region 删除联系人与联系人的关联

        /// <summary>
        /// 删除联系人与联系人的关联
        /// </summary>
        /// <param name="input">要删除的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpDelete]
        [ActionName("delete-business-list2")]
        public async Task<Result<bool>> DeleteContactBusinessList([FromBody] ContactBusinessVo2 input)
        {
            try
            {
                await _contactBusinessAppService.DeleteContactListAsync(input);
                return Result<bool>.Success(true);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }
        #endregion

        #endregion
    }
}
