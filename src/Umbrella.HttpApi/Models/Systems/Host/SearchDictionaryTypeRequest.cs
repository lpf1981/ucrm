using System;

namespace Umbrella.Models.Systems.Host
{
    public class SearchDictionaryTypeRequest : SearchRequestBase
    {
        public string? Name { get; set; }
        public int? Type { get; set; }

        public DateTime[]? CreateTime { get; set; }
        public int? Status { get; set; }
    }
}
