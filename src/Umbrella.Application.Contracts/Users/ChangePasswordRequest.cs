using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Umbrella.Users
{
    public class ChangePasswordRequest
    {
        /// <summary>
        /// 当前密码
        /// </summary>
        [Required]
        public string CurrentPassword { get; set; }

        /// <summary>
        /// 新密码
        /// </summary>
        [Required]
        public string NewPassword { get; set; }
    }
}
