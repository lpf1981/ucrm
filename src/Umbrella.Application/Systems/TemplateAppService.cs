using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Systems
{
    [RemoteService(IsEnabled = false)]
    public class TemplateAppService : ApplicationService, ITemplateAppService
    {
        #region Fields
        private readonly ITemplateRepository _templateRepository;
        private readonly ITemplatePageAppService _templatePageAppService;
        #endregion

        #region Constructors

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="groupBuyingProductRepository">团购商品</param>
        public TemplateAppService(ITemplateRepository templateRepository, ITemplatePageAppService templatePageAppService)
        {
            _templateRepository = templateRepository;
            _templatePageAppService = templatePageAppService;
        }
        #endregion

        #region Methods

        #region 创建装修模板

        /// <summary>
        /// 创建装修模板
        /// </summary>
        /// <param name="input">创建信息</param>
        /// <returns>编号</returns>
        public async Task<Guid> CreateAsync(CreateTemplateDto input)
        {
            // 校验名称唯一
            await ValidateNameUnique(null, input.TemplateName);

            // 插入
            var data = ObjectMapper.Map<CreateTemplateDto, Template>(input);
            data.TenantId = CurrentTenant.Id;
            data.Property = "{}";
            var template = await _templateRepository.InsertAsync(data);

            // 创建默认页面
            await CreateDefaultPage(template);

            // 返回
            return template.Id;
        }
        #endregion

        #region 更新装修模板

        /// <summary>
        /// 更新装修模板
        /// </summary>
        /// <param name="input">更新信息</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateAsync(TemplateDto input)
        {
            // 校验存在
            var temp = await ValidateTemplateExists(input.Id);

            // 校验名称唯一
            await ValidateNameUnique(input.Id, input.TemplateName);

            if (input.TypeId != temp.TypeId)
            {
                throw new Exception(L["DIY_TEMPLATE_NOT_EXISTS"]);
            }
            // 更新
            var data = ObjectMapper.Map<TemplateDto, Template>(input);
            var result = await _templateRepository.UpdateAsync(data);
            return result != null;
        }
        #endregion

        #region 删除装修模板

        /// <summary>
        /// 删除装修模板
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>成功返回true,否则false</returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 校验存在
            var template = await ValidateTemplateExists(id);

            // 校验使用中
            if (template.Used)
            {
                throw new Exception(L["DIY_TEMPLATE_USED_CANNOT_DELETE"]);
            }

            // 删除
            await _templateRepository.DeleteAsync(id);

            return true;
        }
        #endregion

        #region 获得装修模板

        /// <summary>
        /// 获得装修模板
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>装修模板</returns>
        public async Task<TemplateDto> GetAsync(Guid id)
        {
            var result = await _templateRepository.GetAsync(id);
            return ObjectMapper.Map<Template, TemplateDto>(result);
        }
        #endregion

        #region 获得装修模板分页

        /// <summary>
        /// 获得装修模板分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>装修模板分页</returns>
        public async Task<PagedResultDto<TemplateDto>> GetPagedListAsync(PagedTemplateDto input)
        {
            var result = await _templateRepository.GetPagedListAsync(input.TypeId, input.TemplateName, input.Used, input.UsedStartTime, input.UsedEndTime, input.StartDate, input.EndDate, input.SkipCount, input.MaxResultCount, input.Sorting, false, default);

            var list = ObjectMapper.Map<List<Template>, List<TemplateDto>>(result.Items);

            return new PagedResultDto<TemplateDto>(result.TotalCount, list);
        }
        #endregion

        #region 使用装修模板

        /// <summary>
        /// 使用装修模板
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>无</returns>
        public async Task<bool> UseTemplate(Guid id)
        {
            // 校验存在
            var result = await ValidateTemplateExists(id);

            // 已使用的更新为未使用
            var used = await _templateRepository.GetByUsed(true, (SystemTypes)result.TypeId);
            if (used != null)
            {
                // 如果 id 相同，说明未发生变化
                if (used.Id == id)
                {
                    return false;
                }

                await UpdateTemplateUsed(used.Id, false, null);
            }

            // 更新为已使用
            await UpdateTemplateUsed(id, true, DateTime.Now);
            return true;
        }
        #endregion

        #region 更新装修模板属性

        /// <summary>
        /// 更新装修模板属性
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="property">属性</param>
        /// <returns>成功返回True,否则False</returns>
        public async Task<bool> UpdateTemplateProperty(Guid id, string property)
        {
            // 校验存在
            var data = await ValidateTemplateExists(id);

            // 更新模板属性
            data.Property = property;

            var result = await _templateRepository.UpdateAsync(data);
            return result != null;
        }
        #endregion

        #region 获取第一条使用过的记录

        /// <summary>
        /// 获取第一条使用过的记录
        /// </summary>
        /// <returns>返回记录</returns>
        public async Task<TemplateDto> GetUsedTemplate(SystemTypes type)
        {
            var result = await _templateRepository.GetByUsed(true, type);

            return ObjectMapper.Map<Template, TemplateDto>(result);
        }
        #endregion

        #endregion

        #region Utility

        #region 验证数据是否存在

        /// <summary>
        /// 验证数据是否存在
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="name">名称</param>
        /// <returns>无</returns>
        private async Task ValidateNameUnique(Guid? id, string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return;
            }

            var template = await _templateRepository.FirstOrDefaultAsync(c => c.TemplateName == name);
            if (template == null)
            {
                return;
            }

            // 如果 id 为空，说明不用比较是否为相同 id 的模板
            if (id == null || template.Id == id)
            {
                throw new Exception(L["DIY_TEMPLATE_NAME_USED"]);
            }
        }
        #endregion

        #region 创建模板下面的默认页面

        /// <summary>
        /// 创建模板下面的默认页面
        /// 默认创建两个页面：首页、我的
        /// </summary>
        /// <param name="input">模板对象</param>
        private async Task CreateDefaultPage(Template input)
        {
            string remark = string.Format("模板【{0}】自动创建", input.TemplateName);
            await _templatePageAppService.CreateAsync(new CreateTemplatePageDto { PageName = "首页", TemplateId = input.Id, Remarks = remark });
            await _templatePageAppService.CreateAsync(new CreateTemplatePageDto { PageName = "我的", TemplateId = input.Id, Remarks = remark });
        }
        #endregion

        #region 验证模版是否存在

        /// <summary>
        /// 验证模版是否存在
        /// </summary>
        /// <param name="id">模版ID</param>
        /// <returns>返回模版</returns>
        private async Task<Template> ValidateTemplateExists(Guid id)
        {
            var template = await _templateRepository.GetAsync(id);
            if (template == null)
            {
                throw new Exception(L["DIY_TEMPLATE_NOT_EXISTS"]);
            }

            return template;
        }
        #endregion

        #region 更新模板是否使用

        /// <summary>
        /// 更新模板是否使用
        /// </summary>
        /// <param name="id">模板编号</param>
        /// <param name="used">是否使用</param>
        /// <param name="usedTime">使用时间</param>
        private async Task UpdateTemplateUsed(Guid id, bool used, DateTime? usedTime)
        {
            var template = await _templateRepository.GetAsync(id);
            if (template != null)
            {
                template.Used = used;
                if (usedTime.HasValue) { template.UsedTime = usedTime.Value; }
                await _templateRepository.UpdateAsync(template);

            }
        }
        #endregion

        #endregion
    }
}
