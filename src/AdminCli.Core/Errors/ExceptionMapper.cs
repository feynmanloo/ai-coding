using System.ComponentModel.DataAnnotations;

namespace AdminCli.Core.Errors;

/// <summary>Maps product-agnostic exceptions to <see cref="CliException"/>. Products map their SDK exceptions first.</summary>
public static class ExceptionMapper
{
    public static CliException Map(Exception exception) => exception switch
    {
        CliException cli => cli,
        HttpRequestException http => new CliException(ExitCodes.Network, $"网络请求失败：{http.Message}", http),
        TaskCanceledException { InnerException: TimeoutException } timeout =>
            new CliException(ExitCodes.Network, "请求超时。", timeout),
        TimeoutException timeout => new CliException(ExitCodes.Network, "请求超时。", timeout),
        ValidationException validation => new UsageException(validation.Message, validation),
        ArgumentException argument => new UsageException(argument.Message, argument),
        FormatException format => new UsageException(format.Message, format),
        _ => new CliException(ExitCodes.InternalError, $"内部错误：{exception.GetType().Name}: {exception.Message}", exception),
    };
}
