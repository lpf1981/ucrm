using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Crm.System;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Products
{
    /// <summary>
    ///  产品导航业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class ProductCategoryAppService : UmbrellaCrmAppService, IProductCategoryAppService
    {
        #region Fields

        private readonly IProductCategoryRepository _productCategoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOperateLogAppService _operateLogAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="projectInfoRepository">项目</param>
        /// <param name="AddressAttributeMemberRepository">项目团队成员</param>
        /// <param name="repository">项目</param>
        public ProductCategoryAppService(
            IProductCategoryRepository productCategoryRepository,
            IProductRepository productRepository,
            IOperateLogAppService operateLogAppService)
        {
            _productCategoryRepository = productCategoryRepository;
            _productRepository = productRepository;
            _operateLogAppService = operateLogAppService;
        }
        #endregion

        #region Methods

        #region 创建产品分类

        /// <summary>
        /// 创建产品分类
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>

        public async Task<Guid> CreateAsync(CreateProductCategoryDto input)
        {
            // 1.1 校验父分类存在
            await ValidateParentProductCategory(input.ParentId);
            // 1.2 分类名称是否存在
            await ValidateProductNameExists(null, input.ParentId, input.CategoryName);

            // 2. 插入分类
            var entity = ObjectMapper.Map<CreateProductCategoryDto, ProductCategory>(input);
            var result = await _productCategoryRepository.InsertAsync(entity);

            // 3. 记录操作日志上下文
            await _operateLogAppService.CreateAsync(new CreateOperateLogDto
            {
                Action = "",
                DataId = result.Id,
                DataType = (int)DataTypes.CRM_PRODUCT,
                RequestMethod = "Create",
                SubType = "productCategoryId"
            });
            return result.Id;
        }
        #endregion

        #region 更新产品分类

        /// <summary>
        /// 更新产品分类
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(ProductCategoryDto input)
        {
            // 1.1 校验存在
            var model = await ValidateProductCategoryExists(input.Id);
            // 1.2 校验父分类存在
            await ValidateParentProductCategory(input.ParentId);
            // 1.3 分类名称是否存在
            await ValidateProductNameExists(input.Id, input.ParentId, input.CategoryName);

            // 2. 更新分类
            var entity = ObjectMapper.Map(input, model);
            var result = await _productCategoryRepository.UpdateAsync(entity);

            return result != null;

        }
        #endregion

        #region 删除产品分类

        /// <summary>
        /// 删除产品分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 1.1 校验存在
            await ValidateProductCategoryExists(id);
            // 1.2 校验是否还有子分类
            if (await _productCategoryRepository.CountAsync(c => c.ParentId == id) > 0)
            {
                throw new Exception("PRODUCT_CATEGORY_EXISTS_CHILDREN");
            }
            // 1.3 校验是否被产品使用
            if (await _productRepository.CountByCategoryId(id) > 0)
            {
                throw new Exception("PRODUCT_CATEGORY_USED");
            }
            // 2. 删除
            await _productCategoryRepository.DeleteAsync(id);

            return true;
        }
        #endregion

        #region 获得产品分类

        /// <summary>
        /// 获得产品分类
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ProductCategoryDto> GetAsync(Guid id)
        {
            var result = await _productCategoryRepository.GetAsync(id);

            return ObjectMapper.Map<ProductCategory, ProductCategoryDto>(result);
        }
        #endregion

        #region 获得产品分类列表

        /// <summary>
        /// 获得产品分类列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<List<ProductCategoryDto>> GetListAsync(ProductCategoryRequestDto input)
        {
            var result = await _productCategoryRepository.GetListAsync(input.Name, input.ParentId, input.CreateTime);
            return ObjectMapper.Map<List<ProductCategory>, List<ProductCategoryDto>>(result);
        }
        #endregion

        #region 获得产品分类列表

        /// <summary>
        /// 获得产品分类列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<ProductCategoryDto>> GetListAsync(List<Guid> ids)
        {
            var result = await _productCategoryRepository.GetListAsync(ids);
            return ObjectMapper.Map<List<ProductCategory>, List<ProductCategoryDto>>(result);
        }
        #endregion

        #endregion

        #region Utility
        private async Task<ProductCategory> ValidateProductCategoryExists(Guid id)
        {
            var entity =await _productCategoryRepository.FirstOrDefaultAsync(c => c.Id == id);
            if (entity == null)
            {
                throw new Exception("PRODUCT_CATEGORY_NOT_EXISTS");
            }
            return entity;
        }

        private async Task ValidateParentProductCategory(Guid? id)
        {
            // 如果是根分类，无需验证
            if (id == Guid.Empty || !id.HasValue)
            {
                return;
            }
            // 父分类不存在
            var category = await _productCategoryRepository.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                throw new Exception("PRODUCT_CATEGORY_PARENT_NOT_EXISTS");
            }
            // 父分类不能是二级分类
            if (category.ParentId != Guid.Empty && category.ParentId != null)
            {
                throw new Exception("PRODUCT_CATEGORY_PARENT_NOT_FIRST_LEVEL");
            }
        }

        private async Task ValidateProductNameExists(Guid? id, Guid? parentId, string name)
        {
            var category = await _productCategoryRepository.FirstOrDefaultAsync(c => c.ParentId == parentId && c.CategoryName == name);
            if (category == null || category.Id == id)
            {
                return;
            }
            throw new Exception("PRODUCT_CATEGORY_EXISTS");
        }
        #endregion
    }
}
