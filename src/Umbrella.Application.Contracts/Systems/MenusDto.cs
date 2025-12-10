using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;

namespace Umbrella.Systems
{
    public class MenusDto : FullAuditedEntityDto<Guid>
    {
        /// <summary>
        /// 菜单编号 - 根节点
        /// </summary>
        public Guid RootId { get; set; }

        /// <summary>
        /// 菜单名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 权限标识
        /// 一般格式为：${系统}:${模块}:${操作}
        /// 例如说：system:admin:add，即 system 服务的添加管理员。
        /// 
        /// 当我们把该 MenuDO 赋予给角色后，意味着该角色有该资源：
        /// - 对于后端，配合 @PreAuthorize 注解，配置 API 接口需要该权限，从而对 API 接口进行权限控制。
        /// - 对于前端，配合前端标签，配置按钮是否展示，避免用户没有该权限时，结果可以看到该操作。
        /// </summary>
        public string? Permission { get; set; }

        /// <summary>
        /// 菜单类型
        /// 枚举{ @link MenuTypeEnum }
        /// </summary>
        [JsonProperty("type")]
        public int MenuType { get; set; }

        /// <summary>
        /// 菜单的应用范围
        /// </summary>
        [JsonProperty("scopeType")]
        public int MenuScopeType { get; set; }

        /// <summary>
        /// 显示顺序
        /// </summary>
        [JsonProperty("sort")]
        public int SortIndex { get; set; }

        /// <summary>
        /// 父菜单ID
        /// </summary>
        public Guid? ParentId { get; set; }

        /// <summary>
        /// 路由地址
        /// 如果 path 为 http(s) 时，则它是外链
        /// </summary>
        public string? Path { get; set; }

        /// <summary>
        /// 菜单图标
        /// </summary>
        public string? Icon { get; set; }

        /// <summary>
        /// 组件路径
        /// </summary>
        public string? Component { get; set; }

        /// <summary>
        /// 组件名
        /// </summary>
        public string? ComponentName { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 是否可见
        /// 
        /// 只有菜单、目录使用
        /// 当设置为 true 时，该菜单不会展示在侧边栏，但是路由还是存在。例如说，一些独立的编辑页面 /edit/1024 等等
        /// </summary>
        public bool Visible { get; set; }

        /// <summary>
        /// 是否缓存
        /// 
        /// 只有菜单、目录使用，否使用 Vue 路由的 keep-alive 特性
        /// 注意：如果开启缓存，则必须填写 {@link #componentName} 属性，否则无法缓存
        /// </summary>
        public bool KeepAlive { get; set; }

        /// <summary>
        /// 是否总是显示
        /// 
        /// 如果为 false 时，当该菜单只有一个子菜单时，不展示自己，直接展示子菜单
        /// </summary>
        public bool AlwaysShow { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }

    }
}
