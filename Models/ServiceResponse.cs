namespace AssetManagement_FrontEnd.Models;
public class ServiceResponse<T>
{
    public bool success { get; set; }
    public string message { get; set; } = string.Empty;
    public T? data { get; set; }
    public ApiError? errors { get; set; }
}

public class ApiError
{
    public string? detail { get; set; }
}