using EasySoft.Core.AccessWayTransceiver.Collectors;
using EasySoft.Core.AccessWayTransceiver.Extensions;
using EasySoft.Core.AdvanceNLog.AspNetCore.ExtensionMethods;
using EasySoft.Core.ChannelCheckTransceiver.Extensions;
using EasySoft.Core.ErrorLogTransceiver.Collectors;
using EasySoft.Core.ErrorLogTransceiver.Extensions;
using EasySoft.Core.GeneralLogTransceiver.Collectors;
using EasySoft.Core.GeneralLogTransceiver.Extensions;
using EasySoft.Core.GeneralLogTransceiver.Test;
using EasySoft.Core.Messaging.SlimMessageBus.Extensions;
using EasySoft.Core.SqlLogTransceiver.Collectors;
using EasySoft.Core.SqlLogTransceiver.Extensions;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Core.Channels;
using EasySoft.UtilityTools.Core.Extensions;
using EasySoft.UtilityTools.Standard.Messages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IApplicationChannel>(
    new ApplicationChannel().SetChannel(ChannelCollection.GeneralLogTransceiverTestApplication)
);

HostEnvironmentAssist.SetEnvironment(builder.Environment);

builder.AddAdvanceNLog();

#region RabbitMQ Build

builder.Services.AddKernelMessagingWithJson();

builder.AddAccessWayTransceiverCore();
builder.AddAccessWayCollector();
builder.AddAccessWayConsumer<CustomAccessWayConsumer>();

builder.AddGeneralLogTransceiverCore();
builder.AddGeneralLogCollector();
builder.AddGeneralLogConsumer<CustomGeneralLogConsumer>();

builder.AddErrorLogTransceiverCore();
builder.AddErrorLogCollector();
builder.AddErrorLogConsumer<CustomErrorLogConsumer>();

builder.AddSqlLogTransceiverCore();
builder.AddSqlLogCollector();
builder.AddSqlLogConsumer<CustomSqlLogConsumer>();

// builder.AddSqlLogRabbitMQOnlyProducer();

// builder.AddChannelCheckCollector();

#endregion

var app = builder.Build();

LoggerAssist.SetLogger(app.Logger);

#region RabbitMQ Test Producer

var accessWayCollector = app.Services.GetRequiredService<AccessWayCollector>();
var generalCollector = app.Services.GetRequiredService<GeneralLogCollector>();
var errorLogCollector = app.Services.GetRequiredService<ErrorLogCollector>();
var sqlLogCollector = app.Services.GetRequiredService<SqlLogCollector>();

app.Lifetime.ApplicationStarted.Register(() =>
    {
        _ = Task.Run(async () =>
            {
                await Task.Delay(5000);

                for (var i = 0; i < 100; i++)
                {
                    accessWayCollector.Publish(
                        new AccessWayTransitiveMessage
                        {
                            GuidTag = $"test-access-way-{i}"
                        }
                    );

                    generalCollector.Publish(
                        new GeneralLogTransitiveMessage
                        {
                            Message = $"test-general-{i}"
                        }
                    );

                    errorLogCollector.Publish(
                        new ErrorLogTransitiveMessage
                        {
                            Message = $"test-error-{i}"
                        }
                    );

                    sqlLogCollector.Publish(
                        new SqlLogTransitiveMessage
                        {
                            CommandString = $"test-sql-{i}"
                        }
                    );
                }

                app.Logger.LogAdvanceInfo(
                    $"MainQueued: {errorLogCollector.GetMetrics().MainQueued.ToString()}"
                );

                app.Logger.LogAdvanceInfo(
                    $"FileSink: {errorLogCollector.GetMetrics().FileSink.CurrentQueued.ToString()}"
                );

                app.Logger.LogAdvanceInfo(
                    $"TransferSink: {errorLogCollector.GetMetrics().TransferSink.CurrentQueued.ToString()}"
                );

                app.Logger.LogAdvanceInfo("[Test] 100条已投递，等待3秒让消费落盘...");

                await Task.Delay(3000); // 关键：等消费者跑完

                app.Logger.LogAdvanceInfo("[Test] 等待结束");
            }
        );
    }
);

#endregion

app.Run();