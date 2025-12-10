using System;
using System.Collections.Generic;
using System.Text;

namespace Umbrella.Enums
{
    public enum LoginResultTypes
    {
        /// <summary>
        /// 成功
        /// </summary>
        Success = 1,

        /// <summary>
        /// 无效的用户名或密码
        /// </summary>
        InvalidUserNameOrPassword = 2,

        /// <summary>
        /// 被拒绝
        /// </summary>
        NotAllowed = 3,

        /// <summary>
        /// 被锁定
        /// </summary>
        LockedOut = 4,

        /// <summary>
        /// 需要双重认证
        /// </summary>
        RequiresTwoFactor = 5
    }
}
