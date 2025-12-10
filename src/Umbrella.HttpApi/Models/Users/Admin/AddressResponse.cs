using System;

namespace Umbrella.Models.Users.Admin
{
    public class AddressResponse
    {
        /// <summary>
        /// 收件地址编号
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 收件人名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        //地区编码
        public Guid AreaId { get; set; }

        /// <summary>
        /// 收件详细地址
        /// </summary>
        public string DetailAddress { get; set; }

        /// <summary>
        /// 是否默认
        /// </summary>
        public bool DefaultStatus { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
