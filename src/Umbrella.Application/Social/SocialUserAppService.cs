using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.OAuth2.Models;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Social
{
    [RemoteService(IsEnabled = false)]
    public class SocialUserAppService : ApplicationService, ISocialUserAppService
    {
        #region Fields
        private readonly ISocialUserRepository _socialUserRepository;
        private readonly ISocialUserBindRepository _socialUserBindRepository;
        private readonly ISocialClientAppService _socialClientAppService;
        #endregion

        #region Constructor
        public SocialUserAppService(ISocialUserRepository socialUserRepository, ISocialUserBindRepository socialUserBindRepository)
        {
            _socialUserRepository = socialUserRepository;
            _socialUserBindRepository = socialUserBindRepository;
        }
        #endregion

        #region Methods

        #region 获得指定用户的社交用户列表

        /// <summary>
        /// 获得指定用户的社交用户列表
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <param name="userType">用户类型</param>
        /// <returns>社交用户列表</returns>
        public async Task<List<SocialUserDto>> GetListAsync(Guid userId, int userType)
        {
            // 获得绑定
            var list = await _socialUserBindRepository.GetListAsync(userId, userType);
            if (list == null || list.Count == 0)
            {
                return new List<SocialUserDto>();
            }
            // 获得社交用户
            var result = await _socialUserRepository.GetListAsync(list.Select(c => c.Id).ToList());

            return ObjectMapper.Map<List<SocialUser>, List<SocialUserDto>>(result);
        }
        #endregion

        #region 绑定社交用户

        /// <summary>
        /// 绑定社交用户
        /// </summary>
        /// <param name="input">绑定数据</param>
        /// <returns></returns>
        public async Task<string> BindSocialUser(SocialUserBindModel input)
        {
            // 获得社交用户
            var socialUser = await AuthSocialUser(input.SocialType, input.UserType, input.Code, input.State);

            if (socialUser == null)
            {
                throw new Exception(L["社交用户不能为空"]);
            }

            // 社交用户可能之前绑定过别的用户，需要进行解绑
            await _socialUserBindRepository.DeleteAsync(input.UserType, socialUser.Id);

            // 用户可能之前已经绑定过该社交类型，需要进行解绑
            await _socialUserBindRepository.DeleteAsync(input.UserType, input.UserId, socialUser.Type);

            // 绑定当前登录的社交用户
            var socialUserBind = new SocialUserBind()
            {
                UserId = input.UserId,
                UserType = input.UserType,
                SocialUserId = socialUser.Id,
                SocialType = socialUser.Type,
            };
            return socialUser.Openid;
        }
        #endregion

        #region 取消绑定社交用户

        /// <summary>
        /// 取消绑定社交用户
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <param name="userType">全局用户类型</param>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="openid">社交平台的 openid</param>
        /// <returns></returns>
        public async Task<bool> UnBindSocialUser(Guid userId, int userType, int socialType, string openid)
        {
            try
            {
                // 获得 openid 对应的 SocialUserDO 社交用户
                var socialUser = await _socialUserRepository.GetAsync(socialType, openid);
                if (socialUser == null)
                {
                    return false;
                }

                // 获得对应的社交绑定关系
                await _socialUserBindRepository.DeleteAsync(userType, userId, socialUser.Type);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }
        #endregion

        #region 获得社交用户，基于 userId

        /// <summary>
        /// 获得社交用户，基于 userId
        /// </summary>
        /// <param name="userType">用户类型</param>
        /// <param name="userId">用户编号</param>
        /// <param name="socialType">社交平台的类型</param>
        /// <returns>社交用户信息</returns>
        public async Task<SocialUserResponse?> GetAsync(int userType, Guid userId, int socialType)
        {
            // 获得绑定用户
            var socialUserBind = await _socialUserBindRepository.GetAsync(userId, userType, socialType);
            if (socialUserBind == null)
            {
                return null;
            }
            // 获得社交用户
            var socialUser = await _socialUserRepository.GetAsync(socialUserBind.SocialUserId);
            if (socialUser == null)
            {
                throw new Exception(L["社交用户不能为空"]);
            }
            var result = new SocialUserResponse();
            result.Openid = socialUser.Openid;
            result.Nickname = socialUser.Nickname;
            result.Avatar = socialUser.Avatar;
            result.UserId = socialUserBind.UserId;
            return result;
        }
        #endregion

        #region 获得社交用户

        /// <summary>
        /// 获得社交用户
        /// </summary>
        /// <param name="userType">用户类型</param>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="code">授权码</param>
        /// <param name="state">state</param>
        /// <returns>社交用户</returns>

        public async Task<SocialUserResponse> GetAsync(int userType, int socialType, string code, string state)
        {
            // 获得社交用户
            var socialUser = await AuthSocialUser(socialType, userType, code, state);

            if (socialUser == null)
            {
                throw new Exception(L["社交用户不能为空"]);
            }

            // 获得绑定用户
            var socialUserBind = await _socialUserBindRepository.GetAsync(userType, socialUser.Id);
            var result = new SocialUserResponse();
            result.Openid = socialUser.Openid;
            result.Nickname = socialUser.Nickname;
            result.Avatar = socialUser.Avatar;
            result.UserId = socialUserBind.UserId;
            return result;
        }
        #endregion

        #region 授权获得对应的社交用户

        /// <summary>
        /// 授权获得对应的社交用户
        /// 如果授权失败，则会抛出异常
        /// </summary>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="userType">用户类型</param>
        /// <param name="code">授权码</param>
        /// <param name="state">state</param>
        /// <returns>授权用户</returns>
        public async Task<SocialUserDto> AuthSocialUser(int socialType, int userType, string code, string state)
        {
            // 优先从 DB 中获取，因为 code 有且可以使用一次。
            // 在社交登录时，当未绑定 User 时，需要绑定登录，此时需要 code 使用两次
            var socialUser = await _socialUserRepository.GetAsync(socialType, code, state);
            if (socialUser != null)
            {
                return new SocialUserDto();
            }

            // 请求获取
            var authUser = (AuthUser)(await _socialClientAppService.GetAuthUser(socialType, userType, code, state));
            if (authUser == null)
            {
                throw new Exception("三方用户不能为空");
            }

            // 保存到 DB 中
            socialUser = await _socialUserRepository.GetAsync(socialType, authUser.Uuid);
            if (socialUser == null)
            {
                socialUser = new SocialUser();
            }
            socialUser.Type = socialType;
            socialUser.Code = code;
            socialUser.State = state;
            socialUser.Openid = authUser.Uuid;
            socialUser.Token = authUser.Token.AccessToken;
            socialUser.RawTokenInfo = JsonConvert.SerializeObject(authUser.Token);
            socialUser.Nickname = authUser.Nickname;
            socialUser.Avatar = authUser.Avatar;
            if (socialUser.Id == Guid.Empty)
            {
                await _socialUserRepository.InsertAsync(socialUser);
            }
            else
            {
                await _socialUserRepository.UpdateAsync(socialUser);
            }
            return ObjectMapper.Map<SocialUser, SocialUserDto>(socialUser);
        }
        #endregion

        #region 获取数据

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>社交用户数据</returns>
        public async Task<SocialUserDto> GetAsync(Guid id)
        {
            var result = await _socialUserRepository.GetAsync(id);

            return ObjectMapper.Map<SocialUser, SocialUserDto>(result);
        }
        #endregion

        #region 分页获取数据

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        public async Task<PagedResultDto<SocialUserDto>> GetPagedListAsync(PagedSocialUserDto input)
        {
            var result = await _socialUserRepository.GetPagedListAsync(input.Type, input.Openid, input.Nickname, input.StartDate, input.EndDate, input.SkipCount, input.MaxResultCount, string.Empty, false, default);

            var list = ObjectMapper.Map<List<SocialUser>, List<SocialUserDto>>(result.Items);

            return new PagedResultDto<SocialUserDto>(result.TotalCount, list);
        }
        #endregion

        #endregion
    }
}
