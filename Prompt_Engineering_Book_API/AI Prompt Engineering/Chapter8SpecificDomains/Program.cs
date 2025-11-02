using Chapter8SpecificDomains.Models;
using Chapter8SpecificDomains.Services;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure AiServiceSettings
builder.Services.Configure<AiServiceSettings>(builder.Configuration.GetSection(AiServiceSettings.SectionName));

// Register HttpClient with configuration
builder.Services.AddHttpClient<IMultiModelService, MultiModelService>((serviceProvider, client) =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<AiServiceSettings>>().Value;

    client.BaseAddress = new Uri(settings.BaseUrl);
    client.DefaultRequestHeaders.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", settings.ApiKey);
    client.Timeout = settings.Timeout;
    client.DefaultRequestHeaders.Add("User-Agent", "ASP.NET-WebAPI-TestGen");
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler()
{
    // Additional HttpClient configuration if needed
});
//.AddPolicyHandler(GetRetryPolicy()); // If using Polly for retries

// Register services
builder.Services.AddScoped<ITestGenService, TestGenService>();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
