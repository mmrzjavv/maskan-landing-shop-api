using System.Net;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Landing.Application.Common.Models;
using Landing.Application.Features.Attachment.DTOs;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace Landing.Application.Features.Attachment.Services
{
    public class AttachmentManager : IAttachment
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;
        private readonly string _endpointUrl;

        public AttachmentManager(IConfiguration configuration)
        {

            // Read from configuration - required values
            _bucketName = configuration["LiaraStorage:BucketName"] 
                ?? throw new InvalidOperationException("LiaraStorage:BucketName is not configured in appsettings.json");
            
            var accessKey = configuration["LiaraStorage:AccessKey"]
                ?? throw new InvalidOperationException("LiaraStorage:AccessKey is not configured in appsettings.json");
            
            var secretKey = configuration["LiaraStorage:SecretKey"]
                ?? throw new InvalidOperationException("LiaraStorage:SecretKey is not configured in appsettings.json");

            _endpointUrl = configuration["LiaraStorage:EndpointUrl"]
                ?? throw new InvalidOperationException("LiaraStorage:EndpointUrl is not configured in appsettings.json");

            var credentials = new BasicAWSCredentials(accessKey, secretKey);

            var config = new AmazonS3Config
            {
                ServiceURL = _endpointUrl,
                ForcePathStyle = true // Required for S3-compatible services like Liara
            };

            _s3Client = new AmazonS3Client(credentials, config);
        }

        public async Task<OperationResult<dynamic>> Upload(AttachmentDto? file, AttachmentType attachmentType)
        {
            var result = new OperationResult<dynamic>("Upload File");

            try
            {
                if (file?.FileData == null || file.FileData.Length == 0)
                {
                    return result.Failed("File is null or empty", HttpStatusCode.BadRequest);
                }

                var fileName = GenerateFileName(file.FileData.FileName, attachmentType);

                using var stream = file.FileData.OpenReadStream();
                var putRequest = new PutObjectRequest
                {
                    BucketName = _bucketName,
                    Key = fileName,
                    InputStream = stream,
                    ContentType = file.FileData.ContentType
                };

                var response = await _s3Client.PutObjectAsync(putRequest);

                if (response.HttpStatusCode == HttpStatusCode.OK)
                {
                    var permanentUrl = GetPermanentUrlAsync(fileName);

                    var uploadResult = new
                    {
                        FileName = fileName,
                        Url = permanentUrl,
                        ContentType = file.FileData.ContentType,
                        Size = file.FileData.Length
                    };

                    return result.Succeed("File uploaded successfully", HttpStatusCode.OK, uploadResult);
                }

                return result.Failed("Failed to upload file", response.HttpStatusCode);
            }
            catch (AmazonS3Exception ex)
            {
                return result.Failed("S3 error occurred", ex.Message, HttpStatusCode.InternalServerError);
            }
            catch (Exception ex)
            {
                return result.Failed("Error uploading file", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult<string>> Delete(string filename, AttachmentType attachmentType)
        {
            var result = new OperationResult<string>("Delete File");

            try
            {
                var deleteRequest = new DeleteObjectRequest
                {
                    BucketName = _bucketName,
                    Key = filename
                };

                var response = await _s3Client.DeleteObjectAsync(deleteRequest);

                if (response.HttpStatusCode == HttpStatusCode.NoContent ||
                    response.HttpStatusCode == HttpStatusCode.OK)
                {
                    return result.Succeed("File deleted successfully", HttpStatusCode.OK);
                }

                return result.Failed("Failed to delete file", response.HttpStatusCode);
            }
            catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return result.Failed("File not found", ex.Message, HttpStatusCode.NotFound);
            }
            catch (AmazonS3Exception ex)
            {
                return result.Failed("S3 error occurred", ex.Message, HttpStatusCode.InternalServerError);
            }
            catch (Exception ex)
            {
                return result.Failed("Error deleting file", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public Task<OperationResult<string>> GeneratePresignedUrl(string filename, AttachmentType attachmentType)
        {
            var result = new OperationResult<string>("Generate Presigned URL");

            try
            {
                var request = new GetPreSignedUrlRequest
                {
                    BucketName = _bucketName,
                    Key = filename,
                    Expires = DateTime.UtcNow.AddHours(1)
                };

                var url = _s3Client.GetPreSignedURL(request);

                return Task.FromResult(result.Succeed("Presigned URL generated successfully", HttpStatusCode.OK, url));
            }
            catch (AmazonS3Exception ex)
            {
                return Task.FromResult(result.Failed("S3 error occurred", ex.Message, HttpStatusCode.InternalServerError));
            }
            catch (Exception ex)
            {
                return Task.FromResult(result.Failed("Error generating presigned URL", ex.Message, HttpStatusCode.InternalServerError));
            }
        }

        public Task<OperationResult<string>> GetPermanentUrl(string filename, AttachmentType attachmentType)
        {
            var result = new OperationResult<string>("Get Permanent URL");

            try
            {
                var url = GetPermanentUrlAsync(filename);
                return Task.FromResult(result.Succeed("Permanent URL retrieved successfully", HttpStatusCode.OK, url));
            }
            catch (Exception ex)
            {
                return Task.FromResult(result.Failed("Error getting permanent URL", ex.Message, HttpStatusCode.InternalServerError));
            }
        }

        public async Task<OperationResult<string>> ListFiles(AttachmentType? attachmentType = null)
        {
            var result = new OperationResult<string>("List Files");

            try
            {
                var listRequest = new ListObjectsV2Request
                {
                    BucketName = _bucketName
                };

                var response = await _s3Client.ListObjectsV2Async(listRequest);
                var files = new List<string>();

                foreach (var entry in response.S3Objects)
                {
                    if (attachmentType.HasValue)
                    {
                        var fileType = RecognizeAttachmentType(entry.Key);
                        if (fileType == attachmentType.Value)
                        {
                            files.Add(entry.Key);
                        }
                    }
                    else
                    {
                        files.Add(entry.Key);
                    }
                }
                var filesJson = JsonSerializer.Serialize(files);

                return result.Succeed("Files listed successfully", HttpStatusCode.OK, filesJson);
            }
            catch (AmazonS3Exception ex)
            {
                return result.Failed("S3 error occurred", ex.Message, HttpStatusCode.InternalServerError);
            }
            catch (Exception ex)
            {
                return result.Failed("Error listing files", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        public async Task<OperationResult<(byte[] data, string contentType)?>> Download(string filename, AttachmentType attachmentType)
        {
            var result = new OperationResult<(byte[] data, string contentType)?>("Download File");

            try
            {
                var getRequest = new GetObjectRequest
                {
                    BucketName = _bucketName,
                    Key = filename
                };

                using var response = await _s3Client.GetObjectAsync(getRequest);
                using var memoryStream = new MemoryStream();
                await response.ResponseStream.CopyToAsync(memoryStream);
                var data = memoryStream.ToArray();
                var contentType = response.Headers.ContentType ?? "application/octet-stream";

                return result.Succeed("File downloaded successfully", HttpStatusCode.OK, ((byte[] data, string contentType)?)(data, contentType));
            }
            catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                return result.Failed("File not found", ex.Message, HttpStatusCode.NotFound);
            }
            catch (AmazonS3Exception ex)
            {
                return result.Failed("S3 error occurred", ex.Message, HttpStatusCode.InternalServerError);
            }
            catch (Exception ex)
            {
                return result.Failed("Error downloading file", ex.Message, HttpStatusCode.InternalServerError);
            }
        }

        private string GetPermanentUrlAsync(string fileName)
        {
            // Construct permanent URL based on the endpoint URL
            // Format: https://{bucketName}.{host}/{fileName}
            var endpointUri = new Uri(_endpointUrl);
            var host = endpointUri.Host;
            return $"https://{_bucketName}.{host}/{fileName}";
        }

        private string GenerateFileName(string originalFileName, AttachmentType attachmentType)
        {
            var extension = System.IO.Path.GetExtension(originalFileName);
            var fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(originalFileName);
            var uniqueId = Guid.NewGuid().ToString("N").Substring(0, 8);
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");

            return $"{attachmentType.ToString().ToLower()}/{fileNameWithoutExtension}_{timestamp}_{uniqueId}{extension}";
        }

        private static AttachmentType RecognizeAttachmentType(string filename)
        {
            var extension = System.IO.Path.GetExtension(filename).ToLowerInvariant();
            return extension switch
            {
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".webp" => AttachmentType.Image,
                ".mov" or ".mp4" or ".avi" or ".mkv" => AttachmentType.Video,
                ".pdf" => AttachmentType.Pdf,
                _ => AttachmentType.Image
            };
        }
    }
}
