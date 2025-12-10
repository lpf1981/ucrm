/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：分配状态的枚举
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200415
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Enums
* │　类    名：AssignStatsTypes
* └──────────────────────────────────────────────────────────────┘
*/
namespace Umbrella.Crm.Enums
{
    /// <summary>
    /// 分配状态的枚举
    /// </summary>
    public enum OpportunityStatsTypes
    {
        /// <summary>
        /// 新增加的数据
        /// </summary>
        New = 0,

        /// <summary>
        /// 正常的数据
        /// </summary>
        Normal = 1,

        /// <summary>
        /// 已经分配
        /// </summary>
        Assigned = 10,

        /// <summary>
        /// 等待分配(已经申请）
        /// </summary>
        TobeAssign = 20,

        /// <summary>
        /// 进入销售环节
        /// </summary>
        Market = 30,

        /// <summary>
        /// 作废的
        /// </summary>
        Invalid = 10000,
    }
}
