namespace Umbrella.Permissions;

public static class UmbrellaPermissions
{
    public const string GroupName = "Umbrella";
    public const string SystemManagementKey = "umbrella.system";
    public const string PermissionsManagementKey = "umbrella.permissions";
    public const string MessageManagementKey = "umbrella.message";
    public const string MemberManagementKey = "umbrella.member";

    public static class SystemManagement
    {
        
        public const string LogName = "system:logs";
        public const string MenuName = "system:menus";  
        public const string ErrorCodeName = "system:errorcode";
        public const string SensitiveWordName = "system:sensitiveword";     
        public const string OrganizationUnitName = "system.dept";
        public const string OrganizationPostName = "system.post";
        public const string DictionaryName = "system.dic";
        public const string UserName = "system.user";
        public const string SocialClientName = "system.socialclient";

        public static class LogManagement
        {
            public const string MailLogManage = "system:mail-log:manage";
            public const string MailLogQuery = "system:mail-log:query";
            public const string MailLogExport = "system:sms-log:export";

            public const string LoginLogManage = "system:login-log:manage";
            public const string LoginLogQuery = "system:login-log:query";
            public const string LoginLogExport = "system:login-log:export";

            public const string OperateLogManage = "system:operate-log:manage";
            public const string OperateLogExport = "system:operate-log:export";
            public const string OperateLogQuery = "system:operate-log:query";
        }

        public static class MenuManagement
        {
            public const string MenuUpdate = "system:menu:update";
            public const string MenuQuery = "system:menu:query";
            public const string MenuCreate = "system:menu:create";
            public const string MenuDelete = "system:menu:delete";
        }

        public static class ErrorCodeManagement
        {
            public const string ErrorCodeCreate = "system:error-code:create";
            public const string ErrorCodeDelete = "system:error-code:delete";
            public const string ErrorCodeQuery = "system:error-code:query";
            public const string ErrorCodeUpdate = "system:error-code:update";
            public const string ErrorCodeExport = "system:error-code:export";
        }

        public static class SensitiveWordManagement
        {
            public const string SensitiveWordQuery = "system:sensitive-word:query";
            public const string SensitiveWordUpdate = "system:sensitive-word:update";
            public const string SensitiveWordDelete = "system:sensitive-word:delete";
            public const string SensitiveWordExport = "system:sensitive-word:export";
            public const string SensitiveWordCreate = "system:sensitive-word:create";

        }

        public static class OrganizationUnitManagement
        {
            public const string OrganizationCreate = "system:dept:create";
            public const string OrganizationUpdate = "system:dept:update";
            public const string OrganizationQuery = "system:dept:query";
            public const string OrganizationDelete = "system:dept:delete";
            public const string OrganizationExport = "system:dict:export";

            public const string PostQueryUpdate = "system:post:update";
            public const string PostQueryExport = "system:post:export";
            public const string PostQueryQuery = "system:post:query";
            public const string PostQueryCreate = "system:post:create";
            public const string PostQueryDelete = "system:post:delete";

        }

        public static class DictionaryManagement
        {

            public const string DictionaryCreate = "system:dict:create";
            public const string DictionaryDelete = "system:dict:delete";
            public const string DictionaryQuery = "system:dict:query";
            public const string DictionaryUpdate = "system:dict:update";
        }


        public const string StatisticsQuery = "statistics:member:query";

        public static class SocialClientManagement {
            public const string SocialClientQuery = "system:social-client:query";
            public const string SocialClientCreate = "system:social-client:create";
            public const string SocialClientUpdate = "system:social-client:update";
            public const string SocialClientDelete = "system:social-client:delete";
            public const string SocialUserQuery = "system:social-user:query";
        }

        public static class UserManagement
        {
            public const string UserExport = "AbpIdentity.Users.Export";
            public const string UserQuery = "AbpIdentity.Users.Query";
            public const string UserUpdatePassword = "AbpIdentity.Users.UpdatePassword";
            public const string UserImport = "AbpIdentity.Users.Import";
            public const string UserEnable = "AbpIdentity.Users.Enable";
        }

    }

    public static class PermissionsManagement
    {
        public const string TenantPackageName = "system:tenant-package";
        public const string OauthName = "system:oauth";
        public const string RoleName = "system:role";
        public const string PermissionName = "system:permission";

