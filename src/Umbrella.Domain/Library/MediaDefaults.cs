using System;
using System.Collections.Generic;
using System.Text;

namespace Umbrella.Library
{
    /// <summary>
    /// 多媒体配置
    /// </summary>
    public static partial class MediaDefaults
    {
        /// <summary>
        /// 获取多个目录的长度
        /// </summary>
        public static int MultipleThumbDirectoriesLength => 3;

        /// <summary>
        /// 获取图像缩略图文件的路径
        /// </summary>
        public static string ImageThumbsPath => @"images\thumbs";

        /// <summary>
        /// 获取默认的头像文件名
        /// </summary>
        public static string DefaultAvatarFileName => "default-avatar.jpg";

        /// <summary>
        /// 获取默认图像文件名
        /// </summary>
        public static string DefaultImageFileName => "default-image.png";

        /// <summary>
        /// 获取文件路径
        /// </summary>
        public static string FileThumbsPath => @"Files\thumbs";
    }
}
