/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：企业信息
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20220927
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Users
* │　类   名： UserCompamyInfo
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
    /// 企业信息
    /// </summary>
    [Serializable]
    [Table("U_UserCompamyInfo")]
    public class UserCompamyInfo : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public UserCompamyInfo()
        {
        }
        [JsonConstructor]
        public UserCompamyInfo(Guid id)
        {
            Id = id;
        }
        /// <summary>
        /// 公司名
        /// </summary>
        [StringLength(254, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string CompanyName { get; set; }

        /// <summary>
        /// 公司地址
        /// </summary>
        [StringLength(500, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string CompanyAddress { get; set; }

        /// <summary>
        /// 公司电话
        /// </summary>
        [StringLength(50, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string CompanyPhone { get; set; }

        /// <summary>
        /// 公司法人
        /// </summary>
        [StringLength(50, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string LegalPerson { get; set; }

        /// <summary>
        /// 公司税号
        /// </summary>
        [StringLength(50, ErrorMessage = "【{0}】不能超过{1}字符长度")]
        public string TaxNo { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }
    }
}
