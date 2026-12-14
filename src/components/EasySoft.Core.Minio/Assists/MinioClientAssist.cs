using EasySoft.UtilityTools.Core.Assists;
using EasySoft.UtilityTools.Standard.Assists;
using EasySoft.UtilityTools.Standard.Enums;
using EasySoft.UtilityTools.Standard.Extensions;
using EasySoft.UtilityTools.Standard.Result.Implements;

namespace EasySoft.Core.Minio.Assists;

public static class MinioClientAssist
{
    public static MinioClient GetMinioClient()
    {
        return ServiceProviderAssist.Resolve<MinioClient>();
    }

    public static async Task<ExecutiveResult> PutObjectAsync(string bucketName, string objectName, string contentType)
    {
        try
        {
            var minioClient = ServiceProviderAssist.Resolve<MinioClient>();

            // Make a bucket on the server, if not already present.
            var found = await minioClient.BucketExistsAsync(new BucketExistsArgs().WithBucket(bucketName));

            if (!found)
            {
                await minioClient.MakeBucketAsync(new MakeBucketArgs().WithBucket(bucketName));
            }

            var putObjectArgs = new PutObjectArgs()
                .WithBucket(bucketName)
                .WithFileName(objectName)
                .WithContentType(contentType);

            // Upload a file to bucket.
            await minioClient.PutObjectAsync(putObjectArgs);

            return ExecutiveResultAssist.CreateOk();
        }
        catch (MinioException e)
        {
            return new ExecutiveResult(ReturnCode.Exception.ToMessage(e.Message));
        }
    }
}