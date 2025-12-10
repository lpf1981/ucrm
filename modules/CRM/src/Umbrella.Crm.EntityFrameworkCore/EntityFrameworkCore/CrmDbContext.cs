using Microsoft.EntityFrameworkCore;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Finances;
using Umbrella.Crm.Products;
using Umbrella.Crm.Projects;
using Umbrella.Crm.Sales;
using Umbrella.Crm.System;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Umbrella.Crm.EntityFrameworkCore;

[ConnectionStringName(CrmDbProperties.ConnectionStringName)]
public class CrmDbContext : AbpDbContext<CrmDbContext>
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */
    #region Entities from the modules

    #region Customers
    public DbSet<AttendanceBook> AttendanceBook { get; set; }
    public DbSet<AttendanceSetting> AttendanceSetting { get; set; }
    public DbSet<AuditDailyLog> AuditDailyLog { get; set; }
    public DbSet<CommunicationRecord> CommunicationRecord { get; set; }
    public DbSet<ContactBusiness> ContactBusiness { get; set; }
    public DbSet<ContactsInfo> ContactsInfo { get; set; }
    public DbSet<CustomerInfo> CustomerInfo { get; set; }
    public DbSet<CustomerShared> CustomerShared { get; set; }
    public DbSet<DailyLogs> DailyLogs { get; set; }
    public DbSet<PhoneBook> PhoneBook { get; set; }
    public DbSet<Positions> Positions { get; set; }
    public DbSet<TaskReminder> TaskReminder { get; set; }
    public DbSet<Tasks> Tasks { get; set; }
    public DbSet<WorkPlan> WorkPlan { get; set; }
    public DbSet<WorkProcess> WorkProcess { get; set; }
    public DbSet<WorkProcessLogs> WorkProcessLogs { get; set; }
    public DbSet<WorkProcessTemplate> WorkProcessTemplate { get; set; }
    #endregion

    #region Finances
    public DbSet<BillClassification> BillClassification { get; set; }
    public DbSet<Contract> Contract { get; set; }
    public DbSet<ContractAttachments> ContractAttachments { get; set; }
    public DbSet<ContractProducts> ContractProducts { get; set; }
    public DbSet<ReceiptsPlans> ReceiptsPlans { get; set; }
    public DbSet<ReceiptsRecord> ReceiptsRecord { get; set; }
    public DbSet<WaterBills> WaterBills { get; set; }
    #endregion

    #region Products
    public DbSet<Product> Product { get; set; }
    public DbSet<ProductCategory> ProductCategory { get; set; }
    #endregion

    #region Projects
    public DbSet<ProjectDocument> ProjectDocument { get; set; }
    public DbSet<ProjectInfo> ProjectInfo { get; set; }
    public DbSet<ProjectItems> ProjectItems { get; set; }
    public DbSet<ProjectModule> ProjectModule { get; set; }
    public DbSet<ProjectTask> ProjectTask { get; set; }
    public DbSet<ProjectTeam> ProjectTeam { get; set; }
    public DbSet<ProjectTeamMember> ProjectTeamMember { get; set; }
    #endregion

    #region Sales
    public DbSet<ApplySalesOpportunities> ApplySalesOpportunities { get; set; }
    public DbSet<AssignSalesOpportunities> AssignSalesOpportunities { get; set; }
    public DbSet<AuditRecord> AuditRecord { get; set; }
    public DbSet<Business> Business { get; set; }
    public DbSet<BusinessProduct> BusinessProduct { get; set; }
    public DbSet<BusinessStatus> BusinessStatus { get; set; }
    public DbSet<BusinessStatusType> BusinessStatusType { get; set; }
    public DbSet<CollectionPlan> CollectionPlan { get; set; }
    public DbSet<DevelopmentPlan> DevelopmentPlan { get; set; }
    public DbSet<FollowUpRecord> FollowUpRecord { get; set; }
    public DbSet<OpportunitiesRelationship> OpportunitiesRelationship { get; set; }
    public DbSet<OpportunitiesTransferLog> OpportunitiesTransferLog { get; set; }
    public DbSet<SalesOpportunities> SalesOpportunities { get; set; }
    #endregion

    #region System
    public DbSet<CustomerConfig> CustomerConfig { get; set; }
    public DbSet<OperateLog> OperateLog { get; set; }
    #endregion

    #endregion

    public CrmDbContext(DbContextOptions<CrmDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureCrm();
    }
}
