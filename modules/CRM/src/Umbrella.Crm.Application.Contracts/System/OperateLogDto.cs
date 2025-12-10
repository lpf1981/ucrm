using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Crm.System
{
    public class OperateLogDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 链路追踪编号
        /// </summary>
        [StringLength(128)]
        public string? TraceId { get; set; }
        /// <summary>
        /// 用户编号
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        [StringLength(200)]
        public string? UserName { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public int UserType { get; set; }

        /// <summary>
        /// 操作模块类型
        /// </summary>
        public int? DataType { get; set; }

        /// <summary>
        /// 操作名
        /// </summary>
        [StringLength(50)]
        public string SubType { get; set; }

        /// <summary>
        /// 操作模块业务编号
        /// </summary>
        public Guid DataId { get; set; }

        /// <summary>
        /// 操作内容
        /// </summary>
        [StringLength(500)]
        public string Action { get; set; }

        /// <summary>
        /// 拓展字段
        /// </summary>
        [StringLength(2000)]
        public string? Extra { get; set; }

        /// <summary>
        /// 请求方法名
        /// </summary>
        [StringLength(200)]
        public string RequestMethod { get; set; }

        /// <summary>
        /// 请求地址
        /// </summary>
        [StringLength(254)]
        public string? RequestUrl { get; set; }

        /// <summary>
        /// 用户 IP
        /// </summary>
        [StringLength(32)]
        public string? UserIp { get; set; }

        /// <summary>
        /// 浏览器 UserAgent
        /// </summary>
        [StringLength(500)]
        public string? UserAgent { get; set; }

        public Guid? TenantId { get; set; }

    }
}
