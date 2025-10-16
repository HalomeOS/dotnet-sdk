# GuangYuYun .NET SDK

[![.NET](https://img.shields.io/badge/.NET-6.0-blue.svg)](https://dotnet.microsoft.com/download)
[![NuGet](https://img.shields.io/badge/NuGet-1.0.0-green.svg)](https://www.nuget.org/packages/GuangYuYun.Sdk)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

一个用于 GuangYuYun 云存储服务的 .NET SDK，支持大文件上传、文件下载和令牌管理功能。

## 🚀 功能特性

- ✅ **大文件上传** - 支持分片上传和断点续传
- ✅ **文件下载** - 支持大文件下载
- ✅ **令牌管理** - 获取和管理访问令牌
- ✅ **原始文件名保留** - 上传时保留原始文件名
- ✅ **异步操作** - 全异步 API 设计
- ✅ **错误处理** - 完善的异常处理机制
- ✅ **日志记录** - 详细的操作日志

## 📦 安装

### NuGet 包管理器

```bash
Install-Package GuangYuYun.Sdk
```

### .NET CLI

```bash
dotnet add package GuangYuYun.Sdk
```

### PackageReference

```xml
<PackageReference Include="GuangYuYun.Sdk" Version="1.0.0" />
```

## 🛠️ 快速开始

### 1. 获取访问令牌

```csharp
using GuangYuYun.Sdk;

var client = new GuangYuYunClient();
var tokenResponse = await client.GetTokenAsync("your_app_id", "your_app_secret");

if (tokenResponse.Success)
{
    string authToken = tokenResponse.Data.Token;
    Console.WriteLine($"获取令牌成功: {authToken}");
}
else
{
    Console.WriteLine($"获取令牌失败: {tokenResponse.Message}");
}
```

### 2. 上传大文件

```csharp
using GuangYuYun.Sdk;

var client = new GuangYuYunClient();

// 上传文件（保留原始文件名）
var response = await client.UploadLargeFileAsync(
    filePath: @"C:\path\to\your\file.zip",
    authToken: "your_auth_token",
    chunkSize: 5 * 1024 * 1024, // 5MB 分片
    notificationLink: "https://your-callback-url.com/notify"
);

if (response.Success)
{
    Console.WriteLine($"上传成功! 文件ID: {response.Data.FileId}");
    Console.WriteLine($"文件URL: {response.Data.FileUrl}");
}
else
{
    Console.WriteLine($"上传失败: {response.Message}");
}
```

### 3. 下载文件

```csharp
using GuangYuYun.Sdk;

var client = new GuangYuYunClient();

var downloadRequest = new FileDownloadRequest
{
    FileId = "your_file_id",
    AuthToken = "your_auth_token",
    SavePath = @"C:\Downloads\downloaded_file.zip"
};

var response = await client.DownloadFileAsync(downloadRequest);

if (response.Success)
{
    Console.WriteLine($"下载成功! 保存路径: {response.Data.SavePath}");
}
else
{
    Console.WriteLine($"下载失败: {response.Message}");
}
```

## 📚 API 参考

### GuangYuYunClient

主要的客户端类，提供所有 API 操作。

#### 构造函数

```csharp
public GuangYuYunClient()
```

#### 方法

##### GetTokenAsync

获取访问令牌。

```csharp
public async Task<TokenResponse> GetTokenAsync(string appId, string appSecret)
```

**参数:**

- `appId` (string): 应用 ID
- `appSecret` (string): 应用密钥

**返回:** `TokenResponse` 对象

##### UploadLargeFileAsync

上传大文件（支持分片上传和断点续传）。

```csharp
public async Task<LargeFileUploadResponse> UploadLargeFileAsync(
    string filePath,
    string authToken,
    int? chunkSize = null,
    string? notificationLink = null,
    string? originalFileName = null
)
```

**参数:**

- `filePath` (string): 本地文件路径
- `authToken` (string): 访问令牌
- `chunkSize` (int?, 可选): 分片大小（字节），默认 5MB
- `notificationLink` (string?, 可选): 上传完成回调 URL
- `originalFileName` (string?, 可选): 原始文件名，用于保留原始文件名

**返回:** `LargeFileUploadResponse` 对象

##### DownloadFileAsync

下载文件。

```csharp
public async Task<FileDownloadResponse> DownloadFileAsync(FileDownloadRequest request)
```

**参数:**

- `request` (FileDownloadRequest): 下载请求对象

**返回:** `FileDownloadResponse` 对象

## 📋 数据模型

### TokenResponse

```csharp
public class TokenResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public TokenData? Data { get; set; }
}

public class TokenData
{
    public string Token { get; set; }
    public DateTime ExpiresAt { get; set; }
}
```

### LargeFileUploadResponse

```csharp
public class LargeFileUploadResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public LargeFileUploadData? Data { get; set; }
}

public class LargeFileUploadData
{
    public string FileId { get; set; }
    public string FileUrl { get; set; }
    public string FileName { get; set; }
    public long FileSize { get; set; }
    public string FileMd5 { get; set; }
}
```

### FileDownloadRequest

```csharp
public class FileDownloadRequest
{
    public string FileId { get; set; }
    public string AuthToken { get; set; }
    public string SavePath { get; set; }
}
```

### FileDownloadResponse

```csharp
public class FileDownloadResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public FileDownloadData? Data { get; set; }
}

public class FileDownloadData
{
    public string SavePath { get; set; }
    public string FileName { get; set; }
    public long FileSize { get; set; }
    public string FileMd5 { get; set; }
}
```

## 🔧 配置

### 分片大小建议

- **小文件 (< 100MB)**: 1MB - 2MB
- **中等文件 (100MB - 1GB)**: 2MB - 5MB
- **大文件 (> 1GB)**: 5MB - 10MB

### 超时设置

SDK 使用默认的 HTTP 超时设置。对于大文件上传，建议适当增加超时时间。

## 🚨 异常处理

SDK 使用 `GuangYuYunException` 类处理所有异常：

```csharp
try
{
    var response = await client.UploadLargeFileAsync(filePath, authToken);
}
catch (GuangYuYunException ex)
{
    Console.WriteLine($"SDK 异常: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"系统异常: {ex.Message}");
}
```

## 📝 示例项目

项目包含一个完整的 Web API 示例 (`GuangYuYunApi`)，演示如何使用 SDK：

### 启动示例 API

```bash
cd GuangYuYunApi
dotnet run --urls http://localhost:5080
```

### API 端点

- `POST /upload` - 文件上传端点
- `GET /swagger` - API 文档

### 测试上传

使用提供的 `api-test-tool.html` 文件测试上传功能。

## 🔍 日志记录

SDK 提供详细的日志记录，包括：

- 文件上传进度
- 分片上传状态
- 错误信息
- 性能指标

日志输出示例：

```
[SDK] [2024-01-15 10:30:15] 开始上传大文件: example.zip
[SDK] [2024-01-15 10:30:15] 文件大小: 104857600 字节, MD5: abc123...
[SDK] [2024-01-15 10:30:15] 分片大小: 5242880 字节
[SDK] [2024-01-15 10:30:16] 上传分片 #1: 位置 0-5242879, 大小 5242880 字节
```

## 🤝 贡献

欢迎提交 Issue 和 Pull Request！

1. Fork 项目
2. 创建特性分支 (`git checkout -b feature/AmazingFeature`)
3. 提交更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 打开 Pull Request

## 📄 许可证

本项目采用 MIT 许可证 - 查看 [LICENSE](LICENSE) 文件了解详情。

## 📞 支持

如有问题或建议，请：

- 提交 [Issue](https://github.com/your-repo/issues)
- 发送邮件至 support@guangyuyun.com
- 查看 [文档](https://docs.guangyuyun.com)

---

**GuangYuYun .NET SDK** - 让文件操作更简单！ 🚀
