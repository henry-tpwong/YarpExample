using StudentApi.Filters;
using StudentApi.Models;
using StudentApi.Repositories;
using StudentApi.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<StudentApi.Filters.ApiVersionFilter>();
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IStudentRepository, InMemoryStudentRepository>();
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});


var configUrls = builder.Configuration["Urls"] ?? builder.Configuration["ASPNETCORE_URLS"];

var app = builder.Build();

app.UseMiddleware<GatewayOnlyMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler(exceptionHandlerApp =>
{
    exceptionHandlerApp.Run(async context =>
    {
        var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;

        // Set status code based on exception type 
        // 根據異常類型設定狀態碼
        int statusCode = exception switch
        {
            ArgumentException => StatusCodes.Status400BadRequest,
            KeyNotFoundException => StatusCodes.Status404NotFound,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            InvalidOperationException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        // Log error (should use logging framework in production) 
        // 記錄錯誤（在實際應用中應使用日誌框架）
        var errorMessage = exception?.Message ?? "An unknown error occurred";
        Console.WriteLine($"Error: {errorMessage}");
        if (exception?.InnerException != null)
        {
            Console.WriteLine($"Inner error: {exception.InnerException.Message}");
        }

        // Decide whether to return detailed error information based on environment 
        // 根據環境決定是否返回詳細錯誤信息
        var isDevelopment = app.Environment.IsDevelopment();
        var errorResponse = new ApiResponse<object>
        {
            Success = false,
            Message = isDevelopment ? errorMessage : "Internal server error, please try again later.",
            Errors = isDevelopment && exception != null ?
                new string[] { exception.StackTrace ?? "" } : null
        };

        await context.Response.WriteAsJsonAsync(errorResponse);
    });
});

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
