using System.Reflection;
using AdminCli.Core.Output;
using Qoder.Admin.Cli.Doubao;

var version = typeof(DoubaoApp).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
return await DoubaoApp.RunAsync(args, CliOutput.Console, version, Environment.GetEnvironmentVariable, DoubaoApp.CreateHandler);
