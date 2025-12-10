using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Systems
{
    [RemoteService(IsEnabled = false)]
    public class TemplatePageAppService : ApplicationService, ITemplatePageAppService
    {
        #region Fields
        private readonly ITemplatePageRepository _templatePageRepository;
        #endregion

        #region Constructors

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="groupBuyingProductRepository">团购商品</param>
        public TemplatePageAppService(ITemplatePageRepository templatePageRepository)
        {
            _templatePageRepository = templatePageRepository;
        }
        #endregion

        #region Methods

        #region 创建装修页面

        /// <summary>
        /// 创建装修页面
        /// </summary>
        /// <param name="input">创建信息</param>
        /// <returns>编号</returns>
        public async Task<Guid> CreateAsync(CreateTemplatePageDto input)
        {
            // 校验名称唯一
            await ValidateNameUnique(null, input.TemplateId, input.PageName);

            // 插入
            var data = ObjectMapper.Map<CreateTemplatePageDto, TemplatePage>(input);
            data.Property = "{}";
            var page = await _templatePageRepository.InsertAsync(data);
            return page.Id;
        }
        #endregion

        #region 更新装修页面

        /// <summary>
        /// 更新装修页面
        /// </summary>
        /// <param name="input">更新信息</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> UpdateAsync(TemplatePageDto input)
        {
            // 校验存在
            await ValidateDiyPageExists(input.Id);

            // 校验名称唯一
            await ValidateNameUnique(input.Id, input.TemplateId, input.PageName);

            // 更新
            var data = ObjectMapper.Map<TemplatePageDto, TemplatePage>(input);
            var page = await _templatePageRepository.UpdateAsync(data);
            return page != null;
        }
        #endregion

        #region 删除装修页面

        /// <summary>
        /// 删除装修页面
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 校验存在
            await ValidateDiyPageExists(id);

            // 删除
            await _templatePageRepository.DeleteAsync(id);
            return true;
        }
        #endregion

        #region 获得装修页面

        /// <summary>
        /// 获得装修页面
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>装修页面</returns>
        public async Task<TemplatePageDto> GetAsync(Guid id)
        {
            var result = await _templatePageRepository.GetAsync(id);
            return ObjectMapper.Map<TemplatePage, TemplatePageDto>(result);
        }
        #endregion

        #region 获得装修页面列表

        /// <summary>
        /// 获得装修页面列表
        /// </summary>
        /// <param name="ids">编号</param>
        /// <returns>装修页面列表</returns>

        public async Task<List<TemplatePageDto>> GetListAsync(List<Guid> ids)
        {
            if (ids == null || ids.Count == 0)
            {
                return new List<TemplatePageDto>();
            }

            var list = await _templatePageRepository.GetListAsync(c => ids.Contains(c.Id));

            return ObjectMapper.Map<List<TemplatePage>, List<TemplatePageDto>>(list);
        }
        #endregion

        #region 获得装修页面分页

        /// <summary>
        /// 获得装修页面分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>装修页面分页</returns>
        public async Task<PagedResultDto<TemplatePageDto>> GetPagedListAsync(PagedTemplatePageDto input)
        {
            var result = await _templatePageRepository.GetPagedListAsync(input.PageName, input.StartDate, input.EndDate, input.SkipCount, input.MaxResultCount, input.Sorting, false, default);

            var list = ObjectMapper.Map<List<TemplatePage>, List<TemplatePageDto>>(result.Items);

            return new PagedResultDto<TemplatePageDto>(result.TotalCount, list);
        }
        #endregion

        #region 获得模板所属的页面列表

        /// <summary>
        /// 获得模板所属的页面列表
        /// </summary>
        /// <param name="templateId">模板编号</param>
        /// <returns>装修页面列表</returns>
        public async Task<List<TemplatePageDto>> GetPageByTemplateId(Guid templateId)
        {
            var list = await _templatePageRepository.GetListAsync(c => c.TemplateId == templateId);

            return ObjectMapper.Map<List<TemplatePage>, List<TemplatePageDto>>(list);
        }
        #endregion

        #region 更新装修页面属性

        /// <summary>
        /// 更新装修页面属性
        /// </summary>
        /// <param name="id">页面ID</param>
        /// <param name="property">属性</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> UpdatePageProperty(Guid id, string property)
        {
            // 校验存在
            var page = await ValidateDiyPageExists(id);

            // 更新
            page.Property = property;
            var result = await _templatePageRepository.UpdateAsync(page);
            return result != null;
        }
        #endregion

        #endregion

        #region Utility

        private async Task<TemplatePage> ValidateDiyPageExists(Guid id)
        {
            var page = await _templatePageRepository.GetAsync(c => c.Id == id);
            if (page == null)
            {
                throw new Exception(L["PAGE_NOT_EXISTS"]);
            }
            return page;
        }

        /// <summary>
        /// 校验 Page 页面，在一个 template 模版下的名字是唯一的
        /// </summary>
        /// <param name="id">编号</param>
        /// <param name="templateId">模版编号</param>
        /// <param name="name">名字</param>
        private async Task ValidateNameUnique(Guid? id, Guid? templateId, string name)
        {
            if (templateId.HasValue || string.IsNullOrEmpty(name))
            {
                return;
            }
            var page = await _templatePageRepository.GetAsync(c => c.PageName == name);
            if (page == null)
            {
                return;
            }
            // 如果 id 为空，说明不用比较是否为相同 id 的页面
            if (id == null || page.Id != id)
            {
                throw new Exception(L["PAGE_NAME_USED"]);
            }
        }

        #endregion
    }
}
