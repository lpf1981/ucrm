using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using Umbrella.Directories;
using Umbrella.Library;
using Umbrella.Social;
using Umbrella.Systems;
using Umbrella.Tools;
using Umbrella.Users;
using Volo.Abp.AuditLogging;
using Volo.Abp.Data;
using Volo.Abp.Identity;

namespace Umbrella;

public class UmbrellaApplicationAutoMapperProfile : Profile
{
    public static List<string> SplitString(string menuIds)
    {
        return menuIds?.Split(',').Select(s => s.Trim()).ToList() ?? new List<string>();
    }
    public UmbrellaApplicationAutoMapperProfile()
    {
        CreateMap<AuditLog, AuditLogDto>()
            .ForMember(dest => dest.ExecutionTime,
                opt => opt.MapFrom(s => s.ExecutionTime.ToString("O")));
        CreateMap<AuditLogAction, AuditLogActionDto>()
            .ForMember(dest => dest.ExecutionTime,
                opt => opt.MapFrom(s => s.ExecutionTime.ToString("O")));

        CreateMap<EntityChange, EntityChangeDto>()
            .ForMember(dest => dest.ChangeTypeDescription,
                opt => opt.MapFrom(s => CommonHelper.GetEnumDescription(s.ChangeType)))
            .ForMember(dest => dest.ChangeTime,
                opt => opt.MapFrom(s => s.ChangeTime.ToString("O")));
        CreateMap<EntityPropertyChange, PagingEntityPropertyChangeOutput>();

        //CreateMap<IdentityUser, LoginOutputDto>()
        //    .ForMember(dest => dest.Token, opt => opt.Ignore());
        //CreateMap<IdentityUser, IdentityUserDto>();
        //CreateMap<IdentityUserCreateDto, IdentityUser>()
        //    .ForMember(idc=>idc.NormalizedEmail,opt=>opt.MapFrom(s=>string.IsNullOrEmpty(s.Email)?"TEST@TEST.COM": s.Email.ToUpper()))
        //    .ForMember(idc => idc.NormalizedUserName, opt => opt.MapFrom(s => string.IsNullOrEmpty(s.UserName)?s.PhoneNumber.ToUpper():s.UserName.ToUpper()));

        CreateMap<OrganizationUnit, OrganizationUnitDto>()
            .AfterMap((src, dest) =>
        {
            dest.Status = src.GetProperty<int?>("Status");
            dest.Phone = src.GetProperty<string>("Phone");
            dest.LeaderUserId =src.GetProperty<Guid?>("LeaderUserId");
            dest.Email = src.GetProperty<string>("Email");
            dest.SortIndex = src.GetProperty<int>("SortIndex");
        });
        CreateMap<OrganizationUnitDto, OrganizationUnit>()
            .AfterMap((src, dest) =>
        {
            dest.SetProperty("Status", src.Status);
            dest.SetProperty("Phone", src.Phone);
            dest.SetProperty("LeaderUserId", src.LeaderUserId);
            dest.SetProperty("Email",src.Email);
            dest.SetProperty("SortIndex",src.SortIndex);
        }); ;
        CreateMap<CreateOrganizationPostDto, OrganizationUnit>()
            .AfterMap((src, dest) =>
        {
            dest.SetProperty("Status", src.Status);
            dest.SetProperty("Phone", src.Phone);
            dest.SetProperty("LeaderUserId", src.LeaderUserId);
            dest.GetProperty("Email",src.Email);
            dest.GetProperty("SortIndex",src.SortIndex);
        });


        CreateMap<CreateOrganizationPostDto, OrganizationPost>();
        CreateMap<OrganizationPost, OrganizationPostDto>();

        CreateMap<IdentityUser, OrganizationUnitUserDto>();
        CreateMap<IdentityUser, OrganizationUnitMapUserDto>();

        CreateMap<IdentityRole, OrganizationUnitRoleDto>();
        CreateMap<IdentityRole, OrganizationUnitMapRoleDto>();
        CreateMap<IdentitySecurityLog, IdentitySecurityLogDto>();

        #region Directories
        CreateMap<AddressAttributeDto, AddressAttribute>();
        CreateMap<AddressAttribute, AddressAttributeDto>();
        CreateMap<CreateAddressAttributeDto, AddressAttribute>();

        CreateMap<AddressAttributeValueDto, AddressAttributeValue>();
        CreateMap<AddressAttributeValue, AddressAttributeValueDto>();
        CreateMap<CreateAddressAttributeValueDto, AddressAttributeValue>();

        CreateMap<AddressInfoDto, AddressInfo>();
        CreateMap<AddressInfo, AddressInfoDto>();
        CreateMap<CreateAddressInfoDto, AddressInfo>();

        CreateMap<AdvertisementDto, Advertisement>();
        CreateMap<Advertisement, AdvertisementDto>();
        CreateMap<CreateAdvertisementDto, Advertisement>();

        CreateMap<AdvertisementDto, Advertisement>();
        CreateMap<Advertisement, AdvertisementDto>();
        CreateMap<CreateAdvertisementDto, Advertisement>();

        //CreateMap<AdvertPositionDto, AdvertPosition>();
        //CreateMap<AdvertPosition, AdvertPositionDto>();
        //CreateMap<CreateAdvertPositionDto, AdvertPosition>();

        CreateMap<CountryRegionDto, CountryRegion>();
        CreateMap<CountryRegion, CountryRegionDto>();
        CreateMap<CreateCountryRegionDto, CountryRegion>();

        CreateMap<GenericAttributeDto, GenericAttribute>();
        CreateMap<GenericAttribute, GenericAttributeDto>();
        CreateMap<CreateGenericAttributeDto, GenericAttribute>();

        CreateMap<GenericAttributeValueDto, GenericAttributeValue>();
        CreateMap<GenericAttributeValue, GenericAttributeValueDto>();
        CreateMap<CreateGenericAttributeValueDto, GenericAttributeValue>();

        CreateMap<MeasureDimensionDto, MeasureDimension>();
        CreateMap<MeasureDimension, MeasureDimensionDto>();
        CreateMap<CreateMeasureDimensionDto, MeasureDimension>();

        CreateMap<MeasureWeightDto, MeasureWeight>();
        CreateMap<MeasureWeight, MeasureWeightDto>();
        CreateMap<CreateMeasureWeightDto, MeasureWeight>();
        #endregion

        #region Systems
        CreateMap<DictionaryDataDto, DictionaryData>();
        CreateMap<DictionaryData, DictionaryDataDto>();
        CreateMap<CreateDictionaryDataDto, DictionaryData>();

        CreateMap<DictionaryTypeDto, DictionaryType>();
        CreateMap<DictionaryType, DictionaryTypeDto>();
        CreateMap<CreateDictionaryTypeDto, DictionaryType>();

        CreateMap<MenusDto, Menus>();
        CreateMap<Menus, MenusDto>();
        CreateMap<CreateMenusDto, Menus>();

        CreateMap<RoleMenuDto, RoleMenu>();
        CreateMap<RoleMenu, RoleMenuDto>();
        CreateMap<CreateRoleMenuDto, RoleMenu>();

        CreateMap<CreateRoleDto, IdentityRoleCreateDto>();

        //#region Templates
        //CreateMap<Template, TemplateDto>().ForMember(c => c.PreviewPicUrls, t => t.MapFrom(c => ConvertPicUrlsValues(c.PreviewPicUrls)));
        ////.ForMember(c => c.Property, t => t.MapFrom(c => JObject.Parse(c.Property)));
        //CreateMap<TemplateDto, Template>()
        //    .ForMember(c => c.PreviewPicUrls, t => t.MapFrom(c => string.Join(",", c.PreviewPicUrls)))
        //    .ForMember(c => c.Property, t => t.MapFrom(c => c.Property.ToString()));
        //CreateMap<CreateTemplateDto, Template>()
        //    .ForMember(c => c.PreviewPicUrls, t => t.MapFrom(c => string.Join(",", c.PreviewPicUrls)))
        //    .ForMember(c => c.Property, t => t.MapFrom(c => c.Property.ToList()));

        //CreateMap<TemplatePage, TemplatePageDto>();
        //CreateMap<TemplatePageDto, TemplatePage>();
        //CreateMap<CreateTemplatePageDto, TemplatePage>();

        //#endregion

        #endregion

        #region Social

        CreateMap<SocialClient, SocialClientDto>();
        CreateMap<SocialClientDto, SocialClient>();
        CreateMap<CreateSocialClientDto, SocialClient>();

        CreateMap<SocialUser, SocialUserDto>();
        CreateMap<SocialUserDto, SocialUser>();
        CreateMap<CreateSocialUserDto, SocialUser>();

        #endregion

        #region User
        CreateMap<ApplyRecordDto, ApplyRecord>();
        CreateMap<ApplyRecord, ApplyRecordDto>();

        CreateMap<BusinessCardDto, BusinessCard>();
        CreateMap<BusinessCard, BusinessCardDto>();
        CreateMap<CreateBusinessCardDto, BusinessCard>();

        CreateMap<BusinessCardRecordsDto, BusinessCardRecords>();
        CreateMap<BusinessCardRecords, BusinessCardRecordsDto>();
        CreateMap<CreateBusinessCardRecordsDto, BusinessCardRecords>();

        CreateMap<BusinessCardSharedDto, BusinessCardShared>();
        CreateMap<BusinessCardShared, BusinessCardSharedDto>();
        CreateMap<CreateBusinessCardSharedDto, BusinessCardShared>();

        CreateMap<CardCaseDto, CardCase>();
        CreateMap<CardCase, CardCaseDto>();
        CreateMap<CreateCardCaseDto, CardCase>();

        CreateMap<RewardPointsHistoryDto, RewardPointsHistory>();
        CreateMap<RewardPointsHistory, RewardPointsHistoryDto>();
        CreateMap<CreateRewardPointsHistoryDto, RewardPointsHistory>();

        CreateMap<AbpRoleDto, IdentityRole>()
            .ForMember(dest => dest.IsPublic, opt => opt.MapFrom(src => src.IsPublic == 1));

        CreateMap<IdentityRole, AbpRoleDto>()
            .ForMember(dest => dest.IsPublic, opt => opt.MapFrom(src => src.IsPublic ? 1 : 0));
        
        //CreateMap<StoreAuthorizationLogsDto, StoreAuthorizationLogs>();
        //CreateMap<StoreAuthorizationLogs, StoreAuthorizationLogsDto>();
        //CreateMap<CreateStoreAuthorizationLogsDto, StoreAuthorizationLogs>();

        //CreateMap<TenantExtendedDto, TenantExtended>();
        //CreateMap<TenantExtended, TenantExtendedDto>();
        //CreateMap<CreateTenantExtendedDto, TenantExtended>();


        CreateMap<TenantPackageDto, TenantPackage>()
             .ForMember(c => c.MenuIds, t => t.MapFrom(option => string.Join(",", option.MenuIds))); ;
        CreateMap<TenantPackage, TenantPackageDto>()
             .ForMember(c => c.MenuIds, t => t.MapFrom(option => SplitString(option.MenuIds))); 
        CreateMap<CreateTenantPackageDto, TenantPackage>()
            .ForMember(c => c.MenuIds, t => t.MapFrom(option => string.Join(",",option.MenuIds))) ;

        //CreateMap<UserBalanceHistoryDto, UserBalanceHistory>();
        //CreateMap<UserBalanceHistory, UserBalanceHistoryDto>();
        //CreateMap<CreateUserBalanceHistoryDto, UserBalanceHistory>();

        //CreateMap<UserBankCardDto, UserBankCard>();
        //CreateMap<UserBankCard, UserBankCardDto>();
        //CreateMap<CreateUserBankCardyDto, UserBankCard>();

        //CreateMap<UserCompamyInfoDto, UserCompamyInfo>();
        //CreateMap<UserCompamyInfo, UserCompamyInfoDto>();
        //CreateMap<CreateUserCompamyInfoDto, UserCompamyInfo>();

        //CreateMap<UserInformationDto, UserInformation>();
        //CreateMap<UserInformation, UserInformationDto>();
        //CreateMap<CreateUserInformationDto, UserInformation>();

        //CreateMap<UserInvoiceHistoryDto, UserInvoiceHistory>();
        //CreateMap<UserInvoiceHistory, UserInvoiceHistoryDto>();
        //CreateMap<CreateUserInvoiceHistoryDto, UserInvoiceHistory>();

        //CreateMap<UserToCashHistoryDto, UserToCashHistory>();
        //CreateMap<UserToCashHistory, UserToCashHistoryDto>();
        //CreateMap<CreateUserToCashHistoryDto, UserToCashHistory>();
        #endregion

        #region  Library
        CreateMap<Picture, PictureDto>();
        CreateMap<PictureDto, Picture>();
        CreateMap<CreatePictureDto, Picture>();

        // 属性值
        CreateMap<Download, DownloadDto>();
        CreateMap<CreateDownloadDto, Download>();
        CreateMap<DownloadDto, Download>();

        CreateMap<PictureBinaryDto, PictureBinary>();
        CreateMap<PictureBinary, PictureBinaryDto>();
        CreateMap<CreatePictureBinaryDto, PictureBinary>();


        CreateMap<Files, FilesDto>();
        CreateMap<FilesDto, Files>();
        CreateMap<CreateFilesDto, Files>();

        // 属性值
        CreateMap<FilesBinary, FilesBinaryDto>();
        CreateMap<CreateFilesBinaryDto, FilesBinary>();
        CreateMap<FilesBinaryDto, FilesBinary>();
        #endregion
    }

    //private List<string> ConvertPicUrlsValues(string? picUrlsValues)
    //{
    //    if (string.IsNullOrEmpty(picUrlsValues))
    //    {
    //        return new List<string>();
    //    }

    //    return picUrlsValues.Split(',')
    //        .ToList();
    //}
}
