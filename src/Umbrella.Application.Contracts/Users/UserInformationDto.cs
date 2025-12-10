using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Identity;

namespace Umbrella.Users
{
    public class UserInformationDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 出生日期
        /// </summary>
        public string DateOfBirth { get; set; }

        /// <summary>
        /// 完整生日
        /// </summary>
        public DateTime FullDateOfBirth { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string Nickname { get; set; }

        /// <summary>
        /// 职位名
        /// </summary>
        public string PostNames { get; set; }

        /// <summary>
        /// 职位ID
        /// </summary>
        public Guid? PostId { get; set; }

        /// <summary>
        /// 部门名
        /// </summary>
        public string DeptName { get; set; }

        /// <summary>
        /// 部门ID
        /// </summary>
        public Guid? DeptId { get; set; }

        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户性别
        /// </summary>
        public int Sex { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public int Point { get; set; }

        /// <summary>
        /// 经验值
        /// </summary>
        public int Experience { get; set; }

        /// <summary>
        /// 用户等级
        /// </summary>
        public Guid? Level { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipPostalCode { get; set; }

        /// <summary>
        /// 租户ID
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 名
        /// </summary>

        public string FirstName { get; set; }

        /// <summary>
        /// 姓
        /// </summary>

        public string LastName { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string StreetAddress { get; set; }

        /// <summary>
        /// 地址2
        /// </summary>
        public string StreetAddress2 { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 城市ID
        /// </summary>
        public string CityId { get; set; }

        /// <summary>
        /// 县，区
        /// </summary>
        public string County { get; set; }

        /// <summary>
        /// 国家
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// 国家ID
        /// </summary>
        public Guid CountryId { get; set; }

        /// <summary>
        /// 省份
        /// </summary>
        [StringLength(256)]
        public string StateProvince { get; set; }

        /// <summary>
        /// 省份ID
        /// </summary>
        public Guid StateProvinceId { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 传真
        /// </summary>
        public string Fax { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string Signature { get; set; }

        /// <summary>
        /// 上级ID
        /// </summary>
        public Guid? SuperiorId { get; set; }

        /// <summary>
        /// 是否分销
        /// </summary>
        public bool BrokerageEnabled { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        public IdentityUserDto User { get; set; }
    }
}
