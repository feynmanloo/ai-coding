using AdminCli.Cli;
using AdminCli.Core.Output;
using Qoder.Admin.Cli;
using Qoder.Admin.Cli.Commands;
#if DOUBAO_FULL_COMMANDS
using Qoder.Admin.Cli.Doubao;
#endif

var app = ConsoleApp.Create();

app.ConfigureGlobalOptions((ref builder) =>
{
    var allowWrite = builder.AddGlobalOption<bool>("--allow-write", "启用写操作（默认只读）。会修改企业数据，请谨慎使用。");
    var orgId = builder.AddGlobalOption<string>("--org-id", "组织 ID，默认读取环境变量 QODER_ORG_ID。", "");
    var baseUrl = builder.AddGlobalOption<string>("--base-url", "API 地址，默认读取 QODER_BASE_URL，否则为 https://api.qoder.com。", "");
    return new QoderGlobalOptions(allowWrite, orgId, baseUrl);
});

// Explicit registrations only (AOT-safe); command class constructors are resolved from here.
using var services = new CliServiceProvider()
    .AddSingleton(() => CliOutput.Console)
    .AddSingleton(() => new QoderContext(CliInvocation.GlobalOptions<QoderGlobalOptions>));
ConsoleApp.ServiceProvider = services;

// Order matters: the error filter must wrap the read-only guard so a blocked write is rendered as exit code 5.
app.UseFilter<ErrorHandlingFilter>();
app.UseFilter<ReadOnlyGuardFilter>();

app.Add<MembersCommands>("members");
app.Add<InvitationsCommands>("invitations");
app.Add<InviteCodesCommands>("invite-codes");
app.Add<InviteLinkCommands>("invite-link");
app.Add<JoinRequestsCommands>("join-requests");
app.Add<GroupsCommands>("groups");
app.Add<BillingGroupsCommands>("billing-groups");
app.Add<ModelsCommands>("models");
app.Add<UsageCommands>("usage");
app.Add<ServiceAccountsCommands>("service-accounts");
app.Add<AiCodeCommands>("ai-code");
app.Add<MarketCommands>("market");
app.Add<MetaCommands>("meta");
#if DOUBAO_FULL_COMMANDS
app.Add("login", FullDoubaoAuth.LoginAsync);
app.Add("status", FullDoubaoAuth.StatusAsync);
app.Add("logout", FullDoubaoAuth.LogoutAsync);
#endif
app.AddShared(CliOutput.Console);

await app.RunAsync(args);
