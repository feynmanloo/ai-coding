using AdminCli.Cli;
using AdminCli.Core.Output;
using WorkBuddy.Admin.Cli;
using WorkBuddy.Admin.Cli.Commands;

var app = ConsoleApp.Create();

app.ConfigureGlobalOptions((ref builder) =>
{
    var allowWrite = builder.AddGlobalOption<bool>("--allow-write", "启用写操作（默认只读）。会修改企业数据，请谨慎使用。");
    var enterpriseId = builder.AddGlobalOption<string>("--enterprise-id", "企业 ID，默认读取环境变量 WORKBUDDY_ENTERPRISE_ID。", "");
    var baseUrl = builder.AddGlobalOption<string>("--base-url", "API 地址，默认读取 WORKBUDDY_BASE_URL，否则为 https://api.copilot.tencent.com/api/v1。专享版/私有化部署需覆盖。", "");
    return new WorkBuddyGlobalOptions(allowWrite, enterpriseId, baseUrl);
});

// Explicit registrations only (AOT-safe); command class constructors are resolved from here.
using var services = new CliServiceProvider()
    .AddSingleton(() => CliOutput.Console)
    .AddSingleton(() => new WorkBuddyContext(CliInvocation.GlobalOptions<WorkBuddyGlobalOptions>));
ConsoleApp.ServiceProvider = services;

// Order matters: the error filter must wrap the read-only guard so a blocked write is rendered as exit code 5.
app.UseFilter<ErrorHandlingFilter>();
app.UseFilter<ReadOnlyGuardFilter>();

app.Add<UsersCommands>("users");
app.Add<MembersCommands>("members");
app.Add<EnterpriseCommands>("enterprise");
app.Add<MetricsCommands>("metrics");
app.Add<DashboardCommands>("dashboard");
app.Add<LicenseCommands>("license");
app.Add<UsageCommands>("usage");
app.Add<ModelsCommands>("models");
app.Add<GroupsCommands>("groups");
app.Add<SkillsCommands>("skills");
app.Add<ExpertsCommands>("experts");
app.Add<SessionLogsCommands>("session-logs");
app.Add<ObservabilityCommands>("observability");
app.Add<ResourcesCommands>("resources");
app.Add<ConnectorsCommands>("connectors");
app.Add<ConnectorPoliciesCommands>("connector-policies");
app.AddShared(CliOutput.Console);

await app.RunAsync(args);
