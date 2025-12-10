/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：状态码
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200604
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Enums
* │　类    名：CrmStatusTypes
* └──────────────────────────────────────────────────────────────┘
*/
using System.ComponentModel;

namespace Umbrella.Crm.Enums
{
    /// <summary>
    /// 状态码
    /// </summary>
    public enum CrmStatusTypes
    {
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Normal = 1,

        /// <summary>
        /// 新增
        /// </summary>
        [Description("新增")]
        Newly = 0,

        /// <summary>
        /// 已经分配
        /// </summary>
        [Description("已经分配")]
        Assigned = 10,

        /// <summary>
        /// 等待分配(已经申请）
        /// </summary>
        [Description("等待分配(已经申请）")]
        TobeAssign = 20,

        /// <summary>
        /// 进入销售环节
        /// </summary>
        [Description("进入销售环节")]
        Market = 30,

        /// <summary>
        /// 待审核
        /// </summary>
        [Description("待审核")]
        ToAudit = 101,

        /// <summary>
        /// 待审核
        /// </summary>
        [Description("审核中")]
        Auditing = 102,

        /// <summary>
        /// 审核通过
        /// </summary>
        [Description("审核通过")]
        Audited = 103,

        /// <summary>
        /// 执行中
        /// </summary>
        [Description("执行中")]
        Executing = 104,

        /// <summary>
        /// 暂停
        /// </summary>
        [Description("暂停")]
        Suspend = 105,

        /// <summary>
        /// 停止
        /// </summary>
        [Description("停止")]
        Stopped = 106,

        /// <summary>
        /// 审核未通过
        /// </summary>
        [Description("审核未通过")]
        AuditRejected = 402,

        /// <summary>
        /// 未执行
        /// </summary>
        [Description("未执行")]
        NoExecution = 403,

        /// <summary>
        /// 过期的
        /// </summary>
        [Description("过期的")]
        Overdue = 405,

        /// <summary>
        /// 不开放
        /// </summary>
        [Description("不开放")]
        NotOpen = 406,

        /// <summary>
        /// 特定的
        /// </summary>
        [Description("特定的")]
        Particular = 410,

        /// <summary>
        /// 作废的
        /// </summary>
        [Description("作废的")]
        Invalid = 10000,
    }
}
