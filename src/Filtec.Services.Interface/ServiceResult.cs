namespace Filtec.Services.Interface;

public record ServiceResult(bool Success, string? Error)
{
    public static ServiceResult Ok()               => new(true, null);
    public static ServiceResult Fail(string error) => new(false, error);
}
