namespace GuangYuYun.Sdk.Exceptions;

/// <summary>
/// GuangYuYun SDK异常
/// </summary>
public class GuangYuYunException : Exception
{
    public int? Code { get; set; }
    public int? FileIndex { get; set; }
    
    public GuangYuYunException(string message) : base(message)
    {
    }
    
    public GuangYuYunException(int code, string message, int fileIndex) : base(message)
    {
        Code = code;
        FileIndex = fileIndex;
    }
    
    public GuangYuYunException(string message, Exception innerException) : base(message, innerException)
    {
    }
    
    public GuangYuYunException(int code, string message, Exception innerException) : base(message, innerException)
    {
        Code = code;
    }
    
    public override string ToString()
    {
        return $"GuangYuYunException{{Code={Code}, Message='{Message}', FileIndex={FileIndex}}}";
    }
}
