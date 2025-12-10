using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Configurations
{
    public class AddressSettings
    {

        /// <summary>
        /// 获取或设置一个值，该值指示是否启用了“街道地址”
        /// </summary>
        public bool StreetAddressEnabled { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否需要“街道地址”
        /// </summary>
        public bool StreetAddressRequired { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否启用“街道地址2”
        /// </summary>
        public bool StreetAddress2Enabled { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否需要“街道地址2”
        /// </summary>
        public bool StreetAddress2Required { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否启用了“邮政编码”
        /// </summary>
        public bool ZipPostalCodeEnabled { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否需要“邮政编码”
        /// </summary>
        public bool ZipPostalCodeRequired { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否启用了“City”
        /// </summary>
        public bool CityEnabled { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否需要“City”
        /// </summary>
        public bool CityRequired { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否启用了“省市”
        /// </summary>
        public bool StateProvinceEnabled { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否已启用“电话号码”
        /// </summary>
        public bool PhoneEnabled { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否需要“电话号码”
        /// </summary>
        public bool PhoneRequired { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否启用了“传真号码”
        /// </summary>
        public bool FaxEnabled { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示是否需要“传真号码”
        /// </summary>
        public bool FaxRequired { get; set; }

        /// <summary>
        /// 获取或设置一个值，该值指示如果只有一个国家/地区可用（公共存储），则是否必须预先选择国家/地区
        /// </summary>
        public bool PreselectCountryIfOnlyOne { get; set; }
    }
}
