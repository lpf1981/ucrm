using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Umbrella.Crm.Enums;
using Umbrella.Users;
using Volo.Abp.Identity;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 用户和机会关联信息的业务类
    /// </summary>
    public class OpportunitiesRelationshipAppService : UmbrellaCrmAppService, IOpportunitiesRelationshipAppService
    {
        #region Fields
        private readonly IOpportunitiesRelationshipRepository _opportunitiesRelationshipRepository;
        private readonly IIdentityUserAppService _identityUserAppService;
        private readonly ISalesOpportunitiesRepository _salesOpportunitiesRepository;
        private readonly IOpportunitiesTransferLogRepository _opportunitiesTransferLogRepository;
        private readonly IUserInformationAppService _userInformationAppService;
        #endregion

        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="opportunitiesRelationshipRepository">机会申请模块</param>
        /// <param name="identityUserAppService">用户</param>
        /// <param name="salesOpportunitiesRepository">机会</param>
        /// <param name="opportunitiesTransferLogRepository">转移记录</param>
        public OpportunitiesRelationshipAppService(
            IOpportunitiesRelationshipRepository opportunitiesRelationshipRepository,
            IIdentityUserAppService identityUserAppService,
            ISalesOpportunitiesRepository salesOpportunitiesRepository,
            IOpportunitiesTransferLogRepository opportunitiesTransferLogRepository,
            IUserInformationAppService userInformationAppService)
        {
            _opportunitiesRelationshipRepository = opportunitiesRelationshipRepository;
            _identityUserAppService = identityUserAppService;
            _salesOpportunitiesRepository = salesOpportunitiesRepository;
            _opportunitiesTransferLogRepository = opportunitiesTransferLogRepository;
            _userInformationAppService = userInformationAppService;
        }
        #endregion

        #region Methods

        /// <summary>
        /// 创建数据
        /// </summary>
        /// <param name="input">要创建的数据</param>
        /// <returns>添加的数据ID</returns>
        public async Task<Guid> CreateAsync(CreateOpportunitiesRelationshipDto input)
        {
            var data = ObjectMapper.Map<CreateOpportunitiesRelationshipDto, OpportunitiesRelationship>(input);
            data.TenantId = CurrentTenant.Id;
            var result = await _opportunitiesRelationshipRepository.InsertAsync(data);
            return result.Id;
        }

        /// <summary>
        /// 批量插入数据
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> CreatePermissionBatch(List<CreateOpportunitiesRelationshipDto> input)
        {
            var data = ObjectMapper.Map<List<CreateOpportunitiesRelationshipDto>, List<OpportunitiesRelationship>>(input);
            await _opportunitiesRelationshipRepository.InsertManyAsync(data);
            return true;
        }

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> UpdateAsync(OpportunitiesRelationshipDto input)
        {
            var data = ObjectMapper.Map<OpportunitiesRelationshipDto, OpportunitiesRelationship>(input);
            var result = await _opportunitiesRelationshipRepository.UpdateAsync(data);
            return result.Id == input.Id;
        }

        /// <summary>
        /// 数据关系转移
        /// </summary>
        /// <param name="input">要操作的数据</param>
        /// <param name="userId">操作人ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> TransferRelationship(OpportunitiesTransferLogDto input, Guid userId)
        {
            // 1. 校验数据权限：是否是负责人，只有负责人才可以转移
            var oldData = await _opportunitiesRelationshipRepository.GetAsync(
                    input.DataId, input.FromTransferUserId, input.DataType);
            var roles = await _identityUserAppService.GetRolesAsync(userId);

            var op = await _salesOpportunitiesRepository.GetAsync(input.DataId);

            if (op == null)
            {
                throw new Exception(L["CRM_PERMISSION_DENIED"]);
            }

            if (oldData == null || ((oldData.Level != (int)LevelEnum.Owner) && (roles == null || roles.Items.Where(c => c.Name == "ADMIN").Count() <= 0)))
            {
                throw new Exception(L["CRM_PERMISSION_DENIED"]);
            }

            // 1.1 校验转移对象是否已经是该负责人
            if (oldData.UserId == input.FromTransferUserId)
            {
                throw new Exception(L["CRM_PERMISSION_MODEL_TRANSFER_FAIL_OWNER_USER_EXISTS"]);
            }

            // 1.2 校验新负责人是否存在
            var owner = await _identityUserAppService.GetAsync(input.ToTransferUserId);
            if (owner == null)
            {
                throw new Exception(L["USER_NOT_EXISTS"]);
            }

            // 2. 修改新负责人的权限
            var newData = await _opportunitiesRelationshipRepository.GetAsync(
               input.DataId, input.ToTransferUserId, input.DataType);
            if (newData == null)
            {
                await _opportunitiesRelationshipRepository.InsertAsync(new OpportunitiesRelationship
                {
                    DataId = input.DataId,
                    DataType = input.DataType,
                    UserId = input.ToTransferUserId,
                    Level = (int)LevelEnum.Owner,
                    TenantId = CurrentTenant.Id,
                });
            }
            else
            {
                newData.Level = (int)LevelEnum.Owner;
                await _opportunitiesRelationshipRepository.UpdateAsync(newData);
            }

            op.OwnerUserId = input.ToTransferUserId;
            await _salesOpportunitiesRepository.UpdateAsync(op);

            var data = ObjectMapper.Map<OpportunitiesTransferLogDto, OpportunitiesTransferLog>(input);
            var result = await _opportunitiesTransferLogRepository.InsertAsync(data);
            return result != null;
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="opportunitiesType">数据类型</param>
        /// <param name="opportunitiesId">数据编号</param>
        /// <param name="level">级别</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> DeleteAsync(int opportunitiesType, Guid opportunitiesId, int level)
        {
            var list = await _opportunitiesRelationshipRepository.GetListAsync(opportunitiesType, opportunitiesId, level, null);
            if (list == null || list.Count == 0)
            {
                throw new Exception(L[string.Empty]);
            }

            await _opportunitiesRelationshipRepository.DeleteManyAsync(list);
            return true;
        }

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="opportunitiesTypeType">数据类型</param>
        /// <param name="opportunitiesId">数据编号</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> DeleteAsync(int opportunitiesTypeType, Guid opportunitiesId)
        {
            await _opportunitiesRelationshipRepository.DeleteAsync(opportunitiesTypeType, opportunitiesId);

            return true;
        }

        /// <summary>
        /// 批量删除数据
        /// </summary>
        /// <param name="ids">数据ID列表</param>
        /// <param name="userId">用户ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> DeleteManyAsync(List<Guid> ids, Guid userId)
        {
            var list = await _opportunitiesRelationshipRepository.GetListAsync(ids);
            if (list == null || list.Count == 0)
            {
                throw new Exception(L[string.Empty]);
            }

            // 校验：数据权限的模块数据编号是一致的不可能存在两个
            var od = list.GroupBy(item => item.DataId).Any(group => group.Count() > 1);
            if (od)
            {
                throw new Exception(L[string.Empty]);
            }

            // 校验操作人是否为负责人
            var permission = await _opportunitiesRelationshipRepository.GetAsync(list[0].DataId, userId, list[0].DataType);
            if (permission == null)
            {
                throw new Exception(L[string.Empty]);
            }

            if (permission.Level != (int)LevelEnum.Owner)
            {
                throw new Exception(L[string.Empty]);
            }

            // 删除数据权限
            await _opportunitiesRelationshipRepository.DeleteManyAsync(ids);

            return true;
        }

        /// <summary>
        /// 删除指定用户数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        public async Task<bool> DeleteSelf(Guid id, Guid userId)
        {
            // 校验数据存在且是自己
            var data = await _opportunitiesRelationshipRepository.GetAsync(id, userId, null);
            if (data == null)
            {
                throw new Exception(L[string.Empty]);
            }

            // 校验是否是负责人
            if (data.Level == (int)LevelEnum.Owner)
            {
                throw new Exception(L[string.Empty]);
            }

            // 删除
            await _opportunitiesRelationshipRepository.DeleteAsync(id);
            return true;
        }

        /// <summary>
        /// 获取数据权限列表，通过 数据类型 x 某个数据
        /// </summary>
        /// <param name="opportunitiesType">类型</param>
        /// <param name="opportunitiesId">ID</param>
        /// <returns>返回符合条件的列表</returns>
        public async Task<List<OpportunitiesRelationshipDto>> GetListAsync(int opportunitiesType, Guid opportunitiesId)
        {
            var list = await _opportunitiesRelationshipRepository.GetListAsync(opportunitiesType, opportunitiesId, null, null);
            var user = (await _userInformationAppService.GetListAsync(list.Select(c => c.UserId).ToList())).ToDictionary(u => u.Id, u => u);

            var result = ObjectMapper.Map<List<OpportunitiesRelationship>, List<OpportunitiesRelationshipDto>>(list);
            foreach (var item in result)
            {
                if (user.TryGetValue(item.UserId, out UserInformationDto userInfo))
                {
                    item.UserName = userInfo.Nickname; // 把用户信息赋值回去
                    item.DeptName = userInfo.DeptName;
                }
            }
            return result;
        }

        /// <summary>
        /// 获取数据权限列表，通过 数据类型 x 某个数据
        /// </summary>
        /// <param name="opportunitiesType">类型</param>
        /// <param name="opportunitiesIds">ID列表</param>
        /// <returns>返回符合条件的列表</returns>
        public async Task<List<OpportunitiesRelationshipDto>> GetListAsync(int opportunitiesType, List<Guid> opportunitiesIds)
        {
            var list = await _opportunitiesRelationshipRepository.GetListAsync(c => c.DataType == opportunitiesType && opportunitiesIds.Contains(c.DataId));
            return ObjectMapper.Map<List<OpportunitiesRelationship>, List<OpportunitiesRelationshipDto>>(list);
        }

        /// <summary>
        /// 获取用户参与的模块数据列表
        /// </summary>
        /// <param name="opportunitiesType">类型</param>
        /// <param name="userId">用户ID</param>
        /// <returns>返回符合条件的列表</returns>
        public async Task<List<OpportunitiesRelationshipDto>> GetListByUserAsync(int opportunitiesType, Guid userId)
        {
            var list = await _opportunitiesRelationshipRepository.GetListAsync(c => c.DataType == opportunitiesType && c.UserId == userId);
            return ObjectMapper.Map<List<OpportunitiesRelationship>, List<OpportunitiesRelationshipDto>>(list);
        }

        /// <summary>
        /// 校验是否有指定数据的操作权限
        /// </summary>
        /// <param name="opportunitiesType">类型</param>
        /// <param name="opportunitiesId">数据ID</param>
        /// <param name="userId">用户ID</param>
        /// <param name="level">等级</param>
        /// <returns>返回符合条件的数据</returns>
        public async Task<OpportunitiesRelationshipDto> GetAsync(int opportunitiesType, Guid opportunitiesId, Guid userId, int level)
        {
            var result = await _opportunitiesRelationshipRepository.FindAsync(c => c.DataType == opportunitiesType && c.DataId == opportunitiesId && c.Level == level && c.UserId == userId);
            return ObjectMapper.Map<OpportunitiesRelationship, OpportunitiesRelationshipDto>(result);
        }

        #endregion

    }
}
