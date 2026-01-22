
using Amazon.S3;
using System.Text.Json;

namespace Service.S3;

internal class S3DataService(IAmazonS3 s3Client)
{
    private readonly IAmazonS3 _s3Client = s3Client;
    private const string BucketName = "josh-bello-portfolio-object-storage"; 

    public async Task<T?> GetDataAsync<T>(string key)
    {
        try
        {
            var response = await _s3Client.GetObjectAsync(BucketName, key);
            using var stream = response.ResponseStream;
            return await JsonSerializer.DeserializeAsync<T>(stream);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return default; // file does not exist
        }
    }
}
