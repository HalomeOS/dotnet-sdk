using Newtonsoft.Json;

namespace GuangYuYun.Sdk.Models;

/// <summary>
/// Token请求参数
/// </summary>
public class TokenRequest
{
    [JsonProperty("account")]
    public string? Account { get; set; }
    
    [JsonProperty("apiKey")]
    public string? ApiKey { get; set; }
    
    [JsonProperty("expireTime")]
    public long? ExpireTime { get; set; }
    
    public TokenRequest()
    {
    }
    
    public TokenRequest(string account, string apiKey, long expireTime)
    {
        Account = account;
        ApiKey = apiKey;
        ExpireTime = expireTime;
    }
    
    public override string ToString()
    {
        return $"TokenRequest{{Account='{Account}', ApiKey='{ApiKey}', ExpireTime={ExpireTime}}}";
    }
}
