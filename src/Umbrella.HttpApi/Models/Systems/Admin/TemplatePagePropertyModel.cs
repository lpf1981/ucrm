using System;
using System.Collections.Generic;

namespace Umbrella.Models.Systems.Admin
{
    public class TemplatePagePropertyModel
    {
        /// <summary>
        /// 装修模板编号
        /// </summary>
        public Guid TemplateId { get; set; }

        /// <summary>
        /// 页面名称
        /// </summary>
        /// <param name=""></param>
        public string Name { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 预览图
        /// </summary>
        public List<string> PreviewPicUrls { get; set; }

        /// <summary>
        /// 页面ID
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// 页面属性
        /// </summary>
        public string Property { get; set; }

    }
}
