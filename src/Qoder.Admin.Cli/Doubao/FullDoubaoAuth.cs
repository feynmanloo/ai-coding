#if DOUBAO_FULL_COMMANDS
using AdminCli.Core.Output;

namespace Qoder.Admin.Cli.Doubao;

internal static class FullDoubaoAuth
{
    /// <summary>在浏览器完成 Casdoor 授权，可选获取 Qoder Key 和组织 ID。</summary>
    /// <param name="device">使用设备短轮询，不自动打开浏览器。</param>
    /// <param name="withApikey">同时获取并保存 Qoder Key 和组织 ID。</param>
    /// <param name="force">重新获取资源；需配合 --with-apikey。</param>
    /// <param name="cancellationToken">取消登录。</param>
    public static Task<int> LoginAsync(bool device = false, bool withApikey = false, bool force = false,
        CancellationToken cancellationToken = default)
    {
        var args = new List<string> { "login" };
        if (device) args.Add("--device");
        if (withApikey) args.Add("--with-apikey");
        if (force) args.Add("--force");
        return RunAsync(args.ToArray(), cancellationToken);
    }

    /// <summary>检查本地凭据能否访问 Qoder。</summary>
    public static Task<int> StatusAsync(CancellationToken cancellationToken) => RunAsync(["status"], cancellationToken);

    /// <summary>删除本地登录凭据，不吊销服务端绑定。</summary>
    public static Task<int> LogoutAsync(CancellationToken cancellationToken) => RunAsync(["logout"], cancellationToken);

    private static Task<int> RunAsync(string[] args, CancellationToken ct) => DoubaoApp.RunAsync(args, CliOutput.Console, "",
        Environment.GetEnvironmentVariable, DoubaoApp.CreateHandler, ct, DoubaoKeyStore.ForCurrentUser,
        DoubaoLogin.OpenDefaultBrowserAsync, text => { Console.Error.WriteLine(text); Console.Error.Flush(); });
}
#endif
