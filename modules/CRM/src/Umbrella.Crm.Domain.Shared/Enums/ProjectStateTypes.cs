namespace Umbrella.Crm.Enums
{
    /// <summary>
    /// 项目状态
    /// </summary>
    public enum ProjectStateTypes
    {
        /// <summary>
        /// 项目前期
        /// </summary>
        PreProject = 0,

        /// <summary>
        /// 进行中的项目
        /// </summary>
        Normal = 1,

        /// <summary>
        /// 预交付项目
        /// </summary>
        PreDelivery = 2,

        /// <summary>
        /// 暂停的项目
        /// </summary>
        Suspend = 3,

        /// <summary>
        /// 关闭的项目
        /// </summary>
        Closeed = 4,

        /// <summary>
        /// 已交付项目
        /// </summary>
        Delivered = 9,
    }
}
