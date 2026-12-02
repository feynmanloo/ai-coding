using AdminCli.Core.Output;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>公开元数据（无需凭据）。</summary>
internal sealed class MetaCommands(QoderContext qoder, CliOutput output)
{
    /// <summary>查询 Qoder 访问域名与公网出口 IP（用于配置防火墙白名单，无需 API Key）。</summary>
    [Command("get")]
    public async Task Get(CancellationToken cancellationToken = default)
    {
        var meta = await qoder.AnonymousClient.Public.GetPublicMetaAsync(QoderContext.Read, cancellationToken);
        output.Write(meta, SourceGenerationContext.Default.PublicMeta);
    }
}
