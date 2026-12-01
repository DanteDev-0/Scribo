using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using OpenAI;
using Scribo.Api.BackGroundWorkers;
using Scribo.Core.Interfaces;
using Scribo.Infrastructure.Repositories;
using Scribo.Service;
using System.ClientModel;
using System.Text.Json.Serialization;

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

        public static void ConfigureBackGroundWorker(this IServiceCollection services)=>
            services.AddHostedService<LectureProcessingWorker>();


        //public static IServiceCollection ConfigureOpenAiServices(
        //    this IServiceCollection services,
        //    IConfiguration configuration)
        //{
        //    var openAiKey = configuration["OpenAI:ApiKey"]
        //        ?? throw new InvalidOperationException("OpenAI:ApiKey yapılandırılmamış.");

        //    services.AddSingleton(_ => new OpenAIClient(
        //        new ApiKeyCredential(openAiKey),
        //        new OpenAIClientOptions
        //        {
        //            NetworkTimeout = TimeSpan.FromMinutes(5)
        //        }));

        //    services.AddScoped<IAudioTranscriptionService, WhisperTranscriptionService>();
        //    services.AddScoped<ITextSummarizationService, GptSummarizationService>();

        //    return services;
        //}
        public static IServiceCollection ConfigureOpenAiServices(this IServiceCollection services,IConfiguration configuration)
        {
            var openAiKey = configuration["OpenAI:ApiKey"];

            if (!string.IsNullOrWhiteSpace(openAiKey))
            {
                services.AddSingleton(_ => new OpenAIClient(
                    new ApiKeyCredential(openAiKey),
                    new OpenAIClientOptions
                    {
                        NetworkTimeout = TimeSpan.FromMinutes(5)
                    }));
            }
            else { services.AddSingleton(_ => new OpenAIClient(new ApiKeyCredential("test-key"))); }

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
    }
}