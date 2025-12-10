using Microsoft.AspNetCore.Mvc;
using Umbrella.Directories;

namespace Umbrella.Controllers.Users.Api
{
    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("api/users/[controller]/[action]")]
    public class AppAuthController : UmbrellaController
    {
        #region Fileds
        private readonly IAddressAppService _addressAppService;
        #endregion

        #region Constructor
        public AppAuthController(
             IAddressAppService addressAppService)
        {
            _addressAppService = addressAppService;
        }
        #endregion

        #region Methods

        #endregion
    }
}
