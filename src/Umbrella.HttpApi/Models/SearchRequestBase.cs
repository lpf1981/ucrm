using System;

namespace Umbrella.Models
{
    public class SearchRequestBase
    {
        public int PageSize { get; set; } = 20;

        public int PageNo { get; set; } = 1;

        public DateTime[]? CreateTime { get; set; }

        public string? Keyword { get; set; }

        public string? Sorting { get; set; }
    }
}
