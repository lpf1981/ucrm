using System.Collections.Generic;

namespace Umbrella.Crm
{
    public class CrmPagedResult<T>
    {
        public int TotalCount { get; set; }
        public List<T> Items { get; set; } = new();

        public CrmPagedResult()
        {
            Items =new List<T>();
        }

        public CrmPagedResult(int totalCount, List<T> items)
        {
            TotalCount = totalCount;
            Items = items;
        }
    }
}
