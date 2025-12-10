using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Directories
{
    public class PagedMeasureDimensionDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }

        public int? FromRatio { get; set; }
        public int? ToRatio { get; set; }
    }
}
