using System.ComponentModel;

namespace Umbrella.OAuth2.Enums
{
    public enum AuthUserGender
    {
        [Description("男")]
        MALE=1,
        [Description("女")]
        FEMALE = 0,
        [Description("未知")]
        UNKNOWN = -1
    }
}