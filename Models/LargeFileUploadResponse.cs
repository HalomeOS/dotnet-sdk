using Newtonsoft.Json;

namespace GuangYuYun.Sdk.Models;

/// <summary>
/// 大文件上传响应结果
/// </summary>
public class LargeFileUploadResponse
{
    [JsonProperty("code")]
    public int? Code { get; set; }
    
    [JsonProperty("message")]
    public string? Message { get; set; }
    
    [JsonProperty("fileIndex")]
    public string? FileIndex { get; set; }
    
    [JsonProperty("id")]
    public string? Id { get; set; }
    
    public LargeFileUploadResponse()
    {
    }
    
    /// <summary>
    /// 判断请求是否成功
    /// </summary>
    public bool IsSuccess()
    {
        return Code != null && Code == 200;
    }
    
    /// <summary>
    /// 获取当前上传的文件位置索引（字节）
    /// </summary>
    public long GetFileIndexAsLong()
    {
        try
        {
            return FileIndex != null ? long.Parse(FileIndex) : 0L;
        }
        catch (FormatException)
        {
            return 0L;
        }
    }
    
    /// <summary>
    /// 判断是否上传完成
    /// </summary>
    public bool IsUploadComplete()
    {
        return IsSuccess() && !string.IsNullOrEmpty(Id);
    }
    
    public override string ToString()
    {
        return $"LargeFileUploadResponse{{Code={Code}, Message='{Message}', FileIndex='{FileIndex}', Id='{Id}'}}";
    }
}
