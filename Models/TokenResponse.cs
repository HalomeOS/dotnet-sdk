using Newtonsoft.Json;

namespace GuangYuYun.Sdk.Models;

/// <summary>
/// Token响应结果
/// </summary>
public class TokenResponse
{
    [JsonProperty("code")]
    public int? Code { get; set; }
    
    [JsonProperty("message")]
    public string? Message { get; set; }
    
    [JsonProperty("data")]
    public object? Data { get; set; }
    
    public TokenResponse()
    {
    }
    
    /// <summary>
    /// 获取Token字符串（兼容字符串格式的响应）
    /// </summary>
    public string? GetToken()
    {
        if (Data is string token)
        {
            return token;
        }
        else if (Data is TokenData tokenData)
        {
            return tokenData.Token;
        }
        return null;
    }
    
    /// <summary>
    /// 获取过期时间（兼容TokenData格式的响应）
    /// </summary>
    public long? GetExpireTime()
    {
        if (Data is TokenData tokenData)
        {
            return tokenData.ExpireTime;
        }
        return null;
    }
    
    /// <summary>
    /// 判断请求是否成功
    /// </summary>
    public bool IsSuccess()
    {
        return Code != null && Code == 200;
    }
    
    public override string ToString()
    {
        return $"TokenResponse{{Code={Code}, Message='{Message}', Data={Data}}}";
    }
    
    /// <summary>
    /// Token数据
    /// </summary>
    public class TokenData
    {
        [JsonProperty("token")]
        public string? Token { get; set; }
        
        [JsonProperty("expireTime")]
        public long? ExpireTime { get; set; }
        
        public TokenData()
        {
        }
        
        public override string ToString()
        {
            return $"TokenData{{Token='{Token}', ExpireTime={ExpireTime}}}";
        }
    }
}
