using Microsoft.AspNetCore.Mvc;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Sales;

namespace Umbrella.Crm.HttpApi.Sales.Admin
{
    /// <summary>
    /// 线索控制器
    /// </summary>
    [ApiExplorerSettings(GroupName = "Crm.Admin")]
    [Route("admin/crm/[controller]/[action]")]
    public class ClueController : UmbrellaCrmController
    {
        #region Fields
        // 线索
        private readonly ISalesClueAppService _salesClueAppService;

        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="salesClueAppService">线索</param>
        public ClueController(
            ISalesClueAppService salesClueAppService)
        {
            _salesClueAppService = salesClueAppService;
        }
        #endregion

        #region Methods

        #region 创建线索

        /// <summary>
        /// 创建线索
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加的信息</returns>
        [HttpPost]
        [ActionName("CreateAsync")]
        public async Task<Guid> CreateClue([FromBody] CreateSalesClueDto input)
        {
            return await _salesClueAppService.CreateAsync(input);
        }
        #endregion

        #region 更新线索信息

        /// <summary>
        /// 更新线索信息
        /// </summary>
        /// <param name="input">要修改的数据信息</param>
        /// <returns>返回修改的数据信息</returns>
        [HttpPut]
        [ActionName("UpdateAsync")]
        public async Task<bool> UpdateClue([FromBody] SalesClueDto input)
        {
            return await _salesClueAppService.UpdateAsync(input);
        }
        #endregion

        #region 删除线索

        /// <summary>
        /// 删除线索
        /// </summary>
        /// <param name="oppId">数据ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        [HttpDelete]
        [ActionName("DeleteAsync")]
        public async Task<bool> DeleteAsync([FromQuery] Guid oppId)
        {
            return await _salesClueAppService.DeleteAsync(oppId);
        }
        #endregion


    @GetMapping("/get")
    @Operation(summary = "获得线索")
    @Parameter(name = "id", description = "编号", required = true, example = "1024")
    @PreAuthorize("@ss.hasPermission('crm:clue:query')")
    public CommonResult<CrmClueRespVO> getClue(@RequestParam("id") Long id) {
        CrmClueDO clue = clueService.getClue(id);
        return success(buildClueDetail(clue));
}

private CrmClueRespVO buildClueDetail(CrmClueDO clue)
{
    if (clue == null)
    {
        return null;
    }
    return buildClueDetailList(singletonList(clue)).get(0);
}

@GetMapping("/page")
    @Operation(summary = "获得线索分页")
    @PreAuthorize("@ss.hasPermission('crm:clue:query')")
    public CommonResult<PageResult<CrmClueRespVO>> getCluePage(@Valid CrmCluePageReqVO pageVO)
{
    PageResult<CrmClueDO> pageResult = clueService.getCluePage(pageVO, getLoginUserId());
    return success(new PageResult<>(buildClueDetailList(pageResult.getList()), pageResult.getTotal()));
}

@GetMapping("/export-excel")
    @Operation(summary = "导出线索 Excel")
    @PreAuthorize("@ss.hasPermission('crm:clue:export')")
    @ApiAccessLog(operateType = EXPORT)
    public void exportClueExcel(@Valid CrmCluePageReqVO pageReqVO, HttpServletResponse response) throws IOException
{
    pageReqVO.setPageSize(PAGE_SIZE_NONE);
    List<CrmClueDO> list = clueService.getCluePage(pageReqVO, getLoginUserId()).getList();
    // 导出 Excel
    ExcelUtils.write(response, "线索.xls", "数据", CrmClueRespVO.class, buildClueDetailList(list));
    }

    private List<CrmClueRespVO> buildClueDetailList(List<CrmClueDO> list)
{
    if (CollUtil.isEmpty(list))
    {
        return Collections.emptyList();
    }
    // 1.1 获取客户列表
    Map<Long, CrmCustomerDO> customerMap = customerService.getCustomerMap(
            convertSet(list, CrmClueDO::getCustomerId));
    // 1.2 获取创建人、负责人列表
    Map<Long, AdminUserRespDTO> userMap = adminUserApi.getUserMap(convertListByFlatMap(list,
            contact->Stream.of(NumberUtils.parseLong(contact.getCreator()), contact.getOwnerUserId())));
    Map<Long, DeptRespDTO> deptMap = deptApi.getDeptMap(convertSet(userMap.values(), AdminUserRespDTO::getDeptId));
    // 2. 转换成 VO
    return BeanUtils.toBean(list, CrmClueRespVO.class, clueVO-> {
    clueVO.setAreaName(AreaUtils.format(clueVO.getAreaId()));
    // 2.1 设置客户名称
    MapUtils.findAndThen(customerMap, clueVO.getCustomerId(), customer->clueVO.setCustomerName(customer.getName()));
    // 2.2 设置创建人、负责人名称
    MapUtils.findAndThen(userMap, NumberUtils.parseLong(clueVO.getCreator()),
            user->clueVO.setCreatorName(user.getNickname()));
    MapUtils.findAndThen(userMap, clueVO.getOwnerUserId(), user-> {
        clueVO.setOwnerUserName(user.getNickname());
        MapUtils.findAndThen(deptMap, user.getDeptId(), dept->clueVO.setOwnerUserDeptName(dept.getName()));
    });
});
    }

    @PutMapping("/transfer")
    @Operation(summary = "线索转移")
    @PreAuthorize("@ss.hasPermission('crm:clue:update')")
    public CommonResult<Boolean> transferClue(@Valid @RequestBody CrmClueTransferReqVO reqVO)
{
    clueService.transferClue(reqVO, getLoginUserId());
    return success(true);
}

@PutMapping("/transform")
    @Operation(summary = "线索转化为客户")
    @Parameter(name = "id", description = "编号", required = true)
    @PreAuthorize("@ss.hasPermission('crm:clue:update')")
    public CommonResult<Boolean> transformClue(@RequestParam("id") Long id) {
        clueService.transformClue(id, getLoginUserId());
return success(Boolean.TRUE);
    }

    @GetMapping("/follow-count")
    @Operation(summary = "获得分配给我的、待跟进的线索数量")
    @PreAuthorize("@ss.hasPermission('crm:clue:query')")
    public CommonResult<Long> getFollowClueCount()
{
    return success(clueService.getFollowClueCount(getLoginUserId(

        #endregion
    }
}
