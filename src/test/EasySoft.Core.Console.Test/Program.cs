using EasySoft.Core.Hosting.Framework.Kernel.Assists;
using EasySoft.Core.Hosting.Framework.Kernel.Extensions.HostBuilderExtensions;
using EasySoft.UtilityTools.Core.Assists;
using Microsoft.Extensions.Hosting;

var hostBuilder = HostBuilderAssist.CreateBuilder(args);

var host = hostBuilder.BuildHost();

LoggerAssist.Debug("Debug");

await host.RunAsync();