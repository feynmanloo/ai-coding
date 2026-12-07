using System.Reflection;
using AdminCli.Core.Output;
using Qoder.Admin.Cli.Doubao;

var version = typeof(DoubaoApp).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cancellation.Cancel(); };
return await DoubaoApp.RunAsync(args, CliOutput.Console, version, Environment.GetEnvironmentVariable, DoubaoApp.CreateHandler,
    cancellation.Token, DoubaoKeyStore.ForCurrentUser, DoubaoLogin.OpenDefaultBrowserAsync, text =>
    {
        Console.Error.WriteLine(text);
        Console.Error.Flush();
    });
