using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Cache.Infrastructure
{
    public interface ICacheTagManager
    {
        Task RegisterAsync(string tagId, string key);
        Task RegisterAsync(string key, string[] tags);
        Task<List<string>> GetKeysByTagAsync(string tagId);
        Task RemoveByTagAsync(string tagId);
        Task RemoveManyByTagsAsync(string[] tags);
    }
}
