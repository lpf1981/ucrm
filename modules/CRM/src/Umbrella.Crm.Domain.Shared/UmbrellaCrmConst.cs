using System;

namespace Umbrella.Crm;

public static class UmbrellaCrmConst
{
    public const string CacheKey = "Crm";
    public static int CacheMinutes
    {
        get
        {
            return Random.Shared.Next(30, 720);
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public static string CONTRACT_NO_PREFIX = "HT";

    /// <summary>
    /// 
    /// </summary>
    public static string RECEIVABLE_PREFIX = "HK";

    public const string RemoteServiceName = "Crm";

    public const string ModuleName = "crm";

    #region Customers
    public static class AttendanceBookConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.AttendanceBook:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.AttendanceBook:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.AttendanceBook:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.AttendanceBook:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.AttendanceBook:TagList";
    }

    public static class CustomersConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers:TagList";
    }


    public static class AttendanceSettingConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.AttendanceSetting:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.AttendanceSetting:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.AttendanceSetting:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.AttendanceSetting:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.AttendanceSetting:TagList";
    }

    public static class CommunicationRecordConst
    {
        /// <summary>
        /// 电话记录
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.CommunicationRecord:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.CommunicationRecord:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.CommunicationRecord:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.CommunicationRecord:Tag:{id}";

        public static string TagList => $"Umbrella.Crm.Customers.CommunicationRecord:TagList";
    }

    public static class ContactBusinessConst
    {
        /// <summary>
        /// 联系人与商机的关联
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.ContactBusiness:GetAsync_{id}";
        public static string CacheKeyByCondition(string key) => $"Umbrella.Crm.Customers.ContactBusiness:Condition_{key}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.ContactBusiness:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.ContactBusiness:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.ContactBusiness:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.ContactBusiness:TagList";
    }

    public static class ContactsInfoConst
    {
        /// <summary>
        /// 联系人
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.ContactsInfo:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.ContactsInfo:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.ContactsInfo:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.ContactsInfo:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.ContactsInfo:TagList";
    }

    public static class CustomerInfoConst
    {
        /// <summary>
        /// 客户信息
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.CustomerInfo:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.CustomerInfo:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.CustomerInfo:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.CustomerInfo:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.CustomerInfo:TagList";
    }

    public static class DailyLogsConst
    {
        /// <summary>
        /// 工作日报
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.DailyLogs:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.DailyLogs:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.DailyLogs:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.DailyLogs:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.DailyLogs:TagList";
    }

    public static class PhoneBookConst
    {
        /// <summary>
        /// 通讯录
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.PhoneBook:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.PhoneBook:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.PhoneBook:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.PhoneBook:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.PhoneBook:TagList";
    }

    public static class PositionsConst
    {
        /// <summary>
        /// 通讯录
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.Positions:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.Positions:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.Positions:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.Positions:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.Positions:TagList";
    }

    public static class TasksConst
    {
        /// <summary>
        /// 任务
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.Tasks:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.Tasks:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.Tasks:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.Tasks:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.Tasks:TagList";
    }

    public static class TaskReminderConst
    {
        /// <summary>
        /// 任务
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.TaskReminder:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.TaskReminder:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.TaskReminder:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.TaskReminder:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.TaskReminder:TagList";
    }

    public static class WorkPlanConst
    {
        /// <summary>
        /// 工作计划
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.WorkPlan:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.WorkPlan:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.WorkPlan:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.WorkPlan:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.WorkPlan:TagList";
    }

    public static class WorkProcessLogsConst
    {
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.WorkProcessLogs:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.WorkProcessLogs:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.WorkProcessLogs:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.WorkProcessLogs:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.WorkProcessLogs:TagList";
    }

    public static class WorkProcessConst
    {
        /// <summary>
        /// 工作进度
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.WorkProcess:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.WorkProcess:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.WorkProcess:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.WorkProcess:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.WorkProcess:TagList";
    }

    public static class WorkProcessTemplateConst
    {
        /// <summary>
        /// 工作进度
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Customers.WorkProcessTemplate:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Customers.WorkProcessTemplate:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Customers.WorkProcessTemplate:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Customers.WorkProcessTemplate:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Customers.WorkProcessTemplate:TagList";
    }


    #endregion

    #region Finances

    public static class ContractConst
    {
        /// <summary>
        /// 工作进度
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Finances.Contract:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Finances.Contract:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Finances.Contract:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Finances.Contract:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Finances.Contract:TagList";
    }

    public static class ReceiptsPlansConst
    {
        /// <summary>
        /// 回款计划
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Finances.ReceiptsPlans:GetAsync_{id}";
        public static string CacheKeyByCondition(string key) => $"Umbrella.Crm.Finances.ReceiptsPlans:Condition_{key}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Finances.ReceiptsPlans:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Finances.ReceiptsPlans:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Finances.ReceiptsPlans:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Finances.ReceiptsPlans:TagList";
    }

    public static class ReceiptsRecordConst
    {
        /// <summary>
        /// 回款计划
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Finances.ReceiptsRecord:GetAsync_{id}";
        public static string CacheKeyByCondition(string key) => $"Umbrella.Crm.Finances.ReceiptsRecord:Condition_{key}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Finances.ReceiptsRecord:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Finances.ReceiptsRecord:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Finances.ReceiptsRecord:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Finances.ReceiptsRecord:TagList";
    }

    public static class AuditDailyLogConst
    {
        /// <summary>
        /// 回款计划
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Finances.AuditDailyLog:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Finances.AuditDailyLog:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Finances.AuditDailyLog:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Finances.AuditDailyLog:Tag:{id}";
        public static string TagListByCondition(string key) => $"Umbrella.Crm.Finances.AuditDailyLog:TagList:{key}";
        public static string TagList => $"Umbrella.Crm.Finances.AuditDailyLog:TagList";
    }

    public static class BillClassificationConst
    {
        /// <summary>
        /// 回款计划
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Finances.BillClassification:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Finances.BillClassification:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Finances.BillClassification:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Finances.BillClassification:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Finances.BillClassification:TagList";
    }

    public static class ContractProductsConst
    {
        /// <summary>
        /// 合同关联产品
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Finances.ContractProducts:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Finances.ContractProducts:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Finances.ContractProducts:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Finances.ContractProducts:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Finances.ContractProducts:TagList";
    }

    public static class WaterBillsConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Finances.WaterBills:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Finances.WaterBills:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Finances.WaterBills:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Finances.WaterBills:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Finances.WaterBills:TagList";
    }

    #endregion

    #region Products

    public static class ProductCategoryConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.ProductCategory:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProductCategory:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProductCategory:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.ProductCategory:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.ProductCategory:TagList";
    }

    public static class ProductConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.Product:GetAsync_{id}";
        public static string CacheKeyByCondition(string key) => $"Umbrella.Crm.Products.Product:Condition_{key}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.Product:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.Product:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.Product:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.Product:TagList";
    }

    #endregion

    #region Projects

    public static class ProjectDocumentConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.ProjectDocument:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectDocument:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectDocument:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.ProjectDocument:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.ProjectDocument:TagList";
    }

    public static class ProjectInfoConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.ProjectInfo:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectInfo:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectInfo:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.ProjectInfo:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.ProjectInfo:TagList";
    }

    public static class ProjectItemsConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.ProjectItems:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectItems:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectItems:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.ProjectItems:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.ProjectItems:TagList";
    }

    public static class ProjectModuleConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.ProjectModule:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectModule:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectModule:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.ProjectModule:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.ProjectModule:TagList";
    }

    public static class ProjectTaskConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.ProjectTask:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectTask:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectTask:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.ProjectTask:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.ProjectTask:TagList";
    }

    public static class ProjectTeamMemberConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.ProjectTeamMember:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectTeamMember:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectTeamMember:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.ProjectTeamMember:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.ProjectTeamMember:TagList";
    }

    public static class ProjectTeamConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.ProjectTeam:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectTeam:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.ProjectTeam:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.ProjectTeam:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.ProjectTeam:TagList";
    }

    #endregion

    #region Sales

    public static class ApplySalesOpportunitiesConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.ApplySalesOpportunities:GetAsync_{id}";
        public static string CacheKeyByCondition(string key) => $"Umbrella.Crm.Products.ApplySalesOpportunities:Condition_{key}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.ApplySalesOpportunities:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.ApplySalesOpportunities:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.ApplySalesOpportunities:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.ApplySalesOpportunities:TagList";
    }

    public static class AssignSalesOpportunitiesConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.AssignSalesOpportunities:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.AssignSalesOpportunities:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.AssignSalesOpportunities:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.AssignSalesOpportunities:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.AssignSalesOpportunities:TagList";
    }

    public static class AuditRecordConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.AuditRecord:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.AuditRecord:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.AuditRecord:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.AuditRecord:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.AuditRecord:TagList";
    }

    public static class BusinessProductConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.BusinessProduct:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.BusinessProduct:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.BusinessProduct:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.BusinessProduct:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.BusinessProduct:TagList";
    }

    public static class BusinessConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.Business:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.Business:Paged_{paramHash}";
        public static string SimpleListCacheKey(string paramHash) => $"Umbrella.Crm.Products.Business:SimpleListCacheKey_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.Business:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.Business:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.Business:TagList";
    }

    public static class BusinessStatusConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.BusinessStatus:GetAsync_{id}";
        public static string CacheKeyByCondition(string key) => $"Umbrella.Crm.Products.BusinessStatus:Condition_{key}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.BusinessStatus:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.BusinessStatus:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.BusinessStatus:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.BusinessStatus:TagList";
    }

    public static class BusinessStatusTypeConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.BusinessStatusType:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.BusinessStatusType:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.BusinessStatusType:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.BusinessStatusType:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.BusinessStatusType:TagList";
    }

    public static class CollectionPlanConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.CollectionPlan:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.CollectionPlan:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.CollectionPlan:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.CollectionPlan:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.CollectionPlan:TagList";
    }

    public static class DevelopmentPlanConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.DevelopmentPlan:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.DevelopmentPlan:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.DevelopmentPlan:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.DevelopmentPlan:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.DevelopmentPlan:TagList";
    }

    public static class FollowUpRecordConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.FollowUpRecord:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.FollowUpRecord:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.FollowUpRecord:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.FollowUpRecord:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.FollowUpRecord:TagList";
    }

    public static class OpportunitiesRelationshipConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.OpportunitiesRelationship:GetAsync_{id}";
        public static string CacheKeyByCondition(string key) => $"Umbrella.Crm.Products.OpportunitiesRelationship:Condition_{key}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.OpportunitiesRelationship:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.OpportunitiesRelationship:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.OpportunitiesRelationship:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.OpportunitiesRelationship:TagList";
    }

    public static class OpportunitiesTransferLogConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.OpportunitiesTransferLog:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.OpportunitiesTransferLog:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.OpportunitiesTransferLog:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.OpportunitiesTransferLog:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.OpportunitiesTransferLog:TagList";
    }

    public static class SalesOpportunitiesConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Products.SalesOpportunities:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Products.SalesOpportunities:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Products.SalesOpportunities:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Products.SalesOpportunities:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Products.SalesOpportunities:TagList";
    }

    #endregion

    #region Systems

    public static class CustomerConfigConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Systems.CustomerConfig:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Systems.CustomerConfig:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Systems.CustomerConfig:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Systems.CustomerConfig:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Systems.CustomerConfig:TagList";
    }

    public static class OperateLogConst
    {
        /// <summary>
        /// 
        /// </summary>
        public static string CacheKey(Guid id) => $"Umbrella.Crm.Systems.OperateLog:GetAsync_{id}";
        public static string PagedCacheKey(string paramHash) => $"Umbrella.Crm.Systems.OperateLog:Paged_{paramHash}";
        public static string ListCacheKey(string paramHash) => $"Umbrella.Crm.Systems.OperateLog:List_{paramHash}";
        public static string Tag(Guid id) => $"Umbrella.Crm.Systems.OperateLog:Tag:{id}";
        public static string TagList => $"Umbrella.Crm.Systems.OperateLog:TagList";
    }

    #endregion
}
