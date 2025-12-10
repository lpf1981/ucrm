using System.Diagnostics;
using Volo.Abp.Reflection;

namespace Umbrella.Crm.Permissions;

public class CrmPermissions
{
    public const string GroupName = "crm";
    
    public const string CustomerName = "crm.customer";
    public const string ClueName = "crm.clue";
    public static class FinanceManagement
    {
        public const string FinanceName = "crm.finance";
        public static class ReceivablePlanManagement
        {
            public const string ReceivablePlanCreate = "crm:receivable-plan:create";
            public const string ReceivablePlanDelete = "crm:receivable-plan:delete";
            public const string ReceivablePlanExport = "crm:receivable-plan:export";
            public const string ReceivablePlanQuery = "crm:receivable-plan:query";
            public const string ReceivablePlanUpdate = "crm:receivable-plan:update";
        }

        public static class ContractManagement
        {
            public const string ContractCreate = "crm:contract:create";
            public const string ContractUpdate = "crm:contract:update";
            public const string ContractDelete = "crm:contract:delete";
            public const string ContractQuery = "crm:contract:query";
        }

        public static class ReceivableManagement
        {
            public const string ReceivableDelete = "crm:receivable:delete";
            public const string ReceivableCreate = "crm:receivable:create";
            public const string ReceivableExport = "crm:receivable:export";
            public const string ReceivableUpdate = "crm:receivable:update";
            public const string ReceivableQuery = "crm:receivable:query";
        }

    }

    public static class ClueManagement
    {
        public const string ClueDelete = "crm:clue:delete";
        public const string ClueQuery = "crm:clue:query";
        public const string ClueExport = "crm:clue:export";
        public const string ClueCreate = "crm:clue:create";
        public const string ClueUpdate = "crm:clue:update";

        public const string BusinessUpdate = "crm:business:update";
        public const string BusinessDelete = "crm:business:delete";
        public const string BusinessCreate = "crm:business:create";
        public const string BusinessQuery = "crm:business:query";
        public const string BusinessExport = "crm:business:export";

        public const string BusinessStatusCreate = "crm:business-status:create";
        public const string BusinessStatusUpdate = "crm:business-status:update";
        public const string BusinessStatusDelete = "crm:business-status:delete";


        public const string ContactQuery = "crm:contact:query";
        public const string ContactUpdate = "crm:contact:update";
        public const string ContactExport = "crm:contact:export";
        public const string ContactDelete = "crm:contact:delete";
        public const string ContactCreate = "crm:contact:create";
    }

    public static class CustomerManagement
    {
        public const string CustomerLimitConfigQuery = "crm:customer-limit-config:query";
        public const string CustomerLimitConfigExport = "crm:customer-limit-config:export";
        public const string CustomerLimitConfigUpdate = "crm:customer-limit-config:update";
        public const string CustomerLimitConfigDelete = "crm:customer-limit-config:delete";
        public const string CustomerLimitConfigCreate = "crm:customer-limit-config:create";

        public const string CustomerPoolConfigUpdate = "crm:customer-pool-config:update";
        

        public const string CustomerUpdate = "crm:customer:update";
        public const string CustomerQuery = "crm:customer:query";
        public const string CustomerDelete = "crm:customer:delete";
        public const string CustomerCreate = "crm:customer:create";
        public const string CustomerExport = "crm:customer:export";
    }

    public static string[] GetAll()
    {
        return ReflectionHelper.GetPublicConstantsRecursively(typeof(CrmPermissions));
    }
}
