namespace GuangYuYun.Sdk.Models;

/// <summary>
/// 文件下载响应结果
/// </summary>
public class FileDownloadResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string? FilePath { get; set; }
    public long? TotalSize { get; set; }
    public long? DownloadedSize { get; set; }
    public string? FileId { get; set; }
    public bool Completed { get; set; }
    public int? StatusCode { get; set; }
    
    public FileDownloadResponse()
    {
    }
    
    public FileDownloadResponse(bool success, string message)
    {
        Success = success;
        Message = message;
    }
    
    /// <summary>
    /// 获取下载进度百分比
    /// </summary>
    public double GetProgressPercentage()
    {
        if (TotalSize == null || TotalSize <= 0)
        {
            return 0.0;
        }
        if (DownloadedSize == null)
        {
            return 0.0;
        }
        return (double)DownloadedSize.Value / TotalSize.Value * 100.0;
    }
    
    /// <summary>
    /// 获取剩余字节数
    /// </summary>
    public long? GetRemainingBytes()
    {
        if (TotalSize == null || DownloadedSize == null)
        {
            return null;
        }
        return Math.Max(0, TotalSize.Value - DownloadedSize.Value);
    }
    
    public override string ToString()
    {
        return $"FileDownloadResponse{{Success={Success}, Message='{Message}', FilePath='{FilePath}', TotalSize={TotalSize}, DownloadedSize={DownloadedSize}, FileId='{FileId}', Completed={Completed}, StatusCode={StatusCode}}}";
    }
}
