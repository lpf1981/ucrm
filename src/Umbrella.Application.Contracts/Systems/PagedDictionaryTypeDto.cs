using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class PagedDictionaryTypeDto : PagedResultRequestDto
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public string? DicType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public string? Sorting { get; set; }

    }
}
