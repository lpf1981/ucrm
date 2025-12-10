using Volo.Abp.Identity;

namespace Umbrella;

public static class UmbrellaConsts
{
    public const string DbTablePrefix = "App";

    public const string DbSchema = null;
    public const int DefaultPageCount = 100;
    public const string AdminEmailDefaultValue = IdentityDataSeedContributor.AdminEmailDefaultValue;
    public const string AdminPasswordDefaultValue = IdentityDataSeedContributor.AdminPasswordDefaultValue;

    /// <summary>
    /// Cookies名称
    /// </summary>
    public const string DefaultCookieName = "Umbrella.HttpApi.Host";
    public const string AddressAttributeControlName = "address_attribute_{0}";


}
