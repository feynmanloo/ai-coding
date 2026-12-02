using AdminCli.Cli;
using AdminCli.Core.Output;
using Trae.Admin.Cli;
using Trae.Admin.Cli.Commands;

var app = ConsoleApp.Create();

app.ConfigureGlobalOptions((ref builder) =>
{
    var allowWrite = builder.AddGlobalOption<bool>("--allow-write", "启用写操作（默认只读）。会修改企业数据，请谨慎使用。");
    var baseUrl = builder.AddGlobalOption<string>("--base-url", "API 地址，默认读取 TRAE_BASE_URL，否则为 https://console.enterprise.trae.cn（专属域名企业用自己的域名）。", "");
    return new TraeGlobalOptions(allowWrite, baseUrl);
});

// Explicit registrations only (AOT-safe); command class constructors are resolved from here.
using var services = new CliServiceProvider()
    .AddSingleton(() => CliOutput.Console)
    .AddSingleton(() => new TraeContext(CliInvocation.GlobalOptions<TraeGlobalOptions>));
ConsoleApp.ServiceProvider = services;

// Order matters: the error filter must wrap the read-only guard so a blocked write is rendered as exit code 5.
app.UseFilter<ErrorHandlingFilter>();
app.UseFilter<ReadOnlyGuardFilter>();

app.Add<UsersCommands>("users");
app.Add<DepartmentsCommands>("departments");
app.Add<StatsCommands>("stats");
app.Add<AuditCommands>("audit");
app.AddShared(CliOutput.Console);

await app.RunAsync(args);
