using System.ComponentModel.DataAnnotations;

namespace Umbrella.Models.Users.App
{
    public class UserResetPasswordModel
    {
        /// <summary>
        /// 新密码
        /// </summary>
        [Required]
        [MinLength(4), MaxLength(16)]
        public string Password { get; set; }

        /// <summary>
        /// 手机验证码
        /// </summary>
        [Required]
        [MinLength(4), MaxLength(6)]
        [RegularExpression("^[0-9]+$", ErrorMessage = "验证码必须是数字。")]
        public string Code { get; set; }

        public string Token { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [Required(ErrorMessage = "手机号码是必填的。")]
        [RegularExpression(@"^1(34[0-9]|3[5-9][0-9]|4[7][0-9]|5[0-2][0-9]|5[7-9][0-9]|8[2-4][0-9]|8[7-8][0-9]|8[7][0-9]|3[0-9]|1[3-9])\d{8}$",
                   ErrorMessage = "手机号码格式不正确。")]
        public string Mobile { get; set; }
    }
}
