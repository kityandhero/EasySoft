using EasySoft.Core.AppSecurityVerification.Clients;
using EasySoft.Core.AppSecurityVerification.Detectors.Interfaces;
using EasySoft.Core.ChannelCheckTransceiver.Entities.implements;
using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Producers;
using EasySoft.UtilityTools.Core.Channels;
using EasySoft.UtilityTools.Core.Extensions;
using EasySoft.UtilityTools.Standard.Assists;
using EasySoft.UtilityTools.Standard.DataTransferObjects;
using EasySoft.UtilityTools.Standard.Exceptions;
using EasySoft.UtilityTools.Standard.Extensions;
using EasySoft.UtilityTools.Standard.Notifications;

namespace EasySoft.Core.AppSecurityVerification.Detectors.Implements;

/// <inheritdoc />
public class AppSecurityDetector : IAppSecurityDetector
{
    private readonly ILoggerFactory _loggerFactory;
    private readonly IWebHostEnvironment _environment;
    private readonly IMediator _mediator;
    private readonly IApplicationChannel _applicationChannel;
    private readonly IAppSecurityClient _appSecurityClient;
    private readonly IChannelCheckProducer _channelCheckProducer;

    /// <summary>
    /// 访问探测器
    /// </summary>
    /// <param name="loggerFactory"></param>
    /// <param name="environment"></param>
    /// <param name="mediator"></param>
    /// <param name="applicationChannel"></param>
    /// <param name="appSecurityClient"></param>
    /// <param name="channelCheckProducer"></param>
    public AppSecurityDetector(
        ILoggerFactory loggerFactory,
        IWebHostEnvironment environment,
        IMediator mediator,
        IApplicationChannel applicationChannel,
        IAppSecurityClient appSecurityClient,
        IChannelCheckProducer channelCheckProducer
    )
    {
        _loggerFactory = loggerFactory;
        _environment = environment;
        _mediator = mediator;
        _applicationChannel = applicationChannel;
        _appSecurityClient = appSecurityClient;
        _channelCheckProducer = channelCheckProducer;
    }

    /// <inheritdoc />
    public async Task ChannelCheck()
    {
        if (_environment.IsDevelopment())
        {
            var logger = _loggerFactory.CreateLogger<AppSecurityDetector>();

            logger.LogAdvancePrompt(
                $"send channel check exchange -> \"channel\":{_applicationChannel.GetChannel()}"
            );
        }

        await _channelCheckProducer.SendAsync(
            new ChannelCheckTransitiveMessage
            {
                Channel = _applicationChannel.GetChannel().Value
            }
        );
    }

    /// <inheritdoc />
    public async Task CredentialVerify()
    {
        var applicationConfigureAssist = ServiceProviderAssist.Resolve<ApplicationConfigureAssist>();

        var applicationIdConfigValue = applicationConfigureAssist.GetApplicationId();
        var applicationSecretConfigValue = applicationConfigureAssist.GetApplicationSecret();

        var appSecurityDto = new AppSecurityDto
        {
            AppId = applicationIdConfigValue.Value,
            AppSecret = applicationSecretConfigValue.Value,
            UnixTime = AppSecurityAssist.GetUnixTime(),
            Salt = AppSecurityAssist.GetSalt(),
            Channel = _applicationChannel.GetChannel().ToValue()
        };

        appSecurityDto = AppSecurityAssist.SignVerify(appSecurityDto);

        var logger = _loggerFactory.CreateLogger<AppSecurityDetector>();

        if (_environment.IsDevelopment())
        {
            logger.LogAdvancePrompt(
                $"Will verify AppSecurityDto -> {appSecurityDto.BuildInfo()}"
            );
        }

        var apiResponse = await _appSecurityClient.CredentialVerifyAsync(appSecurityDto);

        if (!apiResponse.IsSuccessStatusCode || apiResponse.Content == null)
        {
            var message = $"rpc {GetType().Name}.{nameof(CredentialVerify)} call fail";

            logger.LogAdvanceError(message);

            throw new UnknownException(message);
        }

        var result = apiResponse.Content;

        if (!result.Success || result.Data == null)
        {
            var message = $"rpc get none AppPublicKey -> {result.Message}.";

            logger.LogAdvanceError(message);

            throw new UnknownException(message);
        }

        ApplicationSecurityClientConfigure.SetPublicKey(result.Data.Key);

        var appSecurityFirstVerifyNotification = new AppSecurityFirstVerifyNotification(true);

        if (_environment.IsDevelopment())
        {
            logger.LogAdvancePrompt(
                $"Send mediator Notification {nameof(AppSecurityFirstVerifyNotification)} -> {appSecurityFirstVerifyNotification.BuildInfo()}"
            );
        }

        await _mediator.Publish(appSecurityFirstVerifyNotification);
    }
}