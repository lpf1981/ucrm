using System;
using System.ComponentModel;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace Umbrella.Crm.Controllers;
    public class Result<T>
{
    private static readonly ILogger<Result<T>> _logger = LoggerFactory.Create(builder =>
    {
        builder.AddConsole();
    }).CreateLogger<Result<T>>();

    /// <summary>
    /// 错误码
    /// </summary>
    public int Code { get; set; }

    /// <summary>
    /// 错误信息
    /// </summary>
    public string Msg { get; set; }

    /// <summary>
    /// 返回结果实体
    /// </summary>
    public T Data { get; set; }

    public Result()
    {
    }

    private Result(int code, string msg, T data)
    {
        Code = code;
        Msg = msg;
        Data = data;
    }

    public static Result<T> Error(string msg)
    {
        _logger.LogDebug("返回错误：code={0}, msg={1}", (int)ResultEnum.ERROR, msg);
        return new Result<T>((int)ResultEnum.ERROR, msg, default);
    }

    public static Result<T> Error(ResultEnum resultEnum)
    {
        string des = resultEnum.GetDescription();
        _logger.LogDebug("返回错误：code={0}, msg={1}", (int)resultEnum, des);
        return new Result<T>((int)resultEnum, des, default);
    }

    public static Result<T> Error(int code, string msg)
    {
        _logger.LogDebug("返回错误：code={0}, msg={1}", code, msg);
        return new Result<T>(code, msg, default);
    }

    public static Result<T> Success(T data)
    {
        return new Result<T>((int)ResultEnum.SUCCESS, "", data);
    }

    public override string ToString()
    {
        return $"Result [code={Code}, msg={Msg}, data={Data}]";
    }
}



public enum ResultEnum
{
    [Description("成功")]
    SUCCESS = 200,

    [Description("token过期")]
    TOKEN_PAST = 301,

    [Description("token异常")]
    TOKEN_ERROR =302,

    [Description("登录异常")]
    LOGIN_ERROR = 303,

    [Description("异地登录")]
    REMOTE_ERROR =304,

    [Description("菜单过期")]
    MENU_PAST =305,

    [Description("没此权限，请联系管理员")]
    MENU_NO =306,

    // 课程异常，4开头

    // 用户异常，5开头

    // 系統异常，6开头

    [Description("添加失败")]
    SYSTEM_SAVE_FAIL = 601,

    [Description("更新失败")]
    SYSTEM_UPDATE_FAIL =602,

    [Description("删除失败")]
    SYSTEM_DELETE_FAIL =603,

    [Description("错误")]
    ERROR =999,
}


public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        FieldInfo field = value.GetType().GetField(value.ToString());
        DescriptionAttribute attribute = field.GetCustomAttribute<DescriptionAttribute>();

        return attribute == null ? value.ToString() : attribute.Description;
    }
}