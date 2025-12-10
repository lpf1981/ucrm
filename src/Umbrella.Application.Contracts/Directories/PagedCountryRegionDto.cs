using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    public class PagedCountryRegionDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool IsShow { get; set; }
    }
}
