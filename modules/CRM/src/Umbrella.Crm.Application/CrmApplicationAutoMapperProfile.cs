using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using Umbrella.Crm.Customers;
using Umbrella.Crm.Finances;
using Umbrella.Crm.Products;
using Umbrella.Crm.Projects;
using Umbrella.Crm.Sales;
using Umbrella.Crm.System;

namespace Umbrella.Crm;

public class CrmApplicationAutoMapperProfile : Profile
{
    public CrmApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        #region Customers
        CreateMap<AttendanceBookDto, AttendanceBook>();
        CreateMap<AttendanceBook, AttendanceBookDto>();
        CreateMap<CreateAttendanceBookDto, AttendanceBook>();

        CreateMap<AttendanceSettingDto, AttendanceSetting>();
        CreateMap<AttendanceSetting, AttendanceSettingDto>();
        CreateMap<CreateAttendanceSettingDto, AttendanceSetting>();

        CreateMap<AuditDailyLogDto, AuditDailyLog>();
        CreateMap<AuditDailyLog, AuditDailyLogDto>();
        CreateMap<CreateAuditDailyLogDto, AuditDailyLog>();

        CreateMap<CommunicationRecordDto, CommunicationRecord>();
        CreateMap<CommunicationRecord, CommunicationRecordDto>();
        CreateMap<CreateCommunicationRecordDto, CommunicationRecord>();

        CreateMap<ContactBusinessDto, ContactBusiness>();
        CreateMap<ContactBusiness, ContactBusinessDto>();
        CreateMap<CreateContactBusinessDto, ContactBusiness>();

        CreateMap<ContactsInfoDto, ContactsInfo>();
        CreateMap<ContactsInfo, ContactsInfoDto>();
        CreateMap<CreateContactsInfoDto, ContactsInfo>();

        CreateMap<CustomerInfoDto, CustomerInfo>();
        CreateMap<CustomerInfo, CustomerInfoDto>();
        CreateMap<CreateCustomerInfoDto, CustomerInfo>();

        CreateMap<CustomerSharedDto, CustomerShared>();
        CreateMap<CustomerShared, CustomerSharedDto>();
        CreateMap<CreateCustomerSharedDto, CustomerShared>();

        CreateMap<DailyLogsDto, DailyLogs>();
        CreateMap<DailyLogs, DailyLogsDto>();
        CreateMap<CreateDailyLogsDto, DailyLogs>();

        CreateMap<PhoneBookDto, PhoneBook>();
        CreateMap<PhoneBook, PhoneBookDto>();
        CreateMap<CreatePhoneBookDto, PhoneBook>();

        CreateMap<PositionsDto, Positions>();
        CreateMap<Positions, PositionsDto>();
        CreateMap<CreatePositionsDto, Positions>();

        CreateMap<TaskReminderDto, TaskReminder>();
        CreateMap<TaskReminder, TaskReminderDto>();
        CreateMap<CreateTaskReminderDto, TaskReminder>();

        CreateMap<TasksDto, Tasks>();
        CreateMap<Tasks, TasksDto>();
        CreateMap<CreateTasksDto, Tasks>();

        CreateMap<WorkPlanDto, WorkPlan>();
        CreateMap<WorkPlan, WorkPlanDto>();
        CreateMap<CreateWorkPlanDto, WorkPlan>();

        CreateMap<WorkProcessDto, WorkProcess>();
        CreateMap<WorkProcess, WorkProcessDto>();
        CreateMap<CreateWorkProcessDto, WorkProcess>();

        CreateMap<WorkProcessLogsDto, WorkProcessLogs>();
        CreateMap<WorkProcessLogs, WorkProcessLogsDto>();
        CreateMap<CreateWorkProcessLogsDto, WorkProcessLogs>();

        CreateMap<WorkProcessTemplateDto, WorkProcessTemplate>();
        CreateMap<WorkProcessTemplate, WorkProcessTemplateDto>();
        CreateMap<CreateWorkProcessTemplateDto, WorkProcessTemplate>();
        #endregion

        #region Finances
        CreateMap<BillClassificationDto, BillClassification>();
        CreateMap<BillClassification, BillClassificationDto>();
        CreateMap<CreateBillClassificationDto, BillClassification>();

        CreateMap<ContractDto, Contract>();
        CreateMap<Contract, ContractDto>();
        CreateMap<CreateContractDto, Contract>();

        CreateMap<ContractAttachmentsDto, ContractAttachments>();
        CreateMap<ContractAttachments, ContractAttachmentsDto>();
        CreateMap<CreateContractAttachmentsDto, ContractAttachments>();

        CreateMap<ContractProductsDto, ContractProducts>();
        CreateMap<ContractProducts, ContractProductsDto>();
        CreateMap<CreateContractProductsDto, ContractProducts>();

        CreateMap<ReceiptsPlansDto, ReceiptsPlans>();
        CreateMap<ReceiptsPlans, ReceiptsPlansDto>();
        CreateMap<CreateReceiptsPlansDto, ReceiptsPlans>();

        CreateMap<ReceiptsRecordDto, ReceiptsRecord>();
        CreateMap<ReceiptsRecord, ReceiptsRecordDto>();
        CreateMap<CreateReceiptsRecordDto, ReceiptsRecord>();

        CreateMap<WaterBillsDto, WaterBills>();
        CreateMap<WaterBills, WaterBillsDto>();
        CreateMap<CreateWaterBillsDto, WaterBills>();
        #endregion

        #region Products
        CreateMap<ProductDto, Product>();
        CreateMap<Product, ProductDto>();
        CreateMap<CreateProductDto, Product>();

        CreateMap<ProductCategoryDto, ProductCategory>();
        CreateMap<ProductCategory, ProductCategoryDto>();
        CreateMap<CreateProductCategoryDto, ProductCategory>();
        #endregion

        #region Projects
        CreateMap<ProjectDocumentDto, ProjectDocument>();
        CreateMap<ProjectDocument, ProjectDocumentDto>();
        CreateMap<CreateProjectDocumentDto, ProjectDocument>();

        CreateMap<ProjectInfoDto, ProjectInfo>();
        CreateMap<ProjectInfo, ProjectInfoDto>();
        CreateMap<CreateProjectInfoDto, ProjectInfo>();

        CreateMap<ProjectItemsDto, ProjectItems>();
        CreateMap<ProjectItems, ProjectItemsDto>();
        CreateMap<CreateProjectItemsDto, ProjectItems>();

        CreateMap<ProjectModuleDto, ProjectModule>();
        CreateMap<ProjectModule, ProjectModuleDto>();
        CreateMap<CreateProjectModuleDto, ProjectModule>();

        CreateMap<ProjectTaskDto, ProjectTask>();
        CreateMap<ProjectTask, ProjectTaskDto>();
        CreateMap<CreateProjectTaskDto, ProjectTask>();

        CreateMap<ProjectTeamDto, ProjectTeam>();
        CreateMap<ProjectTeam, ProjectTeamDto>();
        CreateMap<CreateProjectTeamDto, ProjectTeam>();

        CreateMap<ProjectTeamMemberDto, ProjectTeamMember>();
        CreateMap<ProjectTeamMember, ProjectTeamMemberDto>();
        CreateMap<CreateProjectTeamMemberDto, ProjectTeamMember>();
        #endregion

        #region Sales
        CreateMap<ApplySalesOpportunitiesDto, ApplySalesOpportunities>();
        CreateMap<ApplySalesOpportunities, ApplySalesOpportunitiesDto>();
        CreateMap<CreateApplySalesOpportunitiesDto, ApplySalesOpportunities>();

        CreateMap<AssignSalesOpportunitiesDto, AssignSalesOpportunities>();
        CreateMap<AssignSalesOpportunities, AssignSalesOpportunitiesDto>();
        CreateMap<CreateAssignSalesOpportunitiesDto, AssignSalesOpportunities>();

        CreateMap<AuditRecordDto, AuditRecord>();
        CreateMap<AuditRecord, AuditRecordDto>();
        CreateMap<CreateAuditRecordDto, AuditRecord>();

        CreateMap<BusinessDto, Business>();
        CreateMap<Business, BusinessDto>();
        CreateMap<CreateBusinessDto, Business>();

        CreateMap<BusinessProductDto, BusinessProduct>();
        CreateMap<BusinessProduct, BusinessProductDto>();
        CreateMap<CreateBusinessProductDto, BusinessProduct>();

