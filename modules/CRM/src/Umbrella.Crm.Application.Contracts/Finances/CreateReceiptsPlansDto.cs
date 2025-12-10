using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Finances
{
    public class CreateReceiptsPlansDto : CreationAuditedEntityDto
    {
        /// <summary>
        /// 期数
        /// </summary>
        public int Periods { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        public Guid CustomerId { get; set; }

        /// <summary>
        /// 合同编号
        /// </summary>
        public Guid ContractId { get; set; }

        /// <summary>
        /// 负责人编号
        /// </summary>
        public Guid OwnerUserId { get; set; }

        /// <summary>
        /// 计划回款日期
        /// </summary>
        public DateTime ReturnTime { get; set; }

        /// <summary>
        /// 计划回款类型
        /// </summary>
        public int ReturnType { get; set; }

        /// <summary>
        /// 计划回款金额，单位：元
        /// </summary>
        public int Price { get; set; }

        /// <summary>
        /// 回款编号
        /// </summary>
        public Guid ReceivableId { get; set; }

        /// <summary>
        /// 提前几天提醒
        /// </summary>
        public int RemindDays { get; set; }

        /// <summary>
        /// 提醒日期
        /// </summary>
        public DateTime RemindTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

    }
}
