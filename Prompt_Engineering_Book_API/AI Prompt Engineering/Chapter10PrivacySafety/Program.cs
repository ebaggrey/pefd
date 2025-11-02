// In Program.cs for .NET 6+ or in Startup.cs for earlier versions
using SecureChatApi.Models;
using SecureChatApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure OpenAI settings
builder.Services.Configure<OpenAIConfig>(builder.Configuration.GetSection("OpenAI"));

// Register services
builder.Services.AddScoped<ISecureChatService, SecureChatService>();
builder.Services.AddScoped<IInputSanitizer, InputSanitizer>();

// Configure HttpClient for OpenAI API
builder.Services.AddHttpClient<ISecureChatService, SecureChatService>(client =>
{
    var config = builder.Configuration.GetSection("OpenAI").Get<OpenAIConfig>();
    client.BaseAddress = new Uri(config?.BaseUrl ?? "https://api.openai.com/v1/");
    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {config?.ApiKey}");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
