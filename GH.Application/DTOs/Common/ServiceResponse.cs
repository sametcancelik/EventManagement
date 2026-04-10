using System.Collections.Generic;

namespace GH.Application.DTOs.Common;

public class ServiceResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string> Errors { get; set; } = new();

    public static ServiceResponse Success(string message = "İşlem başarılı.")
    {
        return new ServiceResponse { IsSuccess = true, Message = message };
    }

    public static ServiceResponse Fail(string error, string message = "Hata oluştu.")
    {
        return new ServiceResponse
        {
            IsSuccess = false,
            Message = message,
            Errors = new List<string> { error }
        };
    }

    public static ServiceResponse Fail(List<string> errors, string message = "Hata oluştu.")
    {
        return new ServiceResponse { IsSuccess = false, Message = message, Errors = errors };
    }
}

public class ServiceResponse<T> : ServiceResponse
{
    public T? Data { get; set; }

    public static ServiceResponse<T> Success(T data, string message = "İşlem başarılı.")
    {
        return new ServiceResponse<T> { IsSuccess = true, Data = data, Message = message };
    }

    public new static ServiceResponse<T> Fail(string error, string message = "Hata oluştu.")
    {
        return new ServiceResponse<T>
        {
            IsSuccess = false,
            Message = message,
            Errors = new List<string> { error }
        };
    }

    public new static ServiceResponse<T> Fail(List<string> errors, string message = "Hata oluştu.")
    {
        return new ServiceResponse<T> { IsSuccess = false, Message = message, Errors = errors };
    }
}