        public static class TenantManagement
        {
            public const string TenantQuery = "AbpTenantManagement.Tenants.Query";
            public const string TenantExport = "AbpTenantManagement.Tenants.Export";


            public const string TenantPackageUpdate = "system:tenant-package:update";
            public const string TenantPackageCreate = "system:tenant-package:create";
            public const string TenantPackageQuery = "system:tenant-package:query";
            public const string TenantPackageDelete = "system:tenant-package:delete";
        }

        public static class OauthManagement
        {
            public const string Oauth2ClientCreate = "system:oauth2-client:create";
            public const string Oauth2ClientUpdate = "system:oauth2-client:update";
            public const string Oauth2ClientDelete = "system:oauth2-client:delete";
            public const string Oauth2ClientQuery = "system:oauth2-client:query";

            public const string Oauth2TokenDelete = "system:oauth2-token:delete";
            public const string Oauth2TokenPage = "system:oauth2-token:page";
        }

        public static class RoleManagement
        {
            public const string RoleQuery = "system:role:query";
            public const string RoleExport = "system:role:export";
            public const string AssignUserRole = "system:permission:assign-user-role";
            public const string AssignUserData = "system:permission:assign-role-data-scope";
            public const string AssignRoleMenu = "system:permission:assign-role-menu";
        }
    }

    public static class MessageManagement {
        public const string SmsName = "system:sms";
        public const string MailName = "system:mail";
        public const string NoticeName = "system:notice";

        public static class SmsManagement
        {
            public const string SmsLogQuery = "system:sms-log:query";
            public const string SmsSendSms = "system:sms-template:send-sms";
            public const string SmsQuery = "system:sms-template:query";
            public const string SmsCreate = "system:sms-template:create";
            public const string SmsDelete = "system:sms-template:delete";
            public const string SmsUpdate = "system:sms-template:update";
            public const string SmsExport = "system:sms-template:export";

            public const string SmsChannelCreate = "system:sms-channel:create";
            public const string SmsChannelDelete = "system:sms-channel:delete";
            public const string SmsChannelUpdate = "system:sms-channel:update";
            public const string SmsChannelQuery = "system:sms-channel:query";
        }

        public static class MailManagement
        {
            public const string MailCreate = "system:mail-account:create";
            public const string MailDelete = "system:mail-account:delete";
            public const string MailUpdate = "system:mail-account:update";
            public const string MailQuery = "system:mail-account:query";

            public const string MailTemplateUpdate = "system:mail-template:update";
            public const string MailTemplateQuery = "system:mail-template:query";
            public const string MailTemplateCreate = "system:mail-template:create";
            public const string MailTemplateSendMail = "system:mail-template:send-mail";
            public const string MailTemplateDelete = "system:mail-template:delete";
        }

        public static class NoticeManagement
        {
            public const string NoticeCreate = "system:notice:create";
            public const string NoticeUpdate = "system:notice:update";
            public const string NoticeDelete = "system:notice:delete";
            public const string NoticeQuery = "system:notice:query";

            public const string NoticeTemplateQuery = "system:notify-template:query";
            public const string NoticeTemplateDelete = "system:notify-template:delete";
            public const string NoticeTemplateSendNotify = "system:notify-template:send-notify";
            public const string NoticeTemplateCreate = "system:notify-template:create";
            public const string NoticeTemplateUpdate = "system:notify-template:update";

            public const string NoticeMessageQuery = "system:notify-message:query";
        }
    }

    public static class MemberManagement
    {
        public const string MemberLevelName = "system:memberlevel";
        public const string MemberGroupName = "system:membergroup";
        public const string MemberTagName = "system:membertag";

        public static class MemberLevelManagement
        {
            public const string LevelUpdate = "member:level:update";
            public const string LevelCreate = "member:level:create";
            public const string LevelQuery = "member:level:query";
        }

        public static class MemberGroupManagement
        {
            public const string GroupQuery = "member:group:query";
            public const string GroupCreate = "member:group:create";
            public const string GroupDelete = "member:group:delete";
            public const string GroupUpdate = "member:group:update";
        }

        public class MemberTagManagement
        {
            public const string TagUpdate = "member:tag:update";
            public const string TagQuery = "member:tag:query";
            public const string TagDelete = "member:tag:delete";
            public const string TagCreate = "member:tag:create";
        }



    }
}