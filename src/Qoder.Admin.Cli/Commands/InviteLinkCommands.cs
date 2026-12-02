using AdminCli.Core.Input;
using AdminCli.Core.Output;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>邀请链接开关。开启后才能创建邀请码（invite-codes），用户凭链接提交加入申请（join-requests）。仅 Global。</summary>
internal sealed class InviteLinkCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>获取邀请链接设置。未配置时 enabled 为 false。仅 Global，服务账号凭证不能调用。</summary>
    [Command("get")]
    public async Task Get(CancellationToken cancellationToken = default)
    {
        var settings = await qoder.Client.Members.GetInvitationLinkSettingsAsync(qoder.OrgId, QoderContext.Read, cancellationToken);
        output.Write(settings, Json.InvitationLinkSettings);
    }

    /// <summary>更新邀请链接设置（写操作）。启用或关闭邀请链接；关闭后已有邀请码和申请仍保留。</summary>
    /// <param name="enabled">是否启用邀请链接：true 或 false（必填）。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("update")]
    public async Task Update(
        string? enabled = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.UpdateInvitationLinkSettingsRequest)
            : new UpdateInvitationLinkSettingsRequest { Enabled = ParseBool(Options.Required(enabled, "--enabled"), "--enabled") };

        var settings = await qoder.Client.Members.UpdateInvitationLinkSettingsAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(settings, Json.InvitationLinkSettings);
    }

    private static bool ParseBool(string value, string option) => value.ToLowerInvariant() switch
    {
        "true" => true,
        "false" => false,
        _ => throw new AdminCli.Core.Errors.UsageException($"{option} 取值无效：'{value}'。可选值：true, false。"),
    };
}
