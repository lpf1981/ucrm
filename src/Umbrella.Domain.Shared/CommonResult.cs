using System;
using System.Text.Json.Serialization;

namespace Umbrella
{
    /// <summary>
    /// 通用返回对象
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    public class CommonResult<T>
    {
        /// <summary>
        /// 错误码（0 表示成功）
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 返回数据
        /// </summary>
        public T Data { get; set; }

        /// <summary>
        /// 错误提示
        /// </summary>
        public string Msg { get; set; }

        // ================== 工厂方法 ==================

        public static CommonResult<T> Success(T data)
        {
            return new CommonResult<T>
            {
                Code = GlobalErrorCodeConstants.Success.Code,
                Data = data,
                Msg = string.Empty
            };
        }

        public static CommonResult<T> Error(int code, string message)
        {
            if (code == GlobalErrorCodeConstants.Success.Code)
                throw new ArgumentException("code 必须是错误的！", nameof(code));

            return new CommonResult<T>
            {
                Code = code,
                Msg = message
            };
        }

        public static CommonResult<T> Error(ErrorCode errorCode, params object[] args)
        {
            if (errorCode.Code == GlobalErrorCodeConstants.Success.Code)
                throw new ArgumentException("code 必须是错误的！", nameof(errorCode));

            string msg = string.Format(errorCode.Msg ?? string.Empty, args);
            return new CommonResult<T>
            {
                Code = errorCode.Code,
                Msg = msg
            };
        }

        public static CommonResult<T> Error(ServiceException ex)
        {
            return new CommonResult<T>
            {
                Code = ex.Code,
                Msg = ex.Message
            };
        }

        public static CommonResult<T> Error(CommonResult<object> result)
        {
            return new CommonResult<T>
            {
                Code = result.Code,
                Msg = result.Msg
            };
        }

        // ================== 判断 ==================

        [JsonIgnore]
        public bool IsSuccess => Code == GlobalErrorCodeConstants.Success.Code;

        [JsonIgnore]
        public bool IsError => !IsSuccess;

        public static bool IsSuccessCode(int code)
        {
            return code == GlobalErrorCodeConstants.Success.Code;
        }

        // ================== 异常处理 ==================

        /// <summary>
        /// 如果当前结果是错误，则抛出 ServiceException。
        /// </summary>
        public void CheckError()
        {
            if (IsError)
            {
                throw new ServiceException(Code, Msg);
            }
        }

        /// <summary>
        /// 返回 Data，如果当前是错误则抛出异常。
        /// </summary>
        [JsonIgnore]
        public T CheckedData
        {
            get
            {
                CheckError();
                return Data;
            }
        }
    }

    // ================== 辅助类定义 ==================

    /// <summary>
    /// 全局错误码常量
    /// </summary>
    public static class GlobalErrorCodeConstants
    {
        public static readonly ErrorCode Success = new ErrorCode(0, "success");
        public static readonly ErrorCode InternalServerError = new ErrorCode(500, "系统异常，请稍后再试！");
        public static readonly ErrorCode Unauthorized = new ErrorCode(401, "未登录或登录已过期！");
        public static readonly ErrorCode Forbidden = new ErrorCode(403, "没有访问权限！");
    }

    /// <summary>
    /// 错误码对象
    /// </summary>
    public class ErrorCode
    {
        public int Code { get; }
        public string Msg { get; }

        public ErrorCode(int code, string msg)
        {
            Code = code;
            Msg = msg;
        }
    }

    /// <summary>
    /// 业务异常（对应 Java 的 ServiceException）
    /// </summary>
    public class ServiceException : Exception
    {
        public int Code { get; }

        public ServiceException(int code, string message) : base(message)
        {
            Code = code;
        }
    }
}
