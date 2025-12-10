using Umbrella.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;
using static Umbrella.Permissions.UmbrellaPermissions;
using static Umbrella.Permissions.UmbrellaPermissions.MemberManagement;
using static Umbrella.Permissions.UmbrellaPermissions.MessageManagement;
using static Umbrella.Permissions.UmbrellaPermissions.PermissionsManagement;
using static Umbrella.Permissions.UmbrellaPermissions.SystemManagement;

namespace Umbrella.Permissions;

public class UmbrellaPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var umbrellaGroup = context.AddGroup(UmbrellaPermissions.GroupName, L("Permission:Umbrella"));
        //系统用户管理
        SystemUserManage(context);
        //系统权限
        SystemManagementPermissions(context, umbrellaGroup);
        //邮箱管理
        PermissionsManagement(context, umbrellaGroup);
        //消息管理
        GenerateMessagePermissions(context, umbrellaGroup);
        //用户
        GenerateMemberPermissions(context, umbrellaGroup);
    }
    private void SystemUserManage(IPermissionDefinitionContext context)
    {
        var abpIdentityGroup = context.GetGroup(IdentityPermissions.GroupName);
        //用户
        var userManagement = abpIdentityGroup.GetPermissionOrNull(IdentityPermissions.Users.Default);
        userManagement.AddChild(UserManagement.UserEnable, L("System:Enable"), multiTenancySide: MultiTenancySides.Both);
        userManagement.AddChild(UserManagement.UserExport, L("System:Export"), multiTenancySide: MultiTenancySides.Both);
        userManagement.AddChild(UserManagement.UserImport, L("System:Import"), multiTenancySide: MultiTenancySides.Both);
        userManagement.AddChild(UserManagement.UserUpdatePassword, L("System:UpdatePassword"), multiTenancySide: MultiTenancySides.Both);
        //用户组
        var rolesPermission = abpIdentityGroup.GetPermissionOrNull(IdentityPermissions.Roles.Default);
        rolesPermission.AddChild(RoleManagement.RoleQuery, L("System:RoleQuery"));
        rolesPermission.AddChild(RoleManagement.RoleExport, L("System:RoleExport"));
        rolesPermission.AddChild(RoleManagement.AssignUserRole, L("System:AssignUserRole"));
        rolesPermission.AddChild(RoleManagement.AssignUserData, L("System:AssignUserData"));

        //租户
        var tenantGroup = context.GetGroup(TenantManagementPermissions.GroupName);
        // 取租户默认权限
        var tenantPermission = tenantGroup.GetPermissionOrNull(TenantManagementPermissions.Tenants.Default);
        tenantPermission.AddChild(TenantManagement.TenantQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Host);
        tenantPermission.AddChild(TenantManagement.TenantExport, L("System:Export"), multiTenancySide: MultiTenancySides.Host);

        var tenantPackage = tenantGroup.AddPermission(TenantPackageName, L("Permission:SystemManagement"), multiTenancySide: MultiTenancySides.Host);
        tenantPackage.AddChild(TenantManagement.TenantPackageCreate, L("System:TenantPackageCreate"), multiTenancySide: MultiTenancySides.Host);
        tenantPackage.AddChild(TenantManagement.TenantPackageDelete, L("System:TenantPackageDelete"), multiTenancySide: MultiTenancySides.Host);
        tenantPackage.AddChild(TenantManagement.TenantPackageQuery, L("System:TenantPackageQuery"), multiTenancySide: MultiTenancySides.Host);
        tenantPackage.AddChild(TenantManagement.TenantPackageUpdate, L("System:TenantPackageUpdate"), multiTenancySide: MultiTenancySides.Host);

        //岗位
        #region OrganizationUnitManagement
        var organizationUnit = abpIdentityGroup.AddPermission(OrganizationUnitName, L("Permission:OrganizationUnitManagement"), multiTenancySide: MultiTenancySides.Both);

        organizationUnit.AddChild(OrganizationUnitManagement.OrganizationCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Both);
        organizationUnit.AddChild(OrganizationUnitManagement.OrganizationUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Both);
        organizationUnit.AddChild(OrganizationUnitManagement.OrganizationDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Both);
        organizationUnit.AddChild(OrganizationUnitManagement.OrganizationQuery, L("System:List"), multiTenancySide: MultiTenancySides.Both);
        organizationUnit.AddChild(OrganizationUnitManagement.OrganizationExport, L("System:Export"), multiTenancySide: MultiTenancySides.Both);

        var organizationPost = abpIdentityGroup.AddPermission(OrganizationPostName, L("Permission:OrganizationPostManagement"), multiTenancySide: MultiTenancySides.Both);
        organizationPost.AddChild(OrganizationUnitManagement.PostQueryUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Both);
        organizationPost.AddChild(OrganizationUnitManagement.PostQueryExport, L("System:Export"), multiTenancySide: MultiTenancySides.Both);
        organizationPost.AddChild(OrganizationUnitManagement.PostQueryQuery, L("System:List"), multiTenancySide: MultiTenancySides.Both);
        organizationPost.AddChild(OrganizationUnitManagement.PostQueryCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Both);
        organizationPost.AddChild(OrganizationUnitManagement.PostQueryDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Both);
        #endregion
        //部门

    }
    /// <summary>
    /// 系统权限
    /// </summary>
    /// <param name="context"></param>
    private void SystemManagementPermissions(IPermissionDefinitionContext context, PermissionGroupDefinition umbrellaGroup)
    {
        var systemManagement = umbrellaGroup.AddPermission(UmbrellaPermissions.SystemManagementKey, L("Permission:SystemManagement"), multiTenancySide: MultiTenancySides.Both);

        #region logs
        var logsManagement = systemManagement.AddChild(LogName, L("System:LogsManagement"), multiTenancySide: MultiTenancySides.Both);

        var LoginLogManage = logsManagement.AddChild(LogManagement.LoginLogManage, L("System:LoginLogManage"), multiTenancySide: MultiTenancySides.Both);
        LoginLogManage.AddChild(LogManagement.LoginLogExport, L("System:LoginLogExport"), multiTenancySide: MultiTenancySides.Both);
        LoginLogManage.AddChild(LogManagement.LoginLogQuery, L("System:LoginLogQuery"), multiTenancySide: MultiTenancySides.Both);

        var mailLogManage = logsManagement.AddChild(LogManagement.MailLogManage, L("System:MailLogManage"), multiTenancySide: MultiTenancySides.Both);
        mailLogManage.AddChild(LogManagement.MailLogExport, L("System:MailLogExport"), multiTenancySide: MultiTenancySides.Both);
        mailLogManage.AddChild(LogManagement.MailLogQuery, L("System:MailLogQuery"), multiTenancySide: MultiTenancySides.Both);

        var operateLog = logsManagement.AddChild(LogManagement.OperateLogManage, L("System:OperateLogManage"), multiTenancySide: MultiTenancySides.Both);
        operateLog.AddChild(LogManagement.OperateLogExport, L("System:OperateLogExport"), multiTenancySide: MultiTenancySides.Both);
        operateLog.AddChild(LogManagement.OperateLogQuery, L("System:OperateLogQuery"), multiTenancySide: MultiTenancySides.Both);
        #endregion

        #region menu
        var menuManagement = systemManagement.AddChild(MenuName, L("System:MenuManagement"), multiTenancySide: MultiTenancySides.Host);
        menuManagement.AddChild(MenuManagement.MenuCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Host);
        menuManagement.AddChild(MenuManagement.MenuDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Host);
        menuManagement.AddChild(MenuManagement.MenuQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Host);
        menuManagement.AddChild(MenuManagement.MenuUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Host);
        #endregion

        #region errorcode
        var errCodeManagement = systemManagement.AddChild(ErrorCodeName, L("System:ErrorCodeManagement"), multiTenancySide: MultiTenancySides.Host);
        errCodeManagement.AddChild(ErrorCodeManagement.ErrorCodeCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Host);
        errCodeManagement.AddChild(ErrorCodeManagement.ErrorCodeDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Host);
        errCodeManagement.AddChild(ErrorCodeManagement.ErrorCodeQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Host);
        errCodeManagement.AddChild(ErrorCodeManagement.ErrorCodeUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Host);
        #endregion

        #region SensitiveWord
        var sensitiveWordManagement = systemManagement.AddChild(SensitiveWordName, L("System:SensitiveWordManagement"), multiTenancySide: MultiTenancySides.Host);
        errCodeManagement.AddChild(SensitiveWordManagement.SensitiveWordCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Host);
        errCodeManagement.AddChild(SensitiveWordManagement.SensitiveWordExport, L("System:Export"), multiTenancySide: MultiTenancySides.Host);
        errCodeManagement.AddChild(SensitiveWordManagement.SensitiveWordQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Host);
        errCodeManagement.AddChild(SensitiveWordManagement.SensitiveWordUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Host);
        #endregion

        #region Dictionary
        var dictionaryManagement = systemManagement.AddChild(DictionaryName, L("System:DictionaryManagement"), multiTenancySide: MultiTenancySides.Host);
        dictionaryManagement.AddChild(DictionaryManagement.DictionaryCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Host);
        dictionaryManagement.AddChild(DictionaryManagement.DictionaryDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Host);
        dictionaryManagement.AddChild(DictionaryManagement.DictionaryQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Host);
        dictionaryManagement.AddChild(DictionaryManagement.DictionaryUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Host);

        #endregion

        #region SocialClient
        var socialClientManagement = systemManagement.AddChild(SocialClientName, L("System:SocialClientManagement"), multiTenancySide: MultiTenancySides.Host);
        socialClientManagement.AddChild(SocialClientManagement.SocialClientCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Host);
        socialClientManagement.AddChild(SocialClientManagement.SocialClientDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Host);
        socialClientManagement.AddChild(SocialClientManagement.SocialClientQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Host);
        socialClientManagement.AddChild(SocialClientManagement.SocialClientUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Host);
        #endregion

    }


    /// <summary>
    /// 权限
    /// </summary>
    /// <param name="context"></param>
    private void PermissionsManagement(IPermissionDefinitionContext context, PermissionGroupDefinition umbrellaGroup)
    {
        var permissionsManagement = umbrellaGroup.AddPermission(UmbrellaPermissions.PermissionsManagementKey, L("Permission:PermissionsManagement"), multiTenancySide: MultiTenancySides.Both);
        #region Oauth
        var oauthManagement = permissionsManagement.AddChild(OauthName, L("System:OauthManagement"), multiTenancySide: MultiTenancySides.Host);
        oauthManagement.AddChild(OauthManagement.Oauth2ClientQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Host);
        oauthManagement.AddChild(OauthManagement.Oauth2ClientCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Host);
        oauthManagement.AddChild(OauthManagement.Oauth2ClientDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Host);
        oauthManagement.AddChild(OauthManagement.Oauth2ClientUpdate, L("System:Export"), multiTenancySide: MultiTenancySides.Host);
        oauthManagement.AddChild(OauthManagement.Oauth2TokenPage, L("System:GetTokenPage"), multiTenancySide: MultiTenancySides.Host);
        #endregion
    }

    /// <summary>
    /// 消息中心
    /// </summary>
    /// <param name="context"></param>
    /// <param name="umbrellaGroup"></param>
    private void GenerateMessagePermissions(IPermissionDefinitionContext context, PermissionGroupDefinition umbrellaGroup)
    {
        var messageManagement = umbrellaGroup.AddPermission(UmbrellaPermissions.MessageManagementKey, L("Permission:MessageManagement"), multiTenancySide: MultiTenancySides.Both);

        #region Sms
        var smsManagement = messageManagement.AddChild(SmsName, L("System:SmsManagement"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsExport, L("System:Export"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsLogQuery, L("System:LogQuery"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsSendSms, L("System:SendSms"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Both);

        smsManagement.AddChild(SmsManagement.SmsChannelQuery, L("System:ChannelQuery"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsChannelCreate, L("System:ChannelCreate"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsChannelDelete, L("System:ChannelDelete"), multiTenancySide: MultiTenancySides.Both);
        smsManagement.AddChild(SmsManagement.SmsChannelUpdate, L("System:ChannelUpdate"), multiTenancySide: MultiTenancySides.Both);
        #endregion

        #region Mail

        var mailManagement = messageManagement.AddChild(MailName, L("System:MailManagement"), multiTenancySide: MultiTenancySides.Both);
        mailManagement.AddChild(MailManagement.MailCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Both);
        mailManagement.AddChild(MailManagement.MailDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Both);
        mailManagement.AddChild(MailManagement.MailQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Both);
        mailManagement.AddChild(MailManagement.MailUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Both);

        mailManagement.AddChild(MailManagement.MailTemplateCreate, L("System:TemplateCreate"), multiTenancySide: MultiTenancySides.Both);
        mailManagement.AddChild(MailManagement.MailTemplateDelete, L("System:TemplateDelete"), multiTenancySide: MultiTenancySides.Both);
        mailManagement.AddChild(MailManagement.MailTemplateQuery, L("System:TemplateQuery"), multiTenancySide: MultiTenancySides.Both);
        mailManagement.AddChild(MailManagement.MailTemplateSendMail, L("System:SendMail"), multiTenancySide: MultiTenancySides.Both);
        mailManagement.AddChild(MailManagement.MailTemplateUpdate, L("System:TemplateUpdate"), multiTenancySide: MultiTenancySides.Both);
        #endregion

        #region Notice

        var noticeManagement = messageManagement.AddChild(NoticeName, L("System:NoticeManagement"), multiTenancySide: MultiTenancySides.Both);
        noticeManagement.AddChild(NoticeManagement.NoticeCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Both);
        noticeManagement.AddChild(NoticeManagement.NoticeDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Both);
        noticeManagement.AddChild(NoticeManagement.NoticeQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Both);
        noticeManagement.AddChild(NoticeManagement.NoticeUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Both);

        noticeManagement.AddChild(NoticeManagement.NoticeMessageQuery, L("System:MessageQuery"), multiTenancySide: MultiTenancySides.Both);
        noticeManagement.AddChild(NoticeManagement.NoticeTemplateCreate, L("System:TemplateCreate"), multiTenancySide: MultiTenancySides.Both);
        noticeManagement.AddChild(NoticeManagement.NoticeTemplateDelete, L("System:TemplateDelete"), multiTenancySide: MultiTenancySides.Both);
        noticeManagement.AddChild(NoticeManagement.NoticeTemplateQuery, L("System:TemplateQuery"), multiTenancySide: MultiTenancySides.Both);
        noticeManagement.AddChild(NoticeManagement.NoticeTemplateSendNotify, L("System:SendNotify"), multiTenancySide: MultiTenancySides.Both);
        noticeManagement.AddChild(NoticeManagement.NoticeTemplateUpdate, L("System:TemplateUpdate"), multiTenancySide: MultiTenancySides.Both);
        #endregion
    }

    /// <summary>
    /// 客户
    /// </summary>
    /// <param name="context"></param>
    private void GenerateMemberPermissions(IPermissionDefinitionContext context, PermissionGroupDefinition umbrellaGroup)
    {
        var memberManagement = umbrellaGroup.AddPermission(MemberManagementKey, L("Permission:MemberManagement"), multiTenancySide: MultiTenancySides.Both);

        #region  MemberLevel
        var levelManagement = memberManagement.AddChild(MemberLevelName, L("System:MemberLevelManagement"), multiTenancySide: MultiTenancySides.Both);

        levelManagement.AddChild(MemberLevelManagement.LevelUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Both);
        levelManagement.AddChild(MemberLevelManagement.LevelCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Both);
        levelManagement.AddChild(MemberLevelManagement.LevelQuery, L("System:Query"), multiTenancySide: MultiTenancySides.Both);
        #endregion

        #region Group
        var groupManagement = memberManagement.AddChild(MemberGroupName, L("System:MemberGrouplManagement"), multiTenancySide: MultiTenancySides.Both);
        groupManagement.AddChild(MemberGroupManagement.GroupDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Both);
        groupManagement.AddChild(MemberGroupManagement.GroupUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Both);
        groupManagement.AddChild(MemberGroupManagement.GroupCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Both);
        groupManagement.AddChild(MemberGroupManagement.GroupQuery, L("System:List"), multiTenancySide: MultiTenancySides.Both);
        #endregion

        #region Tag

        var tagManagement = memberManagement.AddChild(MemberTagName, L("System:MemberGrouplManagement"), multiTenancySide: MultiTenancySides.Both);

        tagManagement.AddChild(MemberTagManagement.TagDelete, L("System:Delete"), multiTenancySide: MultiTenancySides.Both);
        tagManagement.AddChild(MemberTagManagement.TagUpdate, L("System:Update"), multiTenancySide: MultiTenancySides.Both);
        tagManagement.AddChild(MemberTagManagement.TagCreate, L("System:Create"), multiTenancySide: MultiTenancySides.Both);
        tagManagement.AddChild(MemberTagManagement.TagQuery, L("System:List"), multiTenancySide: MultiTenancySides.Both);
        #endregion
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<UmbrellaResource>(name);
    }
}
