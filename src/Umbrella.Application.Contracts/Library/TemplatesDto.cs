/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │　描    述：模板实体的映射类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20210526
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: Umbrella.Library
* │　类    名：TemplatesDto
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using Umbrella.Enums;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Library
{
    /// <summary>
    /// 模板实体的映射类
    /// </summary>
    public class TemplatesDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 模板名
        /// </summary>
        public string TempaleName { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string TempaleDescribe { get; set; }

        /// <summary>
        /// 模板内容
        /// </summary>
        public string TempaleDetails { get; set; }

        /// <summary>
        /// 是否使用了文件，true时，TempaleDetails保存的是地址
        /// </summary>
        public bool UseFile { get; set; }

        /// <summary>
        /// 模板类型
        /// </summary>
        public TemplateTypes TemplateType { get; set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// 租户
        /// </summary>
        public Guid? TenantId { get; set; }

        /// <summary>
        /// 获取或设置此模板不支持的以逗号分隔的类型标识符列表
        /// TempaleTypeId=10，对应产品ID， TempaleTypeId=20,对应栏目
        /// </summary>
        public string IgnoredTypes { get; set; }
    }
}
