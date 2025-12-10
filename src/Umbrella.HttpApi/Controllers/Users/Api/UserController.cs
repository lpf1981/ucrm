using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Models.Users.App;
using Umbrella.Users;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.Account.Localization;
using Volo.Abp.Data;

namespace Umbrella.Controllers.Users.Api
{
    /// <summary>
    /// 用户 APP - 用户个人中心
    /// </summary>
    [ApiExplorerSettings(GroupName = "Core.Api")]
    [Route("api/user/[controller]/[action]")]
    public class UserController : AppApiControllerBase
    {
        #region Fileds
        protected readonly IUserInformationAppService _userInformationAppService;
        private readonly IUserLevelAppService _userLevelAppService;
        protected readonly IUserAppService _userAppService;
        private readonly UserManager<Volo.Abp.Identity.IdentityUserDto> _userManager;
        private readonly IDataFilter _dataFilter;
        #endregion

        #region Constructor
        public UserController(
             IUserInformationAppService userInformationAppService,
             IUserAppService userAppService,
             IDataFilter dataFilter)
        {
            LocalizationResource = typeof(AccountResource);

            _userInformationAppService = userInformationAppService;
            _userAppService = userAppService;
            _dataFilter = dataFilter;
        }
        #endregion

        #region Methods

        #region 获得基本信息

        /// <summary>
        /// 获得基本信息
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("get")]
        [Authorize]
        public async Task<Result<MemberUserInfoModel>> GetUserInfo()
        {
            var userinfo = await _userInformationAppService.GetByUserId(CurrentUser.Id.Value);
            var level = await _userLevelAppService.GetAsync(userinfo.Level.Value);
            var result = new MemberUserInfoModel
            {
                Avatar = userinfo.Avatar,
                BrokerageEnabled = userinfo.BrokerageEnabled,
                Experience = userinfo.Experience,
                Mobile = userinfo.Mobile,
                Nickname = userinfo.Nickname,
                Point = userinfo.Point,
                Sex = userinfo.Sex,
                Level = new MemberUserInfoModel.UserLevel
                {
                    Id = level.Id,
                    Icon = level.Icon,
                    Level = level.Level,
                    Name = level.LevelName,
                }
            };

            return Result<MemberUserInfoModel>.Success(result);
        }
        #endregion

        #region 修改基本信息
        /// <summary>
        /// 修改基本信息
        /// </summary>
        /// <param name="Valid"></param>
        /// <param name="reqVO"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("update")]
        [Authorize]
        public async Task<Result<bool>> UpdateUser([FromBody] UserUpdateModel input)
        {
            var result = await _userInformationAppService.UpdateUser(CurrentUser.Id.Value, input.Nickname, input.Avatar, input.Sex);

            return Result<bool>.Success(result);
        }
        #endregion

        #region 修改密码

        /// <summary>
        /// 修改密码
        /// </summary>
        [HttpPut]
        [ActionName("update-password")]
        public async Task<Result<bool>> ChangePasswordAsync([FromBody] ChangePasswordInput input)
        {
            var result = await _userAppService.ChangePasswordAsync(input);
            return Result<bool>.Success(result);
        }
        #endregion

        #region 重置密码

        /// <summary>
        /// 重置密码
        /// </summary>
        /// <param name="Valid"></param>
        /// <param name="reqVO"></param>
        /// <returns></returns>
        [HttpPut]
        [ActionName("reset-password")]
        [Authorize]
        public async Task<Result<bool>> ResetUserPassword([FromBody] UserResetPasswordModel input)
        {
            var user = await _userManager.FindByIdAsync(CurrentUser.Id.ToString());
            if (user == null)
            {
                return Result<bool>.Error(L[""]);
            }

            // 设置新密码
            var resetPasswordResult = await _userManager.ResetPasswordAsync(user, input.Token, input.Password);
            if (!resetPasswordResult.Succeeded)
            {
                var msg = "Error resetting password: " + string.Join(", ", resetPasswordResult.Errors.Select(e => e.Description));
                return Result<bool>.Error(msg);
            }

            return Result<bool>.Success(true);
        }
        #endregion

        #endregion
    }
}
