using Microsoft.EntityFrameworkCore;
using System;
using Volo.Abp.Identity;
using Volo.Abp.ObjectExtending;
using Volo.Abp.Threading;

namespace Umbrella.EntityFrameworkCore;

public static class UmbrellaEfCoreEntityExtensionMappings
{
    private static readonly OneTimeRunner OneTimeRunner = new OneTimeRunner();

    public static void Configure()
    {
        UmbrellaGlobalFeatureConfigurator.Configure();
        UmbrellaModuleExtensionConfigurator.Configure();

        OneTimeRunner.Run(() =>
        {
            /* You can configure extra properties for the
             * entities defined in the modules used by your application.
             *
             * This class can be used to map these extra properties to table fields in the database.
             *
             * USE THIS CLASS ONLY TO CONFIGURE EF CORE RELATED MAPPING.
             * USE UmbrellaModuleExtensionConfigurator CLASS (in the Domain.Shared project)
             * FOR A HIGH LEVEL API TO DEFINE EXTRA PROPERTIES TO ENTITIES OF THE USED MODULES
             *
             * Example: Map a property to a table field:

                 ObjectExtensionManager.Instance
                     .MapEfCoreProperty<IdentityUser, string>(
                         "MyProperty",
                         (entityBuilder, propertyBuilder) =>
                         {
                             propertyBuilder.HasMaxLength(128);
                         }
                     );

             * See the documentation for more:
             * https://docs.abp.io/en/abp/latest/Customizing-Application-Modules-Extending-Entities
             */

            ObjectExtensionManager.Instance
            .MapEfCoreProperty<OrganizationUnit, Guid?>("LeaderUserId", (entityBuilder, propertyBuilder) =>{ propertyBuilder.HasColumnName("LeaderUserId"); });

            ObjectExtensionManager.Instance
            .MapEfCoreProperty<OrganizationUnit, int?>("Status", (entityBuilder, propertyBuilder) => { propertyBuilder.HasColumnName("Status"); });

            ObjectExtensionManager.Instance.MapEfCoreProperty<OrganizationUnit, int?>("SortIndex", (entityBuilder, propertyBuilder) => { propertyBuilder.HasColumnName("SortIndex"); });

            ObjectExtensionManager.Instance
            .MapEfCoreProperty<OrganizationUnit, string?>("Phone", (entityBuilder, propertyBuilder) => { 
                propertyBuilder.HasColumnName("Phone");
                propertyBuilder.HasMaxLength(128);
            });
            ObjectExtensionManager.Instance
            .MapEfCoreProperty<OrganizationUnit, string?>("Email", (entityBuilder, propertyBuilder) => {
                propertyBuilder.HasColumnName("Email");
                propertyBuilder.HasMaxLength(128);
            });

            ObjectExtensionManager.Instance
            .MapEfCoreProperty<IdentityRole, string?>("Code", (entityBuilder, propertyBuilder) => { 
                propertyBuilder.HasColumnName("Code");
                propertyBuilder.HasMaxLength(128);
            });
            ObjectExtensionManager.Instance
            .MapEfCoreProperty<IdentityRole, int?>("SortIndex", (entityBuilder, propertyBuilder) => { 
                propertyBuilder.HasColumnName("SortIndex");
                propertyBuilder.IsRequired(false);});
                ObjectExtensionManager.Instance
            .MapEfCoreProperty<IdentityRole, string?>("Remark", (entityBuilder, propertyBuilder) => {
                propertyBuilder.HasColumnName("Remark");
                propertyBuilder.HasMaxLength(500);
            });


        });

    }

}
