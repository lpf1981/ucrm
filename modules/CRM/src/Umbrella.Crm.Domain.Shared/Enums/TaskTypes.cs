/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：任务类型
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20221014
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间:  Umbrella.Crm.Enums
* │　类    名：TaskTypes
* └──────────────────────────────────────────────────────────────┘
*/

namespace Umbrella.Crm.Enums
{
    /// <summary>
    /// 任务类型
    /// </summary>
    public enum TaskTypes
    {
        /// <summary>
        /// 设计
        /// </summary>
        Design = 0,

        /// <summary>
        /// 研发
        /// </summary>
        Development,

        /// <summary>
        /// 测试
        /// </summary>
        Test,

        /// <summary>
        /// 研究
        /// </summary>
        Research,

        /// <summary>
        /// 讨论
        /// </summary>
        Discuss,

        /// <summary>
        /// 服务
        /// </summary>
        Service,

        /// <summary>
        /// 其他
        /// </summary>
        Other = 100,
    }
}
