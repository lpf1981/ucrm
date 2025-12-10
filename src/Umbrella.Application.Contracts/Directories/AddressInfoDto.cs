using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    public class AddressInfoDto : FullAuditedEntityDto<Guid>
    {
        public Guid UserId { get; set; }
        /// <summary>
        /// 收件人名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 获取或设置电子邮件
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 获取或设置省/自治区标识符
        /// </summary>
        public Guid? ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        /// <summary>
        /// 城市ID
        /// </summary>
        public Guid? CityId { get; set; }
        public string CityName { get; set; }
        /// <summary>
        /// 区ID
        /// </summary>
        public Guid? RegionId { get; set; }
        public string RegionName { get; set; }

        /// <summary>
        /// 联系地址1
        /// </summary>
        public string Address1 { get; set; }

        /// <summary>
        /// 联系地址2
        /// </summary>
        public string Address2 { get; set; }

        /// <summary>
        /// 获取或设置邮政编码
        /// </summary>
        public string ZipPostalCode { get; set; }

        /// <summary>
        /// 获取或设置电话号码
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 获取或设置传真号码
        /// </summary>
        public string FaxNumber { get; set; }

        /// <summary>
        /// 是否默认
        /// </summary>
        public bool DefaultStatus { get; set; }

        /// <summary>
        /// 获取或设置自定义属性（有关详细信息，请参阅“AddressAttribute”实体）
        /// </summary>
        public string CustomAttributes { get; set; }

        /// <summary>
        /// 租户
        /// </summary>
        public Guid? TenantId { get; set; }

    }
}
