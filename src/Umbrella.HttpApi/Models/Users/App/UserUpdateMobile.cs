using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace Umbrella.Models.Users.App
{
    public class UserUpdateMobile
    {
        /// <summary>
        /// 手机验证码
        /// </summary>
        [Required]
        [MinLength(4), MaxLength(6)]
        [RegularExpression("^[0-9]+$")]
        public string Code { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [Required]
        [MinLength(8), MaxLength(11)]
        public string Mobile { get; set; }

        /// <summary>
        /// 原手机验证码
        /// </summary>
        [MinLength(4), MaxLength(6)]
        [RegularExpression("^[0-9]+$")]
        public string OldCode { get; set; }
    }
}
