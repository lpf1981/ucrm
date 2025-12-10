using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Crm.Models.Products;
using Umbrella.Crm.Products;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.Controllers.Products.Admin
{
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class ProductController : UmbrellaCrmController
    {
        #region Fields
        private readonly IProductAppService _productAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="projectsService">项目</param>
        public ProductController(IProductAppService productAppService)
        {
            _productAppService = productAppService;
        }
        #endregion

        #region Methods
        [HttpPost]
        [ActionName("create-async")]
        public async Task<Result<Guid>> CreateAsync([FromBody] CreateProductDto input)
        {
            try
            {
                var result = await _productAppService.CreateAsync(input);
                return Result<Guid>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Error(ex.Message);
            }
        }

        [HttpPut]
        [ActionName("update-async")]
        public async Task<Result<bool>> UpdateAsync([FromBody] ProductDto input)
        {
            try
            {
                var result = await _productAppService.UpdateAsync(input);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }

        [HttpPost]
        [ActionName("delete-async")]
        public async Task<Result<bool>> DeleteAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _productAppService.DeleteAsync(id);
                return Result<bool>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex.Message);
            }
        }

        [HttpGet]
        [ActionName("get-async")]
        public async Task<Result<ProductDto>> GetAsync([FromQuery] Guid id)
        {
            try
            {
                var result = await _productAppService.GetAsync(id);
                return Result<ProductDto>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<ProductDto>.Error(ex.Message);
            }
        }

        [HttpGet]
        [ActionName("simple-list")]
        public async Task<Result<List<ProductSimpleModel>>> GetProductSimpleList()
        {
            try
            {
                var list = await _productAppService.GetProductListByStatus((int)ProductStatusTypes.ENABLE);

                var dtoList = list.Select(product => new ProductSimpleModel
                {
                    Id = product.Id,
                    Name = product.ProductName,
                    Unit = product.Unit,
                    No = product.ProductNo,
                    Price = product.Price
                }).ToList();

                return Result<List<ProductSimpleModel>>.Success(dtoList);
            }
            catch (Exception ex)
            {
                return Result<List<ProductSimpleModel>>.Error(ex.Message);
            }
        }

        [HttpGet]
        [ActionName("get-paged-list")]
        public async Task<Result<PagedResultDto<ProductDto>>> GetPagedListAsync([FromQuery] SearchProductModel input)
        {
            try
            {
                PagedProductDto search = new PagedProductDto
                {
                    Name = input.Name,
                    Status = input.Status,
                    MaxResultCount = input.PageSize,
                    SkipCount = (input.PageNo - 1) * input.PageSize,
                };
                var pageResult = await _productAppService.GetPagedListAsync(search);
                return Result<PagedResultDto<ProductDto>>.Success(pageResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResultDto<ProductDto>>.Error(ex.Message);
            }
        }

        //   [HttpGet]
        //    [ActionName("export-excel")]
        //public async Task ExportProductExcel(@Valid CrmProductPageReqVO exportReqVO,
        //                               HttpServletResponse response) throws IOException
        //    {
        //        exportReqVO.setPageSize(PageParam.PAGE_SIZE_NONE);
        //    List<CrmProductDO> list = productService.getProductPage(exportReqVO).getList();
        //    // 导出 Excel
        //    ExcelUtils.write(response, "产品.xls", "数据", CrmProductRespVO.class,
        //            TranslateUtils.translate(BeanUtils.toBean(list, CrmProductRespVO.class)));
        //}

        #endregion
    }
}
