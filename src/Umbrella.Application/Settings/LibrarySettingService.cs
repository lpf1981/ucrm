using Volo.Abp.DependencyInjection;
using Volo.Abp.Settings;
using Newtonsoft.Json;
using Volo.Abp.SettingManagement;
using System.Threading.Tasks;

namespace Umbrella.Settings
{
    /// <summary>
    /// 资源配置信息
    /// </summary>
    public class LibrarySettingService : ITransientDependency
    {
        #region Fields
        private readonly GlobalSettingManagementProvider _settingDefinitionManager;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="settingManager">配置信息管理</param>
        public LibrarySettingService(
            GlobalSettingManagementProvider settingDefinitionManager)
        {
            _settingDefinitionManager = settingDefinitionManager;
        }
        #endregion

        #region Methods

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <returns>返回配置信息</returns>
        public virtual async Task<LibrarySettings> GetLibrarySettings()
        {
            var definition = new SettingDefinition("Library");
            var settingDefinition =await _settingDefinitionManager.GetOrNullAsync(definition, "LibrarySettings");
            if (settingDefinition == null)
            {
                return new LibrarySettings();
            }
            else
            {
                return JsonConvert.DeserializeObject<LibrarySettings>(settingDefinition);
            }
            //var settings = new LibrarySettings
            //{
            //    AvatarPictureSize =await _settingProvider.GetAsync<int>(LibrarySettingNames.AvatarPictureSize),
            //    ProductThumbPictureSize = await _settingProvider.GetAsync<int>(LibrarySettingNames.ProductThumbPictureSize),
            //    ProductDetailsPictureSize =await _settingProvider.GetAsync<int>(LibrarySettingNames.ProductDetailsPictureSize),
            //    ProductThumbPictureSizeOnProductDetailsPage = await _settingProvider.GetAsync<int>(LibrarySettingNames.ProductThumbPictureSizeOnProductDetailsPage),
            //    AssociatedProductPictureSize = await _settingProvider.GetAsync<int>(LibrarySettingNames.AssociatedProductPictureSize),
            //    CategoryThumbPictureSize = await _settingProvider.GetAsync<int>(LibrarySettingNames.CategoryThumbPictureSize),
            //    ManufacturerThumbPictureSize =await _settingProvider.GetAsync<int>(LibrarySettingNames.ManufacturerThumbPictureSize),
            //    VendorThumbPictureSize = await _settingProvider.GetAsync<int>(LibrarySettingNames.VendorThumbPictureSize),
            //    CartThumbPictureSize = await _settingProvider.GetAsync<int>(LibrarySettingNames.CartThumbPictureSize),
            //    MiniCartThumbPictureSize =await _settingProvider.GetAsync<int>(LibrarySettingNames.MiniCartThumbPictureSize),
            //    AutoCompleteSearchThumbPictureSize =await _settingProvider.GetAsync<int>(LibrarySettingNames.AutoCompleteSearchThumbPictureSize),
            //    ImageSquarePictureSize =await _settingProvider.GetAsync<int>(LibrarySettingNames.ImageSquarePictureSize),
            //    DefaultPictureZoomEnabled =await _settingProvider.GetAsync<bool>(LibrarySettingNames.DefaultPictureZoomEnabled),
            //    MaximumImageSize =await _settingProvider.GetAsync<int>(LibrarySettingNames.MaximumImageSize),
            //    DefaultImageQuality = await _settingProvider.GetAsync<int>(LibrarySettingNames.DefaultImageQuality),
            //    MultipleThumbDirectories =await _settingProvider.GetAsync<bool>(LibrarySettingNames.MultipleThumbDirectories),
            //    ImportProductImagesUsingHash =await _settingProvider.GetAsync<bool>(LibrarySettingNames.ImportProductImagesUsingHash),
            //    AzureCacheControlHeader =await _settingProvider.GetOrNullAsync(LibrarySettingNames.AzureCacheControlHeader),
            //    UseAbsoluteImagePath =await _settingProvider.GetAsync<bool>(LibrarySettingNames.UseAbsoluteImagePath),
            //    DefaultAvatarImageName =await _settingProvider.GetOrNullAsync(LibrarySettingNames.DefaultAvatarImageName),
            //    DefaultImageName =await _settingProvider.GetOrNullAsync(LibrarySettingNames.DefaultImageName),
            //    ImagesStoreInDB =await _settingProvider.GetAsync<bool>(LibrarySettingNames.ImagesStoreInDB),
            //};
            //return settings;
        }

        #region Update Settings

        /// <summary>
        /// 跟新配置
        /// </summary>
        /// <param name="input">配置信息</param>
        public virtual async Task UpdateLibrarySettings(LibrarySettings input)
        {
            var definition = new SettingDefinition("Library");
            string value = JsonConvert.SerializeObject(input);
            await _settingDefinitionManager.SetAsync(definition, value, "LibrarySettings");
            //_globalSettingValueProvider.ChangeSettingForApplication(LibrarySettingNames.AvatarPictureSize, input.AvatarPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.ProductThumbPictureSize, input.ProductThumbPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.ProductDetailsPictureSize, input.ProductDetailsPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.ProductThumbPictureSizeOnProductDetailsPage, input.ProductThumbPictureSizeOnProductDetailsPage.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.AssociatedProductPictureSize, input.AssociatedProductPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.CategoryThumbPictureSize, input.CategoryThumbPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.ManufacturerThumbPictureSize, input.ManufacturerThumbPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.VendorThumbPictureSize, input.VendorThumbPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.CartThumbPictureSize, input.CartThumbPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.MiniCartThumbPictureSize, input.MiniCartThumbPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.AutoCompleteSearchThumbPictureSize, input.AutoCompleteSearchThumbPictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.ImageSquarePictureSize, input.ImageSquarePictureSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.DefaultPictureZoomEnabled, input.DefaultPictureZoomEnabled.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.MaximumImageSize, input.MaximumImageSize.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.DefaultImageQuality, input.DefaultImageQuality.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.MultipleThumbDirectories, input.MultipleThumbDirectories.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.ImportProductImagesUsingHash, input.ImportProductImagesUsingHash.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.AzureCacheControlHeader, input.AzureCacheControlHeader.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.UseAbsoluteImagePath, input.UseAbsoluteImagePath.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.DefaultAvatarImageName, input.DefaultAvatarImageName.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.DefaultImageName, input.DefaultImageName.ToString(CultureInfo.InvariantCulture));
            // _settingManager.ChangeSettingForApplication(LibrarySettingNames.ImagesStoreInDB, input.ImagesStoreInDB.ToString(CultureInfo.InvariantCulture));
        }

        #endregion

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="key">key</param>
        /// <param name="value">值</param>
        public virtual void UpdateSingleSettings(string key, string value)
        {
             //_settingManager.ChangeSettingForApplication(key, value);
        }

        #endregion
    }
}
