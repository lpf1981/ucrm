using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using Volo.Abp.Account.Settings;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;
using Volo.Abp.Settings;
using Volo.Abp.Validation;
using Umbrella.Enums;
using Volo.Abp.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Security.Claims;
using Volo.Abp.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Volo.Abp.Data;
using Volo.Abp.Identity.AspNetCore;
using IdentityModel;
using System.IdentityModel.Tokens.Jwt;

namespace Umbrella.Users
{
    [RemoteService(IsEnabled = false)]
    public class AccountAppService : ApplicationService, IAccountAppService
    {
        #region Fields
        private readonly IdentityUserManager _userManager;
        private readonly JwtOptions _jwtOptions;
        private readonly IdentitySecurityLogManager _identitySecurityLogManager;
        private readonly AbpSignInManager _signInManager;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="commonSettingService">通用设置</param>
        /// <param name="repository">积分</param>
        public AccountAppService(
            IdentityUserManager userManager,
            IdentitySecurityLogManager identitySecurityLogManager,
            AbpSignInManager signInManager,
            IVoloTenantAppService voloTenantAppService,
            IDataFilter dataFilter,
             IOptionsSnapshot<JwtOptions> jwtOptions)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _identitySecurityLogManager = identitySecurityLogManager;
            _jwtOptions = jwtOptions.Value;
        }

        #endregion

        #region Methods

        #region 用户登录
        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="login"></param>
        /// <returns></returns>
        /// <exception cref="BusinessException"></exception>
        public async Task<LoginOutputDto> Login(LoginInputDto login)
        {
            await CheckLocalLoginAsync();

            ValidateLoginInfo(login);

            await ReplaceEmailToUsernameOfInputIfNeeds(login);

            var signInResult = await _signInManager.PasswordSignInAsync(
                login.Username,
                login.Password,
                login.RememberMe,
                true
            );

            await _identitySecurityLogManager.SaveAsync(new IdentitySecurityLogContext()
            {
                Identity = IdentitySecurityLogIdentityConsts.Identity,
                Action = IdentitySecurityLogActionConsts.LoginSucceeded,
                UserName = login.Username
            });

            var result = GetAbpLoginResult(signInResult);
            if (result.Result != LoginResultTypes.Success)
            {
                var message = L[result.Result.ToString()];
                throw new UserFriendlyException(message);
            }

            var user = await _userManager.FindByNameAsync(login.Username);

            return await BuildResult(user);
        }
        #endregion

        #endregion

        #region Ulitity

        private async Task<LoginOutputDto> BuildResult(Volo.Abp.Identity.IdentityUser user)
        {
            if (!user.IsActive) throw new BusinessException("UserLockedOut");
            var roles = await _userManager.GetRolesAsync(user);
            if (roles == null || roles.Count == 0)
            {
                throw new AbpAuthorizationException();
            }

            //var token = GenerateJwt(user.Id, user.UserName, user.Name, user.Email,
            //    user.TenantId.ToString(), roles.ToList());
            var loginOutput = new LoginOutputDto()
            {
                Id = user.Id,
                Name = user.Name,
                UserName = user.UserName,
                Roles = roles.ToList()
            };
            return loginOutput;
        }

        /// <summary>
        /// 生成jwt token
        /// </summary>
        /// <returns></returns>
        private string GenerateJwt(Guid userId, string userName, string name, string email,
            string tenantId, List<string> roles)
        {
            var dateNow = Clock.Now;
            var expirationTime = dateNow.AddHours(_jwtOptions.ExpirationTime);
            var key = Encoding.ASCII.GetBytes(_jwtOptions.SecurityKey);

            var claims = new List<Claim>
            {
                new Claim(JwtClaimTypes.Audience, _jwtOptions.Audience),
                new Claim(JwtClaimTypes.Issuer, _jwtOptions.Issuer),
                new Claim(AbpClaimTypes.UserId, userId.ToString()),
                new Claim(AbpClaimTypes.Name, name),
                new Claim(AbpClaimTypes.UserName, userName),
                new Claim(AbpClaimTypes.Email, email),
                new Claim(AbpClaimTypes.TenantId, tenantId),
            };

            foreach (var item in    roles)
            {
                claims.Add(new Claim(AbpClaimTypes.Role, item));
            }

            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expirationTime, // token 过期时间
                NotBefore = dateNow,    // token 签发时间
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key),SecurityAlgorithms.HmacSha256Signature)
            };
            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }

        private static MyLoginResult GetAbpLoginResult(SignInResult result)
        {
            if (result.IsLockedOut)
            {
                return new MyLoginResult(LoginResultTypes.LockedOut);
            }

            if (result.RequiresTwoFactor)
            {
                return new MyLoginResult(LoginResultTypes.RequiresTwoFactor);
            }

            if (result.IsNotAllowed)
            {
                return new MyLoginResult(LoginResultTypes.NotAllowed);
            }

            if (!result.Succeeded)
            {
                return new MyLoginResult(LoginResultTypes.InvalidUserNameOrPassword);
            }

            return new MyLoginResult(LoginResultTypes.Success);
        }

        protected virtual async Task ReplaceEmailToUsernameOfInputIfNeeds(LoginInputDto login)
        {
            if (!ValidationHelper.IsValidEmailAddress(login.Username))
            {
                return;
            }

            var userByUsername = await _userManager.FindByNameAsync(login.Username);
            if (userByUsername != null)
            {
                return;
            }

            var userByEmail = await _userManager.FindByEmailAsync(login.Username);
            if (userByEmail == null)
            {
                return;
            }

            login.Username = userByEmail.UserName;
        }

        protected virtual void ValidateLoginInfo(LoginInputDto login)
        {
            if (login == null)
            {
                throw new ArgumentException(nameof(login));
            }

            if (login.Username.IsNullOrEmpty())
            {
                throw new ArgumentNullException(nameof(login.Username));
            }

            if (login.Password.IsNullOrEmpty())
            {
                throw new ArgumentNullException(nameof(login.Password));
            }
        }

        protected virtual async Task CheckLocalLoginAsync()
        {
            if (!await SettingProvider.IsTrueAsync(AccountSettingNames.EnableLocalLogin))
            {
                throw new UserFriendlyException(L["LocalLoginDisabledMessage"]);
            }
        }
        #endregion
    }
}
