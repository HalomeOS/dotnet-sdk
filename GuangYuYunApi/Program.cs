using GuangYuYun.Sdk;
using GuangYuYun.Sdk.Exceptions;
using GuangYuYun.Sdk.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
// 始终启用 Swagger，不管什么环境
app.UseSwagger();
app.UseSwaggerUI();

// Enable CORS
app.UseCors();

// Token API
app.MapPost("/api/token", async (TokenRequest request) =>
{
    try
    {
        using var client = new GuangYuYunClient();
        var response = await client.CreateTokenAsync(request);
        return Results.Ok(response);
    }
    catch (GuangYuYunException ex)
    {
        return Results.BadRequest(new { error = ex.Message, code = ex.Code });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
})
.WithName("CreateToken");

// Large File Upload API - 支持两种格式
app.MapPost("/api/upload", async (HttpContext context) =>
{
    try
    {
        // 检查 Content-Type
        var contentType = context.Request.ContentType;
        
        if (contentType?.Contains("multipart/form-data") == true)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 开始处理 multipart/form-data 上传请求");
            
            // 处理 multipart/form-data 格式（来自表单上传）
            var form = await context.Request.ReadFormAsync();
            var file = form.Files.FirstOrDefault();
            
            if (file == null || file.Length == 0)
            {
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误: 没有文件上传");
                return Results.BadRequest(new { error = "No file uploaded" });
            }
            
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 接收到文件: {file.FileName}, 大小: {file.Length} 字节");
            
            var authToken = form["authToken"].FirstOrDefault();
            if (string.IsNullOrEmpty(authToken))
            {
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 错误: AuthToken 为空");
                return Results.BadRequest(new { error = "AuthToken is required" });
            }
            
            var chunkSizeStr = form["chunkSize"].FirstOrDefault();
            int? chunkSize = null;
            if (!string.IsNullOrEmpty(chunkSizeStr) && int.TryParse(chunkSizeStr, out var cs))
            {
                chunkSize = cs;
            }
            
            var notificationLink = form["notificationLink"].FirstOrDefault();
            
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 参数 - AuthToken: {authToken.Substring(0, Math.Min(10, authToken.Length))}..., ChunkSize: {chunkSize}, NotificationLink: {notificationLink}");
            
            // Save uploaded file to temp location with original filename
            var tempDir = Path.GetTempPath();
            var originalFileName = file.FileName ?? "uploaded_file";
            var tempPath = Path.Combine(tempDir, $"guangyuyun_upload_{Guid.NewGuid()}_{originalFileName}");
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 保存文件到临时位置: {tempPath}");
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 原始文件名: {originalFileName}");
            
            using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 文件保存完成，开始调用 SDK");

            try
            {
                using var client = new GuangYuYunClient();
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SDK 客户端创建成功，开始上传大文件");
                
                var response = await client.UploadLargeFileAsync(tempPath, authToken, chunkSize, notificationLink, originalFileName);
                
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SDK 上传完成，响应: {Newtonsoft.Json.JsonConvert.SerializeObject(response)}");
                
                // Clean up temp file
                File.Delete(tempPath);
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 临时文件已清理");
                
                return Results.Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SDK 上传失败: {ex.Message}");
                Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 异常详情: {ex}");
                
                // Clean up temp file
                if (File.Exists(tempPath))
                {
                    File.Delete(tempPath);
                    Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 临时文件已清理");
                }
                
                throw; // 重新抛出异常让外层 catch 处理
            }
        }
        else
        {
            return Results.BadRequest(new { error = "Unsupported Content-Type. Use multipart/form-data or application/octet-stream" });
        }
    }
    catch (GuangYuYunException ex)
    {
        return Results.BadRequest(new { error = ex.Message, code = ex.Code });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
})
.WithName("UploadLargeFile");

// File Download API
app.MapPost("/api/download", async (FileDownloadRequest request) =>
{
    try
    {
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 开始处理文件下载请求");
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 下载参数 - FileId: {request.FileId}, OutputPath: {request.OutputPath}");
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 下载参数 - AuthToken: {request.AuthToken?.Substring(0, Math.Min(10, request.AuthToken?.Length ?? 0))}..., ChunkSize: {request.ChunkSize}");
        
        using var client = new GuangYuYunClient();
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SDK 客户端创建成功，开始下载文件");
        
        var response = await client.DownloadFileAsync(request);
        
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SDK 下载完成，响应: {Newtonsoft.Json.JsonConvert.SerializeObject(response)}");
        
        return Results.Ok(response);
    }
    catch (GuangYuYunException ex)
    {
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] SDK 下载失败: {ex.Message}");
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 异常详情: {ex}");
        return Results.BadRequest(new { error = ex.Message, code = ex.Code });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 下载请求异常: {ex.Message}");
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] 异常详情: {ex}");
        return Results.Problem(ex.Message);
    }
})
.WithName("DownloadFile");

// Health Check API
app.MapGet("/api/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
.WithName("HealthCheck");

// Root redirect to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"))
.WithName("Root");

app.Run();
