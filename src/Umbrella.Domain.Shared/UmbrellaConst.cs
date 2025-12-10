using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella
{
    public class UmbrellaConst
    {
        public const string CacheKey = "Core";

        public static int CacheMinutes
        {
            get
            {
                return Random.Shared.Next(15, 720);
            }
        }

        #region Directories

        public static class AddressAttributeConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Directories.AddressAttribute:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Directories.AddressAttribute:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Directories.AddressAttribute:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Directories.AddressAttribute:Tag:{id}";
            public static string TagList => $"Umbrella.Directories.AddressAttribute:TagList";
        }

        public static class AddressAttributeValueConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Directories.AddressAttributeValue:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Directories.AddressAttributeValue:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Directories.AddressAttributeValue:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Directories.AddressAttributeValue:Tag:{id}";
            public static string TagList => $"Umbrella.Directories.AddressAttributeValue:TagList";
        }

        public static class AddressInfoConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Directories.AddressInfo:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Directories.AddressInfo:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Directories.AddressInfo:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Directories.AddressInfo:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Directories.AddressInfo:Tag:{id}";
            public static string TagList => $"Umbrella.Directories.AddressInfo:TagList";
        }

        public static class AdvertisementConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Directories.Advertisement:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Directories.Advertisement:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Directories.Advertisement:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Directories.Advertisement:Tag:{id}";
            public static string TagList => $"Umbrella.Directories.Advertisement:TagList";
        }

        public static class CountryRegionConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Directories.CountryRegion:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Directories.CountryRegion:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Directories.CountryRegion:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Directories.CountryRegion:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Directories.CountryRegion:Tag:{id}";
            public static string TagList => $"Umbrella.Directories.CountryRegion:TagList";
        }

        public static class MeasureDimensionConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Directories.MeasureDimension:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Directories.MeasureDimension:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Directories.MeasureDimension:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Directories.MeasureDimension:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Directories.MeasureDimension:Tag:{id}";
            public static string TagList => $"Umbrella.Directories.MeasureDimension:TagList";
        }

        public static class MeasureWeightConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Directories.MeasureWeight:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Directories.MeasureWeight:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Directories.MeasureWeight:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Directories.MeasureWeight:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Directories.MeasureWeight:Tag:{id}";
            public static string TagList => $"Umbrella.Directories.MeasureWeight:TagList";
        }

        public static class UserAddressMappingConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Directories.UserAddressMapping:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Directories.UserAddressMapping:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Directories.UserAddressMapping:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Directories.UserAddressMapping:Tag:{id}";
            public static string TagList => $"Umbrella.Directories.UserAddressMapping:TagList";
        }

        #endregion

        #region Social

        public static class SocialClientConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Social.SocialClient:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Directories.SocialClient:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Social.SocialClient:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Social.SocialClient:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Social.SocialClient:Tag:{id}";
            public static string TagList => $"Umbrella.Social.SocialClient:TagList";
        }

        public static class SocialUserBindConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Social.SocialUserBind:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Directories.SocialUserBind:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Social.SocialUserBind:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Social.SocialUserBind:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Social.SocialUserBind:Tag:{id}";
            public static string TagList => $"Umbrella.Social.SocialUserBind:TagList";
        }

        public static class SocialUserConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Social.SocialUser:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Directories.SocialUser:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Social.SocialUser:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Social.SocialUser:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Social.SocialUser:Tag:{id}";
            public static string TagList => $"Umbrella.Social.SocialUser:TagList";
        }

        #endregion

        #region Systems

        public static class DictionaryDataConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Systems.DictionaryData:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Systems.DictionaryData:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Systems.DictionaryData:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Systems.DictionaryData:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Systems.DictionaryData:Tag:{id}";
            public static string TagList => $"Umbrella.Systems.DictionaryData:TagList";
        }

        public static class DictionaryTypeConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Systems.DictionaryType:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Systems.DictionaryType:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Systems.DictionaryType:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Systems.DictionaryType:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Systems.DictionaryType:Tag:{id}";
            public static string TagList => $"Umbrella.Systems.DictionaryType:TagList";
        }

        public static class MenusConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Systems.Menus:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Systems.Menus:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Systems.Menus:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Systems.Menus:Tag:{id}";
            public static string TagList => $"Umbrella.Systems.Menus:TagList";
        }

        public static class OrganizationPostConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Systems.OrganizationPost:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Systems.OrganizationPost:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Systems.OrganizationPost:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Systems.OrganizationPost:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Systems.OrganizationPost:Tag:{id}";
            public static string TagList => $"Umbrella.Systems.OrganizationPost:TagList";
        }

        public static class RoleMenuConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Systems.RoleMenu:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Systems.RoleMenu:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Systems.RoleMenu:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Systems.RoleMenu:Tag:{id}";
            public static string TagList => $"Umbrella.Systems.RoleMenu:TagList";
        }

        #endregion

        #region Templates
        public static class TemplatePageConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Templates.TemplatePage:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Templates.TemplatePage:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Templates.TemplatePage:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Templates.TemplatePage:Tag:{id}";
            public static string TagList => $"Umbrella.Templates.TemplatePage:TagList";
        }

        public static class TemplateConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Templates.Template:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Systems.Template:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Templates.Template:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Templates.Template:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Templates.Template:Tag:{id}";
            public static string TagList => $"Umbrella.Templates.Template:TagList";
        }

        #endregion

        #region Users

        public static class ApplyRecordConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.ApplyRecord:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.ApplyRecord:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.ApplyRecord:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.ApplyRecord:Tag:{id}";
            public static string TagList => $"Umbrella.Users.ApplyRecord:TagList";
        }

        public static class BusinessCardRecordsConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.BusinessCardRecords:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Users.BusinessCardRecords:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.BusinessCardRecords:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.BusinessCardRecords:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.BusinessCardRecords:Tag:{id}";
            public static string TagList => $"Umbrella.Users.BusinessCardRecords:TagList";
        }

        public static class BusinessCardConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.BusinessCard:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Users.BusinessCard:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.BusinessCard:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.BusinessCard:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.BusinessCard:Tag:{id}";
            public static string TagList => $"Umbrella.Users.BusinessCard:TagList";
        }

        public static class BusinessCardSharedConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.BusinessCardShared:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Users.BusinessCardShared:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.BusinessCardShared:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.BusinessCardShared:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.BusinessCardShared:Tag:{id}";
            public static string TagList => $"Umbrella.Users.BusinessCardShared:TagList";
        }

        public static class CardCaseConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.CardCase:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.CardCase:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.CardCase:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.CardCase:Tag:{id}";
            public static string TagList => $"Umbrella.Users.CardCase:TagList";
        }

        public static class RewardPointsHistoryConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.RewardPointsHistory:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.RewardPointsHistory:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.RewardPointsHistory:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.RewardPointsHistory:Tag:{id}";
            public static string TagList => $"Umbrella.Users.RewardPointsHistory:TagList";
        }

        public static class IdentityRoleConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.IdentityRole:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.IdentityRole:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.IdentityRole:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.IdentityRole:Tag:{id}";
            public static string TagList => $"Umbrella.Users.IdentityRole:TagList";
        }

        public static class ServiceConversationConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.ServiceConversation:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.ServiceConversation:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.ServiceConversation:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.ServiceConversation:Tag:{id}";
            public static string TagList => $"Umbrella.Users.ServiceConversation:TagList";
        }

        public static class ServiceMessageConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.ServiceMessage:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.ServiceMessage:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.ServiceMessage:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.ServiceMessage:Tag:{id}";
            public static string TagList => $"Umbrella.Users.ServiceMessage:TagList";
        }
        public static class TenantConst {
            public static string CacheKey(Guid id) => $"Umbrella.Users.Tenant:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Users.Tenant:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.Tenant:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.Tenant:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.Tenant:Tag:{id}";
            public static string TagList => $"Umbrella.Users.Tenant:TagList";
        }
        public static class TenantExtendedConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.TenantExtended:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Users.TenantExtended:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.TenantExtended:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.TenantExtended:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.TenantExtended:Tag:{id}";
            public static string TagList => $"Umbrella.Users.TenantExtended:TagList";
        }

        public static class TenantPackageConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.TenantPackage:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Users.TenantPackage:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.TenantPackage:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.TenantPackage:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.TenantPackage:Tag:{id}";
            public static string TagList => $"Umbrella.Users.TenantPackage:TagList";
        }

        public static class UserExperienceRecordConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.UserExperienceRecord:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.UserExperienceRecord:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.UserExperienceRecord:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.UserExperienceRecord:Tag:{id}";
            public static string TagList => $"Umbrella.Users.UserExperienceRecord:TagList";
        }

        public static class UserInformationConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.UserInformation:GetAsync_{id}";
            public static string CacheKeyByCondition(string key) => $"Umbrella.Users.UserInformation:Condition_{key}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.UserInformation:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.UserInformation:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.UserInformation:Tag:{id}";
            public static string TagList => $"Umbrella.Users.UserInformation:TagList";
        }

        public static class UserLevelRecordConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.UserLevelRecord:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.UserLevelRecord:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.UserLevelRecord:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.UserLevelRecord:Tag:{id}";
            public static string TagList => $"Umbrella.Users.UserLevelRecord:TagList";
        }

        public static class UserLevelConst
        {
            public static string CacheKey(Guid id) => $"Umbrella.Users.UserLevel:GetAsync_{id}";
            public static string PagedCacheKey(string paramHash) => $"Umbrella.Users.UserLevel:Paged_{paramHash}";
            public static string ListCacheKey(string paramHash) => $"Umbrella.Users.UserLevel:List_{paramHash}";
            public static string Tag(Guid id) => $"Umbrella.Users.UserLevel:Tag:{id}";
            public static string TagList => $"Umbrella.Users.UserLevel:TagList";
        }
        
        #endregion
    }
}
