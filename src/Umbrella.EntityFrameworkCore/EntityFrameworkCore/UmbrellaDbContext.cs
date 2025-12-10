using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using Umbrella.Directories;
using Umbrella.Systems;
using Umbrella.Users;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Umbrella.Library;
using Umbrella.Social;

namespace Umbrella.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class UmbrellaDbContext :
    AbpDbContext<UmbrellaDbContext>,
    ITenantManagementDbContext,
    IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */


    #region Entities from the modules

    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #region Directories
    public DbSet<AddressAttribute> AddressAttribute { get; set; }
    public DbSet<AddressAttributeValue> AddressAttributeValue { get; set; }
    public DbSet<AddressInfo> Address { get; set; }
    public DbSet<Advertisement> Advertisement { get; set; }
    public DbSet<AdvertPosition> AdvertPosition { get; set; }
    public DbSet<CountryRegion> CountryRegion { get; set; }
    public DbSet<MeasureDimension> MeasureDimension { get; set; }
    public DbSet<MeasureWeight> MeasureWeight { get; set; }
    #endregion

    #region Library
    public DbSet<Download> Download { get; set; }
    public DbSet<Files> Files { get; set; }
    public DbSet<FilesBinary> FilesBinary { get; set; }
    public DbSet<Picture> Picture { get; set; }
    public DbSet<PictureBinary> PictureBinary { get; set; }
    public DbSet<LibraryTemplates> LibraryTemplates { get; set; }
    #endregion

    #region Social
    public DbSet<SocialClient> SocialClient { get; set; }

    public DbSet<SocialUser> SocialUser { get; set; }

    public DbSet<SocialUserBind> SocialUserBind { get; set; }
    #endregion

    #region Systems
    public DbSet<DictionaryData> DataDictionary { get; set; }
    public DbSet<DictionaryType> DataDictionaryDetail { get; set; }
    public DbSet<Menus> Menus { get; set; }
    public DbSet<RoleMenu> RoleMenu { get; set; }
    public DbSet<OrganizationPost> OrganizationPost { get; set; }
    #endregion

    #region user
    public DbSet<ApplyRecord> ApplyRecord { get; set; }
    /// <summary>
    /// 名片
    /// </summary>
    public DbSet<BusinessCard> BusinessCard { get; set; }
    public DbSet<BusinessCardRecords> BusinessCardRecords { get; set; }
    /// <summary>
    /// 分享记录
    /// </summary>
    public DbSet<BusinessCardShared> BusinessCardShared { get; set; }
    /// <summary>
    /// 名片夹
    /// </summary>
    public DbSet<CardCase> CardCase { get; set; }
    public DbSet<RewardPointsHistory> RewardPointsHistory { get; set; }
    public DbSet<StoreAuthorizationLogs> StoreAuthorizationLogs { get; set; }
    public DbSet<TenantExtended> TenantExtended { get; set; }
    public DbSet<TenantPackage> TenantPackage { get; set; }
    public DbSet<UserBalanceHistory> UserBalanceHistory { get; set; }
    public DbSet<UserBankCard> UserBankCard { get; set; }
    public DbSet<UserCompamyInfo> UserCompamyInfo { get; set; }
    public DbSet<UserInformation> UserInformation { get; set; }
    public DbSet<UserInvoiceHistory> UserInvoiceHistory { get; set; }
    public DbSet<UserToCashHistory> UserToCashHistory { get; set; }

    ///// <summary>
    ///// 模版
    ///// </summary>
    //public DbSet<Template> Template { get; set; }

    ///// <summary>
    ///// 模版页面
    ///// </summary>
    //public DbSet<TemplatePage> TemplatePage { get; set; }
    #endregion

    #endregion

    public UmbrellaDbContext(DbContextOptions<UmbrellaDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureBlobStoring();

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(UmbrellaConsts.DbTablePrefix + "YourEntities", UmbrellaConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});

        builder.Entity<IdentityRole>(b =>
        {
            b.ConfigureExtraProperties(); //非常重要
        });
    }
}
