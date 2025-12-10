using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Library
{
    public class UploadApiResult
    {
        public string Message { get; set; }
        public int Code { get; set; }

        public UploadResponse Data { get; set; }

    }
    public class UploadResponse
    {
        public string Url { get; set; }
    }

}
