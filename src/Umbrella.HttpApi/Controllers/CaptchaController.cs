using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Models;

namespace Umbrella.Controllers
{
    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("systems/captcha/[action]")]
    public class CaptchaController : UmbrellaController
    {
        #region Fileds
        private readonly IHttpContextAccessor _httpContextAccessor;
        #endregion

        #region Constructor
        public CaptchaController(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        #endregion

        #region Methods

        [HttpPost]
        [ActionName("get-captcha")]
        public CaptchaModel GetCaptcha([FromBody] CaptchaRequest input)
        {
            var context = _httpContextAccessor.HttpContext;
            if (context == null) return null;

            var userAgent = context.Request.Headers["User-Agent"].ToString();
            var forwarded = context.Request.Headers["X-Forwarded-For"];
            string? ip;
            if (!string.IsNullOrEmpty(forwarded))
            {
                // X-Forwarded-For可能包含多个IP地址，第一个通常是客户端的IP
                var addresses = forwarded.ToString().Split(',');
                ip= addresses.FirstOrDefault()?.Trim();
            }

            ip= context.Connection.RemoteIpAddress.MapToIPv4().ToString();

            input.BrowserInfo = ip + userAgent;

            return new CaptchaModel();
        }

        /// <summary>
        /// 校验验证码
        /// </summary>
        /// <param name="CaptchaVO"></param>
        /// <param name=""></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ActionName("check")]
        public async Task CheckCaptcha()
        {

        }
        #endregion
    }
}
