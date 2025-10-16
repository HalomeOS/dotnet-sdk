using System.Text;
using Newtonsoft.Json;
using GuangYuYun.Sdk.Models;
using GuangYuYun.Sdk.Exceptions;
using GuangYuYun.Sdk.Utils;

namespace GuangYuYun.Sdk;

/// <summary>
/// GuangYuYun API客户端
/// </summary>
public class GuangYuYunClient : IDisposable
{
    private const string DefaultBaseUrl = "https://gw.halome.cc";
    private const string CreateTokenEndpoint = "/u/createToken"; // 创建Token
    private const string LargeFileUploadEndpoint = "/v1/addLargeFile"; // 大文件上传
    private const string FileDownloadEndpoint = "/v1/cat"; // 下载
    
    private readonly string _baseUrl;
    private readonly HttpClient _httpClient;
    private string? _authToken; // 统一的认证token
    
    /// <summary>
    /// 使用默认配置创建客户端
    /// </summary>
    public GuangYuYunClient()
    {
        _baseUrl = DefaultBaseUrl;
        _httpClient = new HttpClient();
    }
    
    /// <summary>
    /// 使用自定义基础URL创建客户端
    /// </summary>
    public GuangYuYunClient(string baseUrl)
    {
        _baseUrl = baseUrl;
        _httpClient = new HttpClient();
    }
    
    /// <summary>
    /// 设置认证Token
    /// </summary>
    public void SetAuthToken(string authToken)
    {
        _authToken = authToken;
    }
    
    /// <summary>
    /// 获取当前认证Token
    /// </summary>
    public string? GetAuthToken()
    {
        return _authToken;
    }
    
    /// <summary>
    /// 检查是否已设置认证Token
    /// </summary>
    public bool HasAuthToken()
    {
        return !string.IsNullOrWhiteSpace(_authToken);
    }
    
    /// <summary>
    /// 清除认证Token
    /// </summary>
    public void ClearAuthToken()
    {
        _authToken = null;
    }
    
    /// <summary>
    /// 创建Token
    /// </summary>
    public async Task<TokenResponse> CreateTokenAsync(string account, string apiKey, long expireTime)
    {
        var request = new TokenRequest(account, apiKey, expireTime);
        return await CreateTokenAsync(request);
    }
    
