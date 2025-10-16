namespace GuangYuYun.Sdk.Models;

/// <summary>
/// 文件下载请求参数
/// </summary>
public class FileDownloadRequest
{
    public string? FileId { get; set; }
    public string? AuthToken { get; set; }
    public string? OutputPath { get; set; }
    public long? StartByte { get; set; }
    public long? EndByte { get; set; }
    public int? ChunkSize { get; set; }
    public bool ResumeEnabled { get; set; }
    
    public FileDownloadRequest()
    {
        ResumeEnabled = true;
    }
    
    public FileDownloadRequest(string fileId, string authToken, string outputPath)
    {
        FileId = fileId;
        AuthToken = authToken;
        OutputPath = outputPath;
        ResumeEnabled = true;
    }
    
    public override string ToString()
    {
        return $"FileDownloadRequest{{FileId='{FileId}', AuthToken='{AuthToken}', OutputPath='{OutputPath}', StartByte={StartByte}, EndByte={EndByte}, ChunkSize={ChunkSize}, ResumeEnabled={ResumeEnabled}}}";
    }
}
