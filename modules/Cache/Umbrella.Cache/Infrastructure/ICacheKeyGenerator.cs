using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Cache
{
    public interface ICacheKeyGenerator
    {
        string Generate(object methodArguments);
    }
}
