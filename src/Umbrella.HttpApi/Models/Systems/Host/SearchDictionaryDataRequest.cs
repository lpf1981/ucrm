using System;

namespace Umbrella.Models.Systems.Host
{
    public class SearchDictionaryDataRequest: SearchRequestBase
    {
        public string? Name { get; set; }
        public string? DictType { get; set; }

        public DateTime[]? CreateTime { get; set; }
        public int? Status { get; set; }
    }
}
