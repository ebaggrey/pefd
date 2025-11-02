// Program.cs
using Chapter5ABnTesting.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure HttpClient for OpenAI
builder.Services.AddHttpClient<OpenAIService>();

// Register services
builder.Services.AddScoped<IMultiModelService, OpenAIService>();
builder.Services.AddScoped<IPromptTournamentService, PromptTournamentService>();

// Add logging
builder.Services.AddLogging();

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