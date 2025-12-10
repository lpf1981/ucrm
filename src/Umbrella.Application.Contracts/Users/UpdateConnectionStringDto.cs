using System;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Users
{
    public class UpdateConnectionStringDto : EntityDto<Guid>
    {
        public Guid Id { get; set; }
        public string ConnectionString { get; set; }
    }
}
