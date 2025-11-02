using Chapter3.Services;
using Chapter3.Services.Adapters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register HTTP clients for different AI providers
builder.Services.AddHttpClient<OpenAIService>();
builder.Services.AddHttpClient<AnthropicService>();
builder.Services.AddHttpClient<GoogleAIService>();
builder.Services.AddHttpClient<DeepSeekService>();
builder.Services.AddHttpClient<LlamaService>();

// Register AI providers
builder.Services.AddScoped<IAIProviderService, OpenAIService>();
builder.Services.AddScoped<IAIProviderService, AnthropicService>();
builder.Services.AddScoped<IAIProviderService, GoogleAIService>();
builder.Services.AddScoped<IAIProviderService, DeepSeekService>();
builder.Services.AddScoped<IAIProviderService, LlamaService>();

// Register prompt adapter
builder.Services.AddScoped<IPromptAdapter, UnifiedPromptAdapter>();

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
