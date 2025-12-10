using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Sales;
using Umbrella.Crm.System;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Products
{
    /// <summary>
    /// 产品业务类
    /// </summary>
    [RemoteService(IsEnabled = false)]
    public class ProductAppService : UmbrellaCrmAppService, IProductAppService
    {
        #region Fields
        private readonly IProductRepository _productRepository;
        private readonly IProductCategoryRepository _productCategoryRepository;
        private readonly IOpportunitiesRelationshipAppService _opportunitiesRelationshipAppService;
        private readonly IOperateLogAppService _operateLogAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">项目</param>
        public ProductAppService(
            IProductRepository productRepository,
            IProductCategoryRepository productCategoryRepository,
            IOpportunitiesRelationshipAppService opportunitiesRelationshipAppService,
            IOperateLogAppService operateLogAppService)
        {
            _productRepository = productRepository;
            _productCategoryRepository = productCategoryRepository;
            _opportunitiesRelationshipAppService = opportunitiesRelationshipAppService;
            _operateLogAppService = operateLogAppService;
        }
        #endregion

        #region Methods

        #region 添加产品

        /// <summary>
        /// 添加产品
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<Guid> CreateAsync(CreateProductDto input)
        {
            // 1. 校验产品
            await ValidateProductNoDuplicate(null, input.ProductNo);
            await ValidateProductCategoryExists(input.CategoryId);

            // 2. 插入产品
            var entity = ObjectMapper.Map<CreateProductDto, Product>(input);
            var result = await _productRepository.InsertAsync(entity);

            // 3. 插入数据权限
            await _opportunitiesRelationshipAppService.CreateAsync(
                new CreateOpportunitiesRelationshipDto
                {
                    UserId = entity.OwnerUserId,
                    DataType = (int)DataTypes.CRM_PRODUCT,
                    DataId = result.Id,
                    Level = (int)LevelEnum.Owner
                });

            // 4. 记录操作日志上下文
            await _operateLogAppService.CreateAsync(new CreateOperateLogDto
            {
                Action = "Crm.Products.Create",
                DataId = result.Id,
                DataType = (int)DataTypes.CRM_PRODUCT,
                RequestMethod = "Create",
                SubType = "ProductId"
            });
            return result.Id;
        }
        #endregion

        #region 更新产品

        /// <summary>
        /// 更新产品
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAsync(ProductDto input)
        {
            // 1. 校验产品
            var crmProduct = ValidateProductExists(input.Id);
            await ValidateProductNoDuplicate(input.Id, input.ProductNo);
            await ValidateProductCategoryExists(input.CategoryId);

            // 2. 更新产品
            var entity = ObjectMapper.Map<ProductDto, Product>(input);
            var result = await _productRepository.UpdateAsync(entity);

            // 3. 记录操作日志上下文
            await _operateLogAppService.CreateAsync(new CreateOperateLogDto
            {
                Action = "Crm.Products.Update",
                DataId = result.Id,
                DataType = (int)DataTypes.CRM_PRODUCT,
                RequestMethod = "Update",
                SubType = "ProductUpdate"
            });
            return result != null;
        }
        #endregion

        #region 删除产品

        /// <summary>
        /// 删除产品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid id)
        {
            // 校验存在
            await ValidateProductExists(id);
            // 删除
            await _productRepository.DeleteAsync(id);
            return true;
        }
        #endregion

        #region 获取产品

        /// <summary>
        /// 获取产品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ProductDto> GetAsync(Guid id)
        {
            var result = await _productRepository.GetAsync(id);

            return ObjectMapper.Map<Product, ProductDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<PagedResultDto<ProductDto>> GetPagedListAsync(PagedProductDto input)
        {
            var result = await _productRepository.GetPagedListAsync(input.Name, input.Status, input.SkipCount, input.MaxResultCount, null, false, default);
            var list = ObjectMapper.Map<List<Product>, List<ProductDto>>(result.Items);

            return new PagedResultDto<ProductDto>(result.TotalCount, list);

        }
        #endregion

        #region 根据栏目获取产品数量

        /// <summary>
        /// 根据栏目获取产品数量
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        public async Task<int> GetProductByCategoryId(Guid categoryId)
        {
            return await _productRepository.CountByCategoryId(categoryId);
        }
        #endregion

        #region 根据状态获取产品列表

        /// <summary>
        /// 根据状态获取产品列表
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<ProductDto>> GetProductListByStatus(int status)
        {
            var result = await _productRepository.GetListByStatusAsync(status);

            return ObjectMapper.Map<List<Product>, List<ProductDto>>(result);
        }
        #endregion

        #region 验证产品

        /// <summary>
        /// 验证产品
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<ProductDto>> ValidProductList(List<Guid> ids)
        {
            if (ids.Count == 0)
            {
                return null;
            }
            var list = await _productRepository.GetListAsync(ids);
            var productMap = list.ToDictionary(c => c.Id, c => c);
            foreach (Guid id in ids)
            {
                if (!productMap.TryGetValue(id, out var product))
                {
                    throw new Exception("PRODUCT_NOT_EXISTS");
                }
                if ((int)ProductStatusTypes.DISABLE == product.Status)
                {
                    throw new Exception("PRODUCT_NOT_ENABLE");
                }
            }
            return ObjectMapper.Map<List<Product>, List<ProductDto>>(list);
        }
        #endregion

        #region 根据ID列表获取数据

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<ProductDto>> GetListAsync(List<Guid> ids)
        {
            if (ids.Count == 0)
            {
                return null;
            }
            var list = await _productRepository.GetListAsync(ids);
            return ObjectMapper.Map<List<Product>, List<ProductDto>>(list);
        }
        #endregion

        #endregion

        #region Utility

        private async Task<Product> ValidateProductExists(Guid id)
        {
            var product = await _productRepository.FirstOrDefaultAsync(c => c.Id == id);
            if (product == null)
            {
                throw new Exception("PRODUCT_NOT_EXISTS");
            }
            return product;
        }

        private async Task ValidateProductNoDuplicate(Guid? id, string no)
        {
            var product = await _productRepository.FirstOrDefaultAsync(c => c.ProductNo == no);
            if (product == null || product.Id == id)
            {
                return;
            }
            throw new Exception("PRODUCT_NO_EXISTS");
        }

        private async Task ValidateProductCategoryExists(Guid categoryId)
        {
            var category = await _productCategoryRepository.FirstOrDefaultAsync(c => c.Id == categoryId);
            if (category == null)
            {
                throw new Exception("PRODUCT_CATEGORY_NOT_EXISTS");
            }
        }

        #endregion
    }
}
