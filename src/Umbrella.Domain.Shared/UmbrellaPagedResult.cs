using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella
{
    public class UmbrellaPagedResult<T>
    {
        public int TotalCount { get; set; }
        public List<T> Items { get; set; } = new();

        public UmbrellaPagedResult()
        {
            Items =new List<T>();
        }

        public UmbrellaPagedResult(int totalCount, List<T> items)
        {
            TotalCount = totalCount;
            Items = items;
        }
    }
}
