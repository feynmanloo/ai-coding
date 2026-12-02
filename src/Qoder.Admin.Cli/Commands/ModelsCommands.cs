using AdminCli.Core.Errors;
using AdminCli.Core.Input;
using AdminCli.Core.Output;
using ConsoleAppFramework;

namespace Qoder.Admin.Cli.Commands;

/// <summary>官方模型可见范围策略（Enterprise，仅支持 Organization API Key）。</summary>
internal sealed class ModelsCommands(QoderContext qoder, CliOutput output)
{
    private static SourceGenerationContext Json => SourceGenerationContext.Default;

    /// <summary>列出模型：查询各场景下的档位（level）和新模型（modelKey）及其在本组织的可见范围策略（组织配置，非某用户最终可见的模型）。可管理的 level/modelKey 以本命令结果为准，请勿硬编码。</summary>
    /// <param name="scenarioType">只返回指定场景：general、experts、qoderwork；省略时按此顺序返回全部三项。</param>
    [Command("list")]
    public async Task List(string? scenarioType = null, CancellationToken cancellationToken = default)
    {
        var scenario = Options.ParseEnum(
            scenarioType, ListOfficialModelsScenarioTypeExtensions.ToEnum, ListOfficialModelsScenarioTypeExtensions.ToValueString, "--scenario-type");
        var result = await qoder.Client.Models.ListOfficialModelsAsync(qoder.OrgId, scenario, QoderContext.Read, cancellationToken);
        output.Write(result, Json.ListOfficialModelsResponse);
    }

    /// <summary>获取新模型默认可见性：后续新发布的档位和新模型是否默认对本组织可见（从未设置时 defaultVisible 为 true）。</summary>
    [Command("new-model-default get")]
    public async Task NewModelDefaultGet(CancellationToken cancellationToken = default)
    {
        var result = await qoder.Client.Models.GetNewModelDefaultVisibilityAsync(qoder.OrgId, QoderContext.Read, cancellationToken);
        output.Write(result, Json.ModelNewModelDefaultVisibility);
    }

    /// <summary>更新新模型默认可见性（写操作）。仅作用于此后首次发布的目标：true 按 all 全组织可见；false 写入 scope none 全组织不可见。不回溯、不覆盖已有策略（改回 true 后已写入 none 的目标需用 models update-policy 修改）。</summary>
    /// <param name="defaultVisible">必填，true 或 false。</param>
    /// <param name="body">完整请求体 JSON（内联、@文件 或 - 表示标准输入），提供时忽略其他选项。</param>
    [Command("new-model-default set")]
    public async Task NewModelDefaultSet(
        string? defaultVisible = null,
        string? body = null,
        CancellationToken cancellationToken = default)
    {
        var request = body is not null
            ? BodyReader.Read(body, Json.UpdateNewModelDefaultVisibilityRequest)
            : new UpdateNewModelDefaultVisibilityRequest
            {
                DefaultVisible = bool.TryParse(Options.Required(defaultVisible, "--default-visible"), out var visible)
                    ? visible
                    : throw new UsageException($"--default-visible 取值无效：'{defaultVisible}'。可选值：true, false。"),
            };

        var result = await qoder.Client.Models.UpdateNewModelDefaultVisibilityAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.ModelNewModelDefaultVisibility);
    }

    /// <summary>批量更新模型策略（写操作）。请求体见 UpdateOfficialModelPoliciesRequest：{"policies":[{"scenarioType":"general|experts|qoderwork","level" 或 "modelKey"（二选一，须存在于 models list 结果）,"scope":"all|none|group|exclude_group","groupIds":[...]}]}。只替换列出的目标；group/exclude_group 需至少 1 个 groupIds，all/none 省略或传 []；同一目标不得重复；从 list 复制时删除 displayName 并补 scenarioType。整批校验失败返回 400 不写入；写入非单一事务，5xx/超时后请先 models list 确认现状再重试（幂等）。</summary>
    /// <param name="body">请求体 JSON（内联、@文件 或 - 表示标准输入）。</param>
    [Command("update-policy")]
    public async Task UpdatePolicy(string body, CancellationToken cancellationToken = default)
    {
        var request = BodyReader.Read(body, Json.UpdateOfficialModelPoliciesRequest);
        var result = await qoder.Client.Models.UpdateOfficialModelPoliciesAsync(qoder.OrgId, request, QoderContext.Write, cancellationToken);
        output.Write(result, Json.UpdateOfficialModelPoliciesResponse);
    }
}
