using Newtonsoft.Json;

namespace GuangYuYun.Sdk.Models;

/// <summary>
/// 大文件上传请求参数
/// </summary>
public class LargeFileUploadRequest
{
    [JsonIgnore]
    public string? FileName { get; set; }
    
    [JsonIgnore]
    public string? FileMd5 { get; set; }
    
    [JsonIgnore]
    public long? FileSize { get; set; }
    
    [JsonIgnore]
    public long? FileStartIndex { get; set; }
    
    [JsonIgnore]
    public string? AuthToken { get; set; }
    
    [JsonIgnore]
    public string? NotificationLink { get; set; }
    
    [JsonIgnore]
    public byte[]? FileData { get; set; }
    
    public LargeFileUploadRequest()
    {
    }
    
    public LargeFileUploadRequest(string fileName, string fileMd5, long fileSize, 
                                long fileStartIndex, string authToken, byte[] fileData)
    {
        FileName = fileName;
        FileMd5 = fileMd5;
        FileSize = fileSize;
        FileStartIndex = fileStartIndex;
        AuthToken = authToken;
        FileData = fileData;
    }
    
    public override string ToString()
    {
        return $"LargeFileUploadRequest{{FileName='{FileName}', FileMd5='{FileMd5}', FileSize={FileSize}, FileStartIndex={FileStartIndex}, AuthToken='{AuthToken}', NotificationLink='{NotificationLink}', FileDataSize={FileData?.Length ?? 0}}}";
    }
}
