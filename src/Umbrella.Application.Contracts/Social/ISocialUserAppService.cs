using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Social
{
    public interface ISocialUserAppService : IApplicationService
    {
        /// <summary>
        /// 获得指定用户的社交用户列表
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <param name="userType">用户类型</param>
        /// <returns>社交用户列表</returns>
        Task<List<SocialUserDto>> GetListAsync(Guid userId, int userType);

        /// <summary>
        /// 绑定社交用户
        /// </summary>
        /// <param name="input">绑定数据</param>
        /// <returns></returns>
        Task<string> BindSocialUser(SocialUserBindModel input);

        /// <summary>
        /// 取消绑定社交用户
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <param name="userType">全局用户类型</param>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="openid">社交平台的 openid</param>
        /// <returns></returns>
        Task<bool> UnBindSocialUser(Guid userId, int userType, int socialType, string openid);

        /// <summary>
        /// 获得社交用户，基于 userId
        /// </summary>
        /// <param name="userType">用户类型</param>
        /// <param name="userId">用户编号</param>
        /// <param name="socialType">社交平台的类型</param>
        /// <returns>社交用户信息</returns>
        Task<SocialUserResponse?> GetAsync(int userType, Guid userId, int socialType);

        /// <summary>
        /// 获得社交用户
        /// </summary>
        /// <param name="userType">用户类型</param>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="code">授权码</param>
        /// <param name="state">state</param>
        /// <returns>社交用户</returns>

        Task<SocialUserResponse> GetAsync(int userType, int socialType, string code, string state);

        /// <summary>
        /// 授权获得对应的社交用户
        /// 如果授权失败，则会抛出异常
        /// </summary>
        /// <param name="socialType">社交平台的类型</param>
        /// <param name="userType">用户类型</param>
        /// <param name="code">授权码</param>
        /// <param name="state">state</param>
        /// <returns>授权用户</returns>
        Task<SocialUserDto> AuthSocialUser(int socialType, int userType, string code, string state);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>社交用户数据</returns>
        Task<SocialUserDto> GetAsync(Guid id);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">分页条件</param>
        /// <returns>返回分页数据</returns>
        Task<PagedResultDto<SocialUserDto>> GetPagedListAsync(PagedSocialUserDto input);
    }
}
