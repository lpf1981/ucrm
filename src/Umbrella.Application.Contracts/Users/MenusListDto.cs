using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class MenusListDto : EntityDto<Guid>
    {
        public Guid? Pid { get; set; }

        public string Label { get; set; }

        public string Name { get; set; }

        public int Sort { get; set; }

        public string Permission { get; set; }

        public bool IsHost { get; set; }
    }
}