        CreateMap<BusinessStatusDto, BusinessStatus>();
        CreateMap<BusinessStatus, BusinessStatusDto>();
        CreateMap<CreateBusinessStatusDto, BusinessStatus>();

        CreateMap<BusinessStatusTypeDto, BusinessStatusType>();
        CreateMap<BusinessStatusType, BusinessStatusTypeDto>();
        CreateMap<CreateBusinessStatusTypeDto, BusinessStatusType>();

        CreateMap<CollectionPlanDto, CollectionPlan>();
        CreateMap<CollectionPlan, CollectionPlanDto>();
        CreateMap<CreateCollectionPlanDto, CollectionPlan>();

        CreateMap<DevelopmentPlanDto, DevelopmentPlan>();
        CreateMap<DevelopmentPlan, DevelopmentPlanDto>();
        CreateMap<CreateDevelopmentPlanDto, DevelopmentPlan>();

        CreateMap<FollowUpRecordDto, FollowUpRecord>()
             .ForMember(dest => dest.BusinessesIds, opt => opt.MapFrom(src => src.BusinessesIds == null ? null : string.Join(",", src.BusinessesIds)))
             .ForMember(dest => dest.ContactIds, opt => opt.MapFrom(src => src.ContactIds == null ? null : string.Join(",", src.ContactIds)));
        CreateMap<FollowUpRecord, FollowUpRecordDto>()
            .ForMember(dest => dest.BusinessesIds, opt => opt.MapFrom(src => src.BusinessesIds != null ? src.BusinessesIds.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() : new List<string>()))
            .ForMember(dest => dest.ContactIds, opt => opt.MapFrom(src => src.ContactIds != null ? src.ContactIds.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() : new List<string>()));
        CreateMap<CreateFollowUpRecordDto, FollowUpRecord>()
            .ForMember(dest => dest.BusinessesIds, opt => opt.MapFrom(src => src.BusinessesIds == null ? null : string.Join(",", src.BusinessesIds)))
            .ForMember(dest => dest.ContactIds, opt => opt.MapFrom(src => src.ContactIds == null ? null : string.Join(",", src.ContactIds)));

        CreateMap<OpportunitiesRelationshipDto, OpportunitiesRelationship>();
        CreateMap<OpportunitiesRelationship, OpportunitiesRelationshipDto>();
        CreateMap<CreateOpportunitiesRelationshipDto, OpportunitiesRelationship>();

        CreateMap<OpportunitiesTransferLogDto, OpportunitiesTransferLog>();
        CreateMap<OpportunitiesTransferLog, OpportunitiesTransferLogDto>();
        CreateMap<CreateOpportunitiesTransferLogDto, OpportunitiesTransferLog>();

        CreateMap<SalesOpportunitiesDto, SalesOpportunities>();
        CreateMap<SalesOpportunities, SalesOpportunitiesDto>();
        CreateMap<CreateSalesOpportunitiesDto, SalesOpportunities>();
        #endregion

        #region System
        CreateMap<CustomerConfigDto, CustomerConfig>()
            .ForMember(dest => dest.UserIds,opt => opt.MapFrom(src => src.UserIds != null ? string.Join(",", src.UserIds) : null))
            .ForMember(dest => dest.DeptIds, opt => opt.MapFrom(src => src.DeptIds != null ? string.Join(",", src.DeptIds) : null)); ;
        CreateMap<CustomerConfig, CustomerConfigDto>()
            .ForMember(dest => dest.UserIds,opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.UserIds)? src.UserIds.Split(',',StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToList(): new List<Guid>()))
            .ForMember(dest => dest.DeptIds, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.DeptIds) ? src.DeptIds.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToList() : new List<Guid>()));
        CreateMap<CreateCustomerConfigDto, CustomerConfig>()
            .ForMember(dest => dest.UserIds,opt => opt.MapFrom(src => src.UserIds != null ? string.Join(",", src.UserIds) : null))
            .ForMember(dest => dest.DeptIds, opt => opt.MapFrom(src => src.DeptIds != null ? string.Join(",", src.DeptIds) : null));

        CreateMap<OperateLogDto, OperateLog>();
        CreateMap<OperateLog, OperateLogDto>();
        CreateMap<CreateOperateLogDto, OperateLog>();
        #endregion
    }
}
