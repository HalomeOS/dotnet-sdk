namespace GuangYuYun.Sdk.Utils;

/// <summary>
/// 下载工具类
/// </summary>
public static class DownloadUtils
{
    private const int DefaultChunkSize = 1024 * 1024; // 1MB
    private const int MinChunkSize = 64 * 1024; // 64KB
    private const int MaxChunkSize = 10 * 1024 * 1024; // 10MB
    
    /// <summary>
    /// 获取默认分片大小
    /// </summary>
    public static int GetDefaultChunkSize()
    {
        return DefaultChunkSize;
    }
    
    /// <summary>
    /// 验证分片大小是否在有效范围内
    /// </summary>
    public static bool IsValidChunkSize(int chunkSize)
    {
        return chunkSize >= MinChunkSize && chunkSize <= MaxChunkSize;
    }
    
    /// <summary>
    /// 检查文件是否存在
    /// </summary>
    public static bool FileExists(string filePath)
    {
        return File.Exists(filePath);
    }
    
    /// <summary>
    /// 获取文件大小
    /// </summary>
    public static long GetFileSize(string filePath)
    {
        try
        {
            var fileInfo = new FileInfo(filePath);
            return fileInfo.Exists ? fileInfo.Length : 0;
        }
        catch
        {
            return 0;
        }
    }
    
    /// <summary>
    /// 创建目录（如果不存在）
    /// </summary>
    public static void CreateDirectories(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new IOException("File path cannot be null or empty");
        }
        
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
        catch (Exception ex)
        {
            throw new IOException($"Failed to create directories for path: {filePath}, Error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// 将字节数组追加到文件
    /// </summary>
    public static void AppendToFile(string filePath, byte[] data)
    {
        if (data == null || data.Length == 0)
        {
            return; // 空数据不需要写入
        }
        
        try
        {
            using var fileStream = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            fileStream.Write(data, 0, data.Length);
        }
        catch (Exception ex)
        {
            throw new IOException($"Failed to append data to file: {filePath}, Error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// 将字节数组写入文件（覆盖模式）
    /// </summary>
    public static void WriteToFile(string filePath, byte[] data)
    {
        if (data == null || data.Length == 0)
        {
            // 创建空文件
            data = Array.Empty<byte>();
        }
        
        try
        {
            using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            fileStream.Write(data, 0, data.Length);
        }
        catch (Exception ex)
        {
            throw new IOException($"Failed to write data to file: {filePath}, Error: {ex.Message}", ex);
        }
    }
    
    /// <summary>
    /// 格式化文件大小
    /// </summary>
    public static string FormatFileSize(long bytes)
    {
        if (bytes < 1024)
        {
            return $"{bytes} B";
        }
        else if (bytes < 1024 * 1024)
        {
            return $"{bytes / 1024.0:F2} KB";
        }
        else if (bytes < 1024 * 1024 * 1024)
        {
            return $"{bytes / (1024.0 * 1024.0):F2} MB";
        }
        else
        {
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F2} GB";
        }
    }
    
    /// <summary>
    /// 格式化下载速度
    /// </summary>
    public static string FormatSpeed(long bytesPerSecond)
    {
        return $"{FormatFileSize(bytesPerSecond)}/s";
    }
}
