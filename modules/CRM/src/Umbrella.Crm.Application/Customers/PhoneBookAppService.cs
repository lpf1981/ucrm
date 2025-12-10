using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Customers;
using Volo.Abp;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Application.Customers
{
    /// <summary>
    /// 电话薄业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class PhoneBookAppService : UmbrellaCrmAppService, IPhoneBookAppService
    {
        #region Fields

        /// <summary>
        /// 电话薄仓储
        /// </summary>
        private readonly IPhoneBookRepository _phoneBookRepository;

        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dailyLogsRepository">工作日志</param>
        public PhoneBookAppService(
            IPhoneBookRepository phoneBookRepository)
        {
            _phoneBookRepository = phoneBookRepository;
        }
        #endregion

        #region Methods

        #region 按条件查询信息

        /// <summary>
        /// 按条件查询信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        public async Task<PagedResultDto<PhoneBookDto>> GetPagedListAsync(PagedPhoneBookDto input)
        {

            var result = await _phoneBookRepository.GetPagedListAsync(input.Keyword, input.PhoneNumber, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            // 分页
            var list = ObjectMapper.Map<List<PhoneBook>, List<PhoneBookDto>>(result.Items);

            return new PagedResultDto<PhoneBookDto>(result.TotalCount, list);
        }
        #endregion

        #region 添加数据

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        public async Task<Guid> CreateAsync(CreatePhoneBookDto input)
        {
            var data = ObjectMapper.Map<CreatePhoneBookDto, PhoneBook>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _phoneBookRepository.InsertAsync(data);

            return result == null ? Guid.Empty : result.Id;
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        public async Task<PhoneBookDto> GetAsync(Guid id)
        {
            var result = await _phoneBookRepository.GetAsync(id);
            return ObjectMapper.Map<PhoneBook, PhoneBookDto>(result);
        }
        #endregion

        #region 更新数据

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(PhoneBookDto input)
        {
            var entity = ObjectMapper.Map<PhoneBookDto, PhoneBook>(input);
            var result = await _phoneBookRepository.UpdateAsync(entity);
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
                await _phoneBookRepository.DeleteAsync(id);
                return true;
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #endregion
    }
}
