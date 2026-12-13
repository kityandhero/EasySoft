using EasySoft.Core.AdvanceNLog.Hosting.ExtensionMethods;
using EasySoft.Core.CacheCore.ExtensionMethods;
using EasySoft.Core.CacheImplementation.ExtensionMethods;
using EasySoft.Core.Data.ExtensionMethods;
using EasySoft.Core.ErrorLogTransceiver.Extensions;
using EasySoft.Core.GeneralLogTransceiver.Extensions;
using EasySoft.Core.Mapster.ExtensionMethods;
using EasySoft.Core.MediatR.ExtensionMethods;
using EasySoft.Core.Messaging.SlimMessageBus.Extensions;
using EasySoft.Core.MiniProfiler.Extensions;
using EasySoft.Core.SqlLogTransceiver.Extensions;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Configures;
using EasySoft.UtilityTools.Core.Extensions;
using EasySoft.UtilityTools.Standard.Extensions;
using EasySoft.UtilityTools.Standard.Interfaces;
using EasySoft.UtilityTools.Standard.Models;
using Microsoft.Extensions.Configuration;

namespace EasySoft.Core.Hosting.Framework.Kernel.Assists;

public static class HostBuilderAssist
{
    public static HostApplicationBuilder CreateBuilder(
        string[] args
    )
    {
        return CreateBuilder<DefaultStartUpConfigure>(args);
    }

    public static HostApplicationBuilder CreateBuilder<TStartUpConfigure>(
        string[] args
    ) where TStartUpConfigure : IStartUpConfigure
    {
        var builder = CreateBuilder<TStartUpConfigure>(
            Channel.Unknown,
            args
        );

        return builder;
    }

    public static HostApplicationBuilder CreateBuilder(
        IChannel channel,
        string[] args
    )
    {
        return CreateBuilder<DefaultStartUpConfigure>(channel, args);
    }

    public static HostApplicationBuilder CreateBuilder<TStartUpConfigure>(
        IChannel channel,
        string[] args
    ) where TStartUpConfigure : IStartUpConfigure
    {
        var builder = Host.CreateApplicationBuilder(args);

        // var builder = Host.CreateDefaultBuilder(args);

        StartupDescriptionMessageAssist.AddExecute(
            $"{nameof(CreateBuilder)}<{typeof(TStartUpConfigure).Name}>."
        );

        return CreateCore<TStartUpConfigure>(builder, channel);
    }

    private static HostApplicationBuilder CreateCore<TStartUpConfigure>(
        HostApplicationBuilder builder,
        IChannel channel
    ) where TStartUpConfigure : IStartUpConfigure
    {
        StartupDescriptionMessageAssist.AddExecute(
            $"{nameof(CreateCore)}."
        );

        StartUpConfigureInit<TStartUpConfigure>(builder.Configuration);

        HostEnvironmentAssist.SetEnvironment(builder.Environment);

        builder.Services.AddApplicationConfigureAssist(builder.Configuration);

        builder.Services.AddJsonSerializerSettings();

        builder.Services.AddSingleton<IHostEnvironment, HostingEnvironment>();

        builder.Services.AddAdvanceNLog(
            builder.Configuration,
            HostEnvironmentAssist.IsDevelopment()
        );

        builder.Services.AddAdvanceApplicationChannel(channel);

        builder.Services.AddHttpClient();

        builder.Services.AddEndpointsApiExplorer();

        #region Cache

        builder.Services.AddCacheCore(builder.Configuration);

        builder.Services.AddAdvanceCacheImplementation();

        #endregion

        builder.Services.AddAdvanceMapster();

        builder.Services.AddAdvanceMediatR();

        builder.Services.AddAdvanceMiniProfile(builder.Configuration);

        builder.Services.AddKernelMessagingWithJson();

        builder.Services.AddAssemblyBusinessServices();

        #region ErrorLogTransceiverProducer

        builder.AddErrorLogTransceiverCore();
        builder.AddErrorLogCollector();

        #endregion

        #region GeneralLogTransceiverProducer

        builder.AddGeneralLogTransceiverCore();
        builder.AddGeneralLogCollector();

        #endregion

        #region SqlLogTransceiverProducer

        builder.AddSqlLogTransceiverCore();
        builder.AddSqlLogCollector();

        #endregion

        return builder;
    }

    private static void StartUpConfigureInit<TStartUpConfigure>(
        IConfiguration configuration
    ) where TStartUpConfigure : IStartUpConfigure
    {
        typeof(TStartUpConfigure).Create<IStartUpConfigure>().Init(configuration);

        var startUpConfigureInfo = $"{typeof(TStartUpConfigure).Name}.{nameof(IStartUpConfigure.Init)}";

        StartupDescriptionMessageAssist.AddExecute(
            startUpConfigureInfo
        );
    }
}