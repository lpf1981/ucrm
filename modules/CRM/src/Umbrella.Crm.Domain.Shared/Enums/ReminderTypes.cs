/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：提醒类型
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200331
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Crm.Enums
* │　类    名：ReminderTypes
* └──────────────────────────────────────────────────────────────┘
*/
namespace Umbrella.Crm.Enums
{
    /// <summary>
    /// 提醒类型
    /// </summary>
    public enum ReminderTypes
    {
        /// <summary>
        /// 提醒类型 - 待回款
        /// </summary>
        Remind_type_needed = 1,

        /// <summary>
        /// 提醒类型 - 已逾期
        /// </summary>
        Remind_type_expired = 2,

        /// <summary>
        /// 提醒类型 - 已回款
        /// </summary>
        Remind_type_received = 3,

        /// <summary>
        /// 线索分配
        /// </summary>
        Clue_Assign = 4,

        /// <summary>
        /// 线索申请
        /// </summary>
        Clue_Apply = 5,

    }
}
