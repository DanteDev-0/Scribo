using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using OpenAI;
using Scribo.Api.BackGroundWorkers;
using Scribo.Core.Interfaces;
using Scribo.Infrastructure.Repositories;
using Scribo.Service;
using System.ClientModel;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

namespace Scribo.Api.Extensions
{
    public static class ServiceExtensions
    {
        public const string FrontendCorsPolicy = "AllowFrontend";
        public static void ConfigureSqlContext(this IServiceCollection services,IConfiguration configuration) =>
            services.AddDbContext<RepositoryContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("sqlConnection")));
        
        public static void ConfigureRepositoryManager(this IServiceCollection services) =>
            services.AddScoped<IRepositoryManager, RepositoryManager>();

        public static void ConfigureServiceManager(this IServiceCollection services) =>
            services.AddScoped<IServiceManager, ServiceManager>();

        public static void ConfigureQueueService(this IServiceCollection services) =>
            services.AddSingleton<ILectureQueue, LectureQueue>();

        public static void ConfigureBackGroundWorker(this IServiceCollection services) =>
            services.AddHostedService<LectureProcessingWorker>();

        public static void ConfigureLecturProcessingService(this IServiceCollection services) =>
            services.AddScoped<ILectureProcessingService ,LectureProcessingService>();

        public static void ConfigureAudioProcessorService(this IServiceCollection services) =>
            services.AddSingleton<IAudioProcessorService, AudioProcessorService>();

        public static IServiceCollection ConfigureOpenAiServices(this IServiceCollection services,IConfiguration configuration)
        {
            var openAiKey = configuration["OpenAI:ApiKey"];
            var effectiveKey = string.IsNullOrWhiteSpace(openAiKey) ? "test-key" : openAiKey;

            services.AddSingleton(_ => new OpenAIClient(
                new ApiKeyCredential(effectiveKey),
                new OpenAIClientOptions
                {
                    NetworkTimeout = TimeSpan.FromMinutes(5)
                }));

            services.AddScoped<IAudioTranscriptionService, WhisperTranscriptionService>();
            services.AddScoped<ITextSummarizationService, GptSummarizationService>();

            return services;
        }
        
        public static IServiceCollection ConfigureCors(this IServiceCollection services)
        {
                services.AddCors(options =>
                {
                    options.AddPolicy(FrontendCorsPolicy, policy =>
                    {
                        policy.WithOrigins("http://localhost:5173")
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
                });

                return services;
        }

        public static void ConfigureControllers(this IServiceCollection services)
        {
            services.AddControllers()
                .AddJsonOptions(options =>
                   options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        }

        public static void ConfigureFileStorage(this IServiceCollection services) =>
            services.AddSingleton<IFileStorageService, LocalFileStorageService>();

        public static void ConfigureUploadLimits(this IServiceCollection services)
        {
            services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = 200L * 1024 * 1024; 
            });
        }
        public static IServiceCollection ConfigureRateLimiting(this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 120,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    });
                });

                
                options.AddPolicy("upload", context =>
                {
                    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                    return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(10),
                        QueueLimit = 0
                    });
                });

                options.OnRejected = async (context, token) =>
                {
                    context.HttpContext.Response.ContentType = "application/json";
                    await context.HttpContext.Response.WriteAsync(
                        """{"message":"Çok fazla istek gönderdiniz. Lütfen biraz bekleyin."}""",
                        token);
                };
            });

            return services;
        }
    }
}
