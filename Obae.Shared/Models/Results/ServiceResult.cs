namespace Obae.Shared.Models.Results;

public class ServiceResult<T>
{
    public bool IsSuccess { get; }
    public string Message { get; set; }
    public T? Data { get; }

    public ServiceResult(bool isSuccess, string message, T? data)
    {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
    }
    
    public static ServiceResult<T> AsSuccess(T item)
    {
        return new ServiceResult<T>(true, string.Empty, item);
    }
    
    public static ServiceResult<T> AsFailure(string message) 
    {
        return new ServiceResult<T>(false, message, default);
    }
}