using Amazon.S3;
using Amazon.S3.Model;
using Serilog;

namespace PostMon.CloudServices
{
    internal class AWSStoreManager : IStoreManager
    {
        private readonly IAmazonS3 client;

        public AWSStoreManager(IAmazonS3 client)
        {
            this.client = client;              
        }

        public async Task<bool> Store(string bucketName, string objectName, string filePath)
        {
            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = objectName,
                FilePath = filePath              
            };

            try
            {
                var response = await client.PutObjectAsync(request);
                if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    Log.Information($"Successfully uploaded {objectName} to {bucketName}.");
                    return true;
                }
                else
                {
                    Log.Warning($"Could not upload {objectName} to {bucketName}.");
                    return false;
                }
            }catch (Exception e)
            {
                Log.Error($"Exception occurred while attempting to upload {objectName} to {bucketName}.", e);

                return false;
            }
        }
    }
}
