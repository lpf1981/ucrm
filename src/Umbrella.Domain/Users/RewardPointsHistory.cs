/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：积分实体
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200703
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Users
* │　类   名： RewardPointsHistory
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Users
{
    /// <summary>
    /// 积分实体
    /// </summary>
    [Serializable]
    [Table("U_RewardPointsHistory")]
    public class RewardPointsHistory : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public RewardPointsHistory()
        {
        }
        [JsonConstructor]
        public RewardPointsHistory(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 获取或设置客户标识符
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 获取或设置奖励或兑换这些奖励积分的商店标识符
        /// </summary>
        public Guid StoreId { get; set; }

        /// <summary>
        /// 积分/积分兑换
        /// </summary>
        public int Points { get; set; }

        /// <summary>
        /// 获取或设置平衡点
        /// </summary>
        public int? PointsBalance { get; set; }

        /// <summary>
        /// 获取或设置使用的金额
        /// </summary>
        public int UsedAmount { get; set; }

        /// <summary>
        /// 获取或设置消息
        /// </summary>
        [StringLength(640)]
        public string Message { get; set; }

        /// <summary>
        /// 获取或设置实例创建的日期和时间
        /// </summary>
        public DateTime StartOnUtc { get; set; }

        /// <summary>
        /// 获取或设置点不再有效的日期和时间
        /// </summary>
        public DateTime? EndDateUtc { get; set; }

        /// <summary>
        /// 获取或设置尚未使用的有效点数（仅适用于正点数）
        /// </summary>
        public int? ValidPoints { get; set; }

        /// <summary>
        /// 与订单一起使用
        /// </summary>
        public Guid? UsedWithOrder { get; set; }

        /// <summary>
        /// 积分类型
        /// </summary>
        public int PointType { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
