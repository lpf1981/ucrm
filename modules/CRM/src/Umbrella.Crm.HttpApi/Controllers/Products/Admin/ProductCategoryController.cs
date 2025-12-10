using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Umbrella.Crm.Products;

namespace Umbrella.Crm.Controllers.Products.Admin
{
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/product-category/[action]")]
    public class ProductCategoryController : UmbrellaCrmController
    {
        #region Fields
        private readonly IProductCategoryAppService _productCategoryAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="projectsService">项目</param>
        public ProductCategoryController(IProductCategoryAppService productCategoryAppService)
        {
            _productCategoryAppService = productCategoryAppService;
        }
        #endregion

        #region Methods
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateProductCategoryDto input)
        {
            try
            {
                var result = await _productCategoryAppService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }

        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] ProductCategoryDto input)
        {
            try
            {
                var result = await _productCategoryAppService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }

        [HttpDelete]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _productCategoryAppService.DeleteAsync(id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }

        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<ProductCategoryDto>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var category = await _productCategoryAppService.GetAsync(id);
                return Result<ProductCategoryDto>.Success(category);
            }
            catch (Exception ex)
            {
                return Result<ProductCategoryDto>.Error(ex.Message);
            }
        }

        [HttpGet]
        [ActionName("get-list-async")]
        public async Task<Result<List<ProductCategoryDto>>> GetListAsync([FromQuery] ProductCategoryRequestDto input)
        {
            try
            {
                var list = await _productCategoryAppService.GetListAsync(input);
                return Result<List<ProductCategoryDto>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<List<ProductCategoryDto>>.Error(ex.Message);
            }
        }
        #endregion
    }
}
