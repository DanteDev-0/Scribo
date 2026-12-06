using Scribo.Api.Extensions;
using Scribo.Api.MiddleWares;


var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.Host.UseWindowsService();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 200L * 1024 * 1024;
});

builder.Services.ConfigureSqlContext(builder.Configuration);
builder.Services.ConfigureRepositoryManager();
builder.Services.ConfigureServiceManager();
builder.Services.AddAutoMapper(typeof(Scribo.Service.Utils.MappingProfile).Assembly);
builder.Services.ConfigureOpenAiServices(builder.Configuration);
builder.Services.ConfigureCors();
builder.Services.ConfigureControllers();
builder.Services.ConfigureFileStorage();
builder.Services.ConfigureUploadLimits();
builder.Services.ConfigureLecturProcessingService();
builder.Services.ConfigureQueueService();
builder.Services.ConfigureBackGroundWorker();
builder.Services.ConfigureAudioProcessorService();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();





var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseExceptionHandler();

app.UseCors("CorsPolicy"); // ConfigureCors içindeki policy adýyla ayný olmalý
app.UseMiddleware<AppKeyMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
