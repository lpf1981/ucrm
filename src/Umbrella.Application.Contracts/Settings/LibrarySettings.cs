namespace Umbrella.Settings
{
    public class LibrarySettings
    {
        /// <summary>
        /// 客户头像的图片大小（如果启用）
        /// </summary>
        public int AvatarPictureSize { get; set; } = 1024;

        /// <summary>
        /// 目录页面上显示的产品图片拇指的图片大小（例如类别详细信息页面）
        /// </summary>
        public int ProductThumbPictureSize { get; set; }= 1024;

        /// <summary>
        /// 显示在产品详细信息页面上的主产品图片的图片大小
        /// </summary>
        public int ProductDetailsPictureSize { get; set; } = 1024;

        /// <summary>
        ///产品详细信息页面上显示的产品图片拇指的图片大小
        /// </summary>
        public int ProductThumbPictureSizeOnProductDetailsPage { get; set; } = 1024;

        /// <summary>
        /// 关联产品图片的图片大小
        /// </summary>
        public int AssociatedProductPictureSize { get; set; } = 1024;

        /// <summary>
        /// 导航图的图片大小
        /// </summary>
        public int CategoryThumbPictureSize { get; set; } = 1024;

        /// <summary>
        /// 制造商图片的图片大小
        /// </summary>
        public int ManufacturerThumbPictureSize { get; set; } = 1024;

        /// <summary>
        /// 供应商图片的图片大小
        /// </summary>
        public int VendorThumbPictureSize { get; set; } = 1024;

        /// <summary>
        /// 购物车页面上产品图片的图片大小
        /// </summary>
        public int CartThumbPictureSize { get; set; } = 1024;

        /// <summary>
        /// 小型购物车车箱产品图片尺寸
        /// </summary>
        public int MiniCartThumbPictureSize { get; set; } = 1024;

        /// <summary>
        /// 用于自动完成搜索框的产品图片的图片大小
        /// </summary>
        public int AutoCompleteSearchThumbPictureSize { get; set; } = 1024;

        /// <summary>
        /// 产品详细信息页上图像正方形的图片大小（与“图像正方形”属性类型一起使用
        /// </summary>
        public int ImageSquarePictureSize { get; set; } = 1024;

        /// <summary>
        /// 指示是否启用图片缩放的值
        /// </summary>
        public bool DefaultPictureZoomEnabled { get; set; }

        /// <summary>
        /// 允许的最大图片大小。如果上传一张更大的图片，那么它将被调整大小
        /// </summary>
        public int MaximumImageSize { get; set; } = 1024;

        /// <summary>
        /// 获取或设置用于图像生成的默认质量
        /// </summary>
        public int DefaultImageQuality { get; set; } = 1;    

        /// <summary>
        /// 图片缩略图，指定用于单个还是多个目录
        /// </summary>
        public bool MultipleThumbDirectories { get; set; }

        /// <summary>
        /// 导入产品时是否应使用哈希数据库函数来比较图片
        /// </summary>
        public bool ImportProductImagesUsingHash { get; set; }

        /// <summary>
        /// 缓存控制头
        /// </summary>
        /// <remarks>
        /// max-age=[seconds]     — 刷新的最长时间。与Expires类似，[seconds]是从请求到刷新的秒数
        /// s-maxage=[seconds]    — 共享缓存的最大刷新时间
        /// public                — 身份验证缓存标记成可缓存，如果需要HTTP身份验证，则响应自动是私有的
        /// private               — 允许在浏览器缓存.
        /// no-cache              — 不缓存
        /// no-store              — 缓存不保存副本
        /// must-revalidate       — 缓存只通过设定的时间过期（不用浏览器提供的过期）
        /// proxy-revalidate      — 必须从新校验（代理缓存）
        /// </remarks>
        public string AzureCacheControlHeader { get; set; }

        /// <summary>
        /// 否需要使用绝对图片路径
        /// </summary>
        public bool UseAbsoluteImagePath { get; set; }

        public string DefaultAvatarImageName { get; set; }

        public string DefaultImageName { get; set; }

        public bool ImagesStoreInDB { get; set; }
    }
}
