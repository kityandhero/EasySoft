using EasySoft.Core.Hosting.Framework.Kernel.Assists;
using EasySoft.Core.Hosting.Framework.Kernel.Extensions.HostBuilderExtensions;
using EasySoft.UtilityTools.Core.Assists;

namespace EasySoft.Core.Hosting.Scheduler.Kernel.Assists;

public class HostingSchedulerApplicationAssist
{
    public static async Task RunAsync(
        string[] args,
        Action<HostApplicationBuilder> action
    )
    {
        var builder = HostBuilderAssist.CreateBuilder(args);

        var needRun = true;
        var consoleMode = false;

        var installPrefixConfigValue = HostingSchedulerConfigureAssist.GetInstallPrefix(
            builder.Configuration
        );

        StartupConfigMessageAssist.AddConfig(
            installPrefixConfigValue.ToArrowDescription()
        );

        var result = DescribeExecutableAssist.DescribeExecutable();

        var serviceName = (string.IsNullOrWhiteSpace(installPrefixConfigValue.Value)
                              ? ""
                              : $"{installPrefixConfigValue.Value}-")
                          + result.Data1;

        if (args.Length > 0)
        {
            switch (args[0].ToLowerInvariant())
            {
                case "--install":
                    needRun = false;

                    ScriptAssist.Generate(serviceName, false);

                    break;

                case "--install-all":
                    needRun = false;

                    ScriptAssist.Generate(serviceName, true);

                    break;

                case "--help" or "-h" or "-?":
                    needRun = false;

                    var helpText = PrintHelpAssist.BuildHelp(result.Data1);

                    Console.WriteLine(helpText);

                    break;

                case "--console":
                    // 继续往下，会在 Host 构建时跳过 AddWindowsService/AddSystemd
                    needRun = true;
                    consoleMode = true;

                    break;

                default:
                    Console.Error.WriteLine($"Unknown argument: '{args[0]}'");
                    Console.Error.WriteLine("Use --help to see supported arguments.");
                    break;
            }
        }

        if (needRun && consoleMode)
        {
            // 两个包在非目标平台上均自动 no-op；
            // 非服务上下文时都会回退为 ConsoleLifetime。
            builder.Services.AddWindowsService(o => o.ServiceName = serviceName);
            builder.Services.AddSystemd();
        }

        action?.Invoke(builder);

        var host = builder.BuildHost();

        if (needRun)
        {
            await host.RunAsync();
        }
    }
}