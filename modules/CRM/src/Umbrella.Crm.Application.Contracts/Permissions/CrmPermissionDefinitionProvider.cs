using Umbrella.Crm.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Permissions;

public class CrmPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(CrmPermissions.GroupName, L("Permission:Crm"));

        //收款计划
        GenerateReceivablePlanPermissions(context);
        //合同
        GenerateContractPermissions(context);
        GenerateCustomerPermissions(context);
    }

    private void GenerateReceivablePlanPermissions(IPermissionDefinitionContext context)
    {
        var crmGroup = context.GetGroup(CrmPermissions.GroupName);

        var financeManagement = crmGroup.GetPermissionOrNull(CrmPermissions.FinanceManagement.FinanceName);
        if (financeManagement == null)
        {
            financeManagement = crmGroup.AddPermission(CrmPermissions.FinanceManagement.FinanceName, L("Permission:FinanceManagement"));
        }
        financeManagement.AddChild(CrmPermissions.FinanceManagement.ReceivablePlanManagement.ReceivablePlanCreate, L("Finance:ReceivablePlanCreate"), multiTenancySide: MultiTenancySides.Tenant);

        financeManagement.AddChild(CrmPermissions.FinanceManagement.ReceivablePlanManagement.ReceivablePlanDelete, L("Finance:ReceivablePlanDelete"), multiTenancySide: MultiTenancySides.Tenant);

    }

    /// <summary>
    /// 生成合同
    /// </summary>
    /// <param name="context"></param>
    private void GenerateContractPermissions(IPermissionDefinitionContext context)
    {
        var crmGroup = context.GetGroup(CrmPermissions.GroupName);

        var financeManagement = crmGroup.GetPermissionOrNull(CrmPermissions.FinanceManagement.FinanceName);
        if (financeManagement == null)
        {
            financeManagement = crmGroup.AddPermission(CrmPermissions.FinanceManagement.FinanceName,L("Permission:FinanceManagement"));
        }
        financeManagement.AddChild(CrmPermissions.FinanceManagement.ContractManagement.ContractCreate, L("Finance:ContractCreate"), multiTenancySide: MultiTenancySides.Tenant);
    }

    /// <summary>
    /// 用户权限
    /// </summary>
    /// <param name="context"></param>
    private void GenerateCustomerPermissions(IPermissionDefinitionContext context)
    {
        var crmGroup = context.GetGroup(CrmPermissions.GroupName);

        var financeManagement = crmGroup.GetPermissionOrNull(CrmPermissions.CustomerName);
        if (financeManagement == null)
        {
            financeManagement = crmGroup.AddPermission(
                CrmPermissions.CustomerName,
                L("Permission:.CustomerManagement")
            );
        }
        //financeManagement.AddChild(CrmPermissions.Customer.CustomerLimitConfigQuery, L(".Customer:CustomerLimitConfigQuery"), multiTenancySide: MultiTenancySides.Tenant);

    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CrmResource>(name);
    }
}