    /// <summary>
    /// 创建Token
    /// </summary>
    public async Task<TokenResponse> CreateTokenAsync(TokenRequest request)
    {
        ValidateRequest(request);
        
        try
        {
            var url = _baseUrl + CreateTokenEndpoint;
            var jsonRequest = JsonConvert.SerializeObject(request);
            
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.SendAsync(httpRequest);
            var responseBody = await response.Content.ReadAsStringAsync();
            
            var tokenResponse = JsonConvert.DeserializeObject<TokenResponse>(responseBody);
            if (tokenResponse == null)
            {
                throw new GuangYuYunException("Failed to deserialize token response");
            }
            
            if (!tokenResponse.IsSuccess())
            {
                throw new GuangYuYunException(tokenResponse.Code ?? 0, 
                    $"Failed to create token: {tokenResponse.Message}", 0);
            }
            
            return tokenResponse;
        }
        catch (HttpRequestException ex)
        {
            throw new GuangYuYunException($"Network error: {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            throw new GuangYuYunException($"JSON parsing error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// 上传大文件分片
    /// </summary>
    public async Task<LargeFileUploadResponse> UploadLargeFileChunkAsync(LargeFileUploadRequest request)
    {
        ValidateLargeFileUploadRequest(request);
        
        try
        {
            var url = _baseUrl + LargeFileUploadEndpoint;
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 准备发送HTTP请求到: {url}");
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 请求头 - FileStartIndex: {request.FileStartIndex}, FileSize: {request.FileSize}, FileName: {request.FileName}");
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 请求头 - FileMd5: {request.FileMd5}, AuthToken: {request.AuthToken?.Substring(0, Math.Min(10, request.AuthToken?.Length ?? 0))}...");
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 请求体大小: {request.FileData?.Length} 字节");
            
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            
            // 设置请求头
            httpRequest.Headers.Add("FileStartIndex", request.FileStartIndex?.ToString());
            httpRequest.Headers.Add("FileSize", request.FileSize?.ToString());
            httpRequest.Headers.Add("FileName", request.FileName);
            httpRequest.Headers.Add("FileMd5", request.FileMd5);
            httpRequest.Headers.Add("AuthToken", request.AuthToken);
            
            if (!string.IsNullOrWhiteSpace(request.NotificationLink))
            {
                httpRequest.Headers.Add("NotificationLink", request.NotificationLink);
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 请求头 - NotificationLink: {request.NotificationLink}");
            }
            
            // 设置文件数据
            httpRequest.Content = new ByteArrayContent(request.FileData!);
            httpRequest.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 发送HTTP请求...");
            
            var response = await _httpClient.SendAsync(httpRequest);
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] HTTP响应状态: {response.StatusCode}");
            
            var responseBody = await response.Content.ReadAsStringAsync();
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] HTTP响应内容: {responseBody}");
            
            var uploadResponse = JsonConvert.DeserializeObject<LargeFileUploadResponse>(responseBody);
            if (uploadResponse == null)
            {
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误: 无法解析服务器响应");
                throw new GuangYuYunException("Failed to deserialize upload response");
            }
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 解析响应成功: Code={uploadResponse.Code}, Message={uploadResponse.Message}");
            
            // 对于错误码7（文件索引错误），不抛出异常，直接返回响应对象
            // 让调用方处理这种情况
            if (!uploadResponse.IsSuccess() && uploadResponse.Code != 7)
            {
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 上传失败，错误代码: {uploadResponse.Code}");
                throw new GuangYuYunException(uploadResponse.Code ?? 0, 
                    $"Failed to upload file chunk: {uploadResponse.Message}", 0);
            }
            
            return uploadResponse;
        }
        catch (HttpRequestException ex)
        {
            throw new GuangYuYunException($"Network error: {ex.Message}", ex);
        }
        catch (JsonException ex)
        {
            throw new GuangYuYunException($"JSON parsing error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// 上传大文件（支持断点续传）
    /// </summary>
    public async Task<LargeFileUploadResponse> UploadLargeFileAsync(string filePath, string authToken, 
                                                                   int? chunkSize = null, string? notificationLink = null, string? originalFileName = null)
    {
        if (!File.Exists(filePath))
        {
            throw new GuangYuYunException("File does not exist");
        }
        
        if (string.IsNullOrWhiteSpace(authToken))
        {
            throw new GuangYuYunException("AuthToken cannot be null or empty");
        }
        
        // 使用默认分片大小
        if (chunkSize == null)
        {
            chunkSize = FileUtils.GetMinChunkSize();
        }
        
        // 验证分片大小
        if (!FileUtils.IsValidChunkSize(chunkSize.Value))
        {
            throw new GuangYuYunException("Chunk size must be between 1MB and 10MB");
        }
        
        try
        {
            var fileName = originalFileName ?? Path.GetFileName(filePath);
            var fileMd5 = FileUtils.CalculateMD5(filePath);
            var fileSize = new FileInfo(filePath).Length;
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 开始上传大文件: {fileName}");
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 文件路径: {filePath}");
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 文件大小: {fileSize} 字节, MD5: {fileMd5}");
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 分片大小: {chunkSize} 字节");
            
            var currentIndex = 0L;
            var chunkNumber = 1;
            LargeFileUploadResponse? lastResponse = null;
            
            while (currentIndex < fileSize)
            {
                // 计算当前分片大小
                var currentChunkSize = (int)Math.Min(chunkSize.Value, fileSize - currentIndex);
                
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 上传分片 #{chunkNumber}: 位置 {currentIndex}-{currentIndex + currentChunkSize - 1}, 大小 {currentChunkSize} 字节");
                
                // 读取文件分片
                var chunkData = FileUtils.ReadFileChunk(filePath, currentIndex, currentChunkSize);
                
                // 创建上传请求
                var request = new LargeFileUploadRequest
                {
                    FileName = fileName,
                    FileMd5 = fileMd5,
                    FileSize = fileSize,
                    FileStartIndex = currentIndex,
                    AuthToken = authToken,
                    NotificationLink = notificationLink,
                    FileData = chunkData
                };
                
                // 上传分片
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 发送分片 #{chunkNumber} 到服务器...");
                lastResponse = await UploadLargeFileChunkAsync(request);
                
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 分片 #{chunkNumber} 响应: Code={lastResponse.Code}, Message={lastResponse.Message}");
                
                if (lastResponse.IsSuccess())
                {
                    currentIndex = lastResponse.GetFileIndexAsLong();
                    chunkNumber++;
                    
                    Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 分片 #{chunkNumber - 1} 上传成功，下一个位置: {currentIndex}");
                    
                    if (lastResponse.IsUploadComplete())
                    {
                        Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 文件上传完成！");
                        break;
                    }
                }
                else
                {
                    Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 分片 #{chunkNumber} 上传失败，错误代码: {lastResponse.Code}");
                    
                    // 检查返回值是否为7（文件索引错误，需要从特定位置继续上传）
                    if (lastResponse.Code == 7)
                    {
                        var serverFileIndex = lastResponse.GetFileIndexAsLong();
                        Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 服务器要求从位置 {serverFileIndex} 继续上传");
                        
                        if (serverFileIndex > currentIndex)
                        {
                            currentIndex = serverFileIndex;
                            // 重新计算分片号
                            chunkNumber = (int)(currentIndex / chunkSize.Value) + 1;
                            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 跳转到分片 #{chunkNumber}，位置: {currentIndex}");
                            continue; // 继续下一轮循环，跳过当前分片
                        }
                        else if (serverFileIndex < currentIndex)
                        {
                            // 如果服务器索引小于当前索引，说明可能已经上传过了，直接使用服务器返回的索引
                            currentIndex = serverFileIndex;
                            chunkNumber = (int)(currentIndex / chunkSize.Value) + 1;
                            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 回退到分片 #{chunkNumber}，位置: {currentIndex}");
                            continue;
                        }
                        else
                        {
                            currentIndex = lastResponse.GetFileIndexAsLong();
                            chunkNumber++;
                            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 继续下一个分片 #{chunkNumber}，位置: {currentIndex}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 上传失败，错误代码: {lastResponse.Code}，停止上传");
                        break;
                    }
                }
                
                // 如果上传完成，退出循环
                if (lastResponse.IsUploadComplete())
                {
                    Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 文件上传完成！");
                    break;
                }
            }
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 上传流程结束，最终响应: Code={lastResponse?.Code}, Message={lastResponse?.Message}");
            return lastResponse ?? throw new GuangYuYunException("Upload failed");
        }
        catch (IOException ex)
        {
            throw new GuangYuYunException($"File upload error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// 上传大文件（使用统一token和默认分片大小）
    /// </summary>
    public async Task<LargeFileUploadResponse> UploadLargeFileAsync(string filePath)
    {
        if (!HasAuthToken())
        {
            throw new GuangYuYunException("AuthToken not set. Please call SetAuthToken() first or use UploadLargeFileAsync(filePath, authToken)");
        }
        return await UploadLargeFileAsync(filePath, _authToken!, null, null);
    }
    
    /// <summary>
    /// 下载文件（支持断点续传）
    /// </summary>
    public async Task<FileDownloadResponse> DownloadFileAsync(string fileId, string authToken, string outputPath)
    {
        var request = new FileDownloadRequest(fileId, authToken, outputPath);
        return await DownloadFileAsync(request);
    }
    
    /// <summary>
    /// 下载文件（使用统一token）
    /// </summary>
    public async Task<FileDownloadResponse> DownloadFileAsync(string fileId, string outputPath)
    {
        if (!HasAuthToken())
        {
            throw new GuangYuYunException("AuthToken not set. Please call SetAuthToken() first or use DownloadFileAsync(fileId, authToken, outputPath)");
        }
        return await DownloadFileAsync(fileId, _authToken!, outputPath);
    }
    
    /// <summary>
    /// 下载文件（支持断点续传）
    /// </summary>
    public async Task<FileDownloadResponse> DownloadFileAsync(FileDownloadRequest request)
    {
        ValidateDownloadRequest(request);
        
        try
        {
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 开始下载文件: {request.FileId}");
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 输出路径: {request.OutputPath}");
            
            var url = _baseUrl + FileDownloadEndpoint + "?id=" + request.FileId;
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 下载URL: {url}");
            
            // 验证输出路径
            var outputPath = request.OutputPath!;
            var outputDir = Path.GetDirectoryName(outputPath);
            
            if (string.IsNullOrEmpty(outputDir))
            {
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误: 输出路径无效 - {outputPath}");
                throw new GuangYuYunException($"Invalid output path: {outputPath}");
            }
            
            // 检查输出目录是否存在，如果不存在则创建
            if (!Directory.Exists(outputDir))
            {
                try
                {
                    Directory.CreateDirectory(outputDir);
                    Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 输出目录已创建: {outputDir}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误: 无法创建输出目录 - {ex.Message}");
                    throw new GuangYuYunException($"Cannot create output directory: {ex.Message}", ex);
                }
            }
            
            // 检查输出路径是否指向文件（不是目录）
            if (Directory.Exists(outputPath))
            {
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误: 输出路径指向目录而不是文件 - {outputPath}");
                throw new GuangYuYunException($"Output path points to a directory, not a file: {outputPath}");
            }
            
            // 检查是否有写入权限
            try
            {
                // 尝试创建一个临时文件来测试写入权限
                var testFile = Path.Combine(outputDir, "test_write_permission.tmp");
                File.WriteAllText(testFile, "test");
                File.Delete(testFile);
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 写入权限验证通过");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误: 没有写入权限 - {ex.Message}");
                throw new GuangYuYunException($"No write permission to output directory: {ex.Message}", ex);
            }
            
            // 检查是否需要断点续传
            var startByte = 0L;
            if (request.ResumeEnabled && DownloadUtils.FileExists(request.OutputPath!))
            {
                startByte = DownloadUtils.GetFileSize(request.OutputPath!);
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 检测到已存在文件，断点续传从位置: {startByte}");
            }
            
            // 获取文件总大小
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 正在获取文件大小...");
            var totalSize = await GetFileSizeAsync(request.FileId!, request.AuthToken!);
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 文件总大小: {totalSize} 字节");
            
            if (totalSize <= 0)
            {
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误: 无法确定文件大小");
                throw new GuangYuYunException("Unable to determine file size");
            }
            
            // 如果已经下载完成
            if (startByte >= totalSize)
            {
                var response = new FileDownloadResponse(true, "File already downloaded")
                {
                    FilePath = request.OutputPath,
                    TotalSize = totalSize,
                    DownloadedSize = totalSize,
                    FileId = request.FileId,
                    Completed = true
                };
                return response;
            }
            
            // 设置默认分片大小
            var chunkSize = request.ChunkSize ?? DownloadUtils.GetDefaultChunkSize();
            if (!DownloadUtils.IsValidChunkSize(chunkSize))
            {
                chunkSize = DownloadUtils.GetDefaultChunkSize();
            }
            
            var downloadedSize = startByte;
            var currentByte = startByte;
            
            var chunkNumber = 1;
            while (currentByte < totalSize)
            {
                var endByte = Math.Min(currentByte + chunkSize - 1, totalSize - 1);
                
                var chunkData = await DownloadFileChunkAsync(request.FileId!, request.AuthToken!, currentByte, endByte);
                
                if (chunkData.Length == 0)
                {
                    throw new GuangYuYunException("Received empty chunk data");
                }
                
                // 追加数据到文件
                if (currentByte == 0)
                {
                    // 第一次下载，创建新文件
                    DownloadUtils.WriteToFile(request.OutputPath!, chunkData);
                }
                else
                {
                    // 断点续传，追加数据
                    DownloadUtils.AppendToFile(request.OutputPath!, chunkData);
                }
                
                downloadedSize += chunkData.Length;
                currentByte = downloadedSize;
                
                chunkNumber++;
            }
            
            var downloadResponse = new FileDownloadResponse(true, "Download completed successfully")
            {
                FilePath = request.OutputPath,
                TotalSize = totalSize,
                DownloadedSize = downloadedSize,
                FileId = request.FileId,
                Completed = true
            };
            
            return downloadResponse;
        }
        catch (IOException ex)
        {
            throw new GuangYuYunException($"File download error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// 下载文件分片
    /// </summary>
    public async Task<byte[]> DownloadFileChunkAsync(string fileId, string authToken, long startByte, long endByte)
    {
        try
        {
            var url = _baseUrl + FileDownloadEndpoint + "?id=" + fileId;
            
            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("AuthToken", authToken);
            httpRequest.Headers.Add("Range", $"bytes={startByte}-{endByte}");
            
            var response = await _httpClient.SendAsync(httpRequest);
            
            if (response.StatusCode == System.Net.HttpStatusCode.PartialContent || 
                response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return await response.Content.ReadAsByteArrayAsync();
            }
            else
            {
                throw new GuangYuYunException($"HTTP error: {(int)response.StatusCode}");
            }
        }
        catch (HttpRequestException ex)
        {
            throw new GuangYuYunException($"Network error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// 获取文件大小
    /// </summary>
    public async Task<long> GetFileSizeAsync(string fileId, string authToken)
    {
        try
        {
            var url = _baseUrl + FileDownloadEndpoint + "?id=" + fileId;
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 获取文件大小 - URL: {url}");
            
            var httpRequest = new HttpRequestMessage(HttpMethod.Get, url);
            httpRequest.Headers.Add("AuthToken", authToken);
            httpRequest.Headers.Add("Range", "bytes=0-0"); // 只请求第一个字节
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 发送HEAD请求获取文件大小...");
            
            var response = await _httpClient.SendAsync(httpRequest);
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 文件大小请求响应状态: {response.StatusCode}");
            
            // Content-Range 是内容头，应该从 response.Content.Headers 中读取
            var contentRange = response.Content.Headers.GetValues("Content-Range").FirstOrDefault();
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Content-Range头: {contentRange}");
            
            if (!string.IsNullOrEmpty(contentRange))
            {
                // Content-Range: bytes 0-0/1234567
                var parts = contentRange.Split('/');
                if (parts.Length == 2)
                {
                    var fileSize = long.Parse(parts[1]);
                    Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 解析文件大小: {fileSize}");
                    return fileSize;
                }
            }
            
            // 如果没有Content-Range头，尝试从Content-Length获取
            var contentLength = response.Content.Headers.ContentLength;
            if (contentLength.HasValue)
            {
                Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 从Content-Length获取文件大小: {contentLength.Value}");
                return contentLength.Value;
            }
            
            Console.WriteLine($"[SDK] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 警告: 无法从响应头获取文件大小");
            return -1;
        }
        catch (HttpRequestException ex)
        {
            throw new GuangYuYunException($"Network error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// 获取文件大小（使用统一token）
    /// </summary>
    public async Task<long> GetFileSizeAsync(string fileId)
    {
        if (!HasAuthToken())
        {
            throw new GuangYuYunException("AuthToken not set. Please call SetAuthToken() first or use GetFileSizeAsync(fileId, authToken)");
        }
        return await GetFileSizeAsync(fileId, _authToken!);
    }
    
    /// <summary>
    /// 验证请求参数
    /// </summary>
    private static void ValidateRequest(TokenRequest request)
    {
        if (request == null)
        {
            throw new GuangYuYunException("Request cannot be null");
        }
        
        if (string.IsNullOrWhiteSpace(request.Account))
        {
            throw new GuangYuYunException("Account cannot be null or empty");
        }
        
        if (string.IsNullOrWhiteSpace(request.ApiKey))
        {
            throw new GuangYuYunException("ApiKey cannot be null or empty");
        }
        
        if (request.ExpireTime == null || request.ExpireTime <= 0)
        {
            throw new GuangYuYunException("ExpireTime must be a positive number");
        }
    }
    
    /// <summary>
    /// 验证大文件上传请求参数
    /// </summary>
    private static void ValidateLargeFileUploadRequest(LargeFileUploadRequest request)
    {
        if (request == null)
        {
            throw new GuangYuYunException("Request cannot be null");
        }
        
        if (string.IsNullOrWhiteSpace(request.FileName))
        {
            throw new GuangYuYunException("FileName cannot be null or empty");
        }
        
        if (string.IsNullOrWhiteSpace(request.FileMd5))
        {
            throw new GuangYuYunException("FileMd5 cannot be null or empty");
        }
        
        if (request.FileSize == null || request.FileSize <= 0)
        {
            throw new GuangYuYunException("FileSize must be a positive number");
        }
        
        if (request.FileStartIndex == null || request.FileStartIndex < 0)
        {
            throw new GuangYuYunException("FileStartIndex must be a non-negative number");
        }
        
        if (string.IsNullOrWhiteSpace(request.AuthToken))
        {
            throw new GuangYuYunException("AuthToken cannot be null or empty");
        }
        
        if (request.FileData == null || request.FileData.Length == 0)
        {
            throw new GuangYuYunException("FileData cannot be null or empty");
        }
    }
    
    /// <summary>
    /// 验证下载请求参数
    /// </summary>
    private static void ValidateDownloadRequest(FileDownloadRequest request)
    {
        if (request == null)
        {
            throw new GuangYuYunException("Request cannot be null");
        }
        
        if (string.IsNullOrWhiteSpace(request.FileId))
        {
            throw new GuangYuYunException("FileId cannot be null or empty");
        }
        
        if (string.IsNullOrWhiteSpace(request.AuthToken))
        {
            throw new GuangYuYunException("AuthToken cannot be null or empty");
        }
        
        if (string.IsNullOrWhiteSpace(request.OutputPath))
        {
            throw new GuangYuYunException("OutputPath cannot be null or empty");
        }
        
        if (request.ChunkSize != null && !DownloadUtils.IsValidChunkSize(request.ChunkSize.Value))
        {
            throw new GuangYuYunException("Chunk size must be between 64KB and 10MB");
        }
    }
    
    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        _httpClient?.Dispose();
    }
}
