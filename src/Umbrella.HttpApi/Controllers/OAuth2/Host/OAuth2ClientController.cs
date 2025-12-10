using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Umbrella.Controllers.OAuth2.Host
{
    [ApiExplorerSettings(GroupName = "Core.Host")]
    [Route("host/oauth/[controller]/[action]")]
    public class OAuth2ClientController : UmbrellaController
    {

    }
}
