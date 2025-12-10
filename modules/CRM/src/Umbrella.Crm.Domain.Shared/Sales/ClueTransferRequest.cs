using System;

namespace Umbrella.Crm.Sales
{
    public class ClueTransferRequest
    {
        /// <summary>
        /// 线索名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 转化状态
        /// </summary>
        public bool? TransformStatus { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string? Telephone { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string? Mobile { get; set; }

        /// <summary>
        /// 场景类型
        /// </summary>
        public int? SceneType { get; set; }

        /// <summary>
        /// 是否为公海数据
        /// </summary>
        public bool? Pool { get; set; }

        /// <summary>
        /// 所属行业
        /// </summary>
        public Guid? IndustryId { get; set; }

        /// <summary>
        /// 客户等级
        /// </summary>
        public int? Level { get; set; }

        /// <summary>
        /// 客户来源
        /// </summary>
        public int? Source { get; set; }

        /// <summary>
        /// 跟进状态
        /// </summary>
        public bool? FollowUpStatus { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }
    }
}
