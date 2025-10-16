using System.Security.Cryptography;

namespace GuangYuYun.Sdk.Utils;

/// <summary>
/// 文件工具类
/// </summary>
public static class FileUtils
{
    private const int DefaultChunkSize = 5 * 1024 * 1024; // 5MB
    private const int MinChunkSize = 1024 * 1024; // 1MB
    private const int MaxChunkSize = 10 * 1024 * 1024; // 10MB
    
    /// <summary>
    /// 计算文件的MD5值
    /// </summary>
    public static string CalculateMD5(string filePath)
    {
        using var md5 = MD5.Create();
        using var stream = File.OpenRead(filePath);
        var hash = md5.ComputeHash(stream);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }
    
    /// <summary>
    /// 获取最小分片大小
    /// </summary>
    public static int GetMinChunkSize()
    {
        return MinChunkSize;
    }
    
    /// <summary>
    /// 验证分片大小是否在有效范围内
    /// </summary>
    public static bool IsValidChunkSize(int chunkSize)
    {
        return chunkSize >= MinChunkSize && chunkSize <= MaxChunkSize;
    }
    
    /// <summary>
    /// 读取文件分片
    /// </summary>
    public static byte[] ReadFileChunk(string filePath, long startIndex, int chunkSize)
    {
        using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        fileStream.Seek(startIndex, SeekOrigin.Begin);
        
        var buffer = new byte[chunkSize];
        var bytesRead = fileStream.Read(buffer, 0, chunkSize);
        
        if (bytesRead == 0)
        {
            return Array.Empty<byte>();
        }
        
        if (bytesRead < chunkSize)
        {
            var result = new byte[bytesRead];
            Array.Copy(buffer, 0, result, 0, bytesRead);
            return result;
        }
        
        return buffer;
    }
}
