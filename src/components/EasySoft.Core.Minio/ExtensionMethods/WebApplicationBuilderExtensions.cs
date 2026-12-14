using EasySoft.Core.Minio.Assists;

namespace EasySoft.Core.Minio.ExtensionMethods;

public static class WebApplicationBuilderExtensions
{
    /// <summary>
    /// AddMinio
    /// </summary>
    /// <param name="builder">构建器</param>
    /// <returns></returns>
    public static WebApplicationBuilder AddMinio(this WebApplicationBuilder builder)
    {
        var configurator = ConfigAssist.GetConfigurator();

        var minioClient = new MinioClient()
            .WithEndpoint(configurator.GetEndpoint())
            .WithCredentials(configurator.GetAccessKey(), configurator.GetSecretKey());

        if (configurator.GetSsl())
        {
            minioClient = minioClient.WithSSL();
        }

        builder.Services.AddSingleton<IMinioClient>(minioClient.Build());

        return builder;
    }
}