// Services/ConfigurablePromptService with caching
using Chapter11PromptOps.Models;
using Microsoft.Extensions.Caching.Memory;

// Services/IConfigurablePromptService.cs
public interface IConfigurablePromptService
{
    Task<string> GenerateDescriptionAsync(string productInfo);
    Task LoadCurrentPromptAsync();
}
public class ConfigurablePromptService : IConfigurablePromptService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ConfigurablePromptService> _logger;
    private readonly IMemoryCache _cache;
    private const string PROMPT_CACHE_KEY = "CurrentPrompt";
    private readonly TimeSpan _cacheDuration = TimeSpan.FromHours(1);

    public ConfigurablePromptService(
        HttpClient httpClient,
        ILogger<ConfigurablePromptService> logger,
        IMemoryCache cache)
    {
        _httpClient = httpClient;
        _logger = logger;
        _cache = cache;
        //_ = InitializeAsync();
    }

    public async Task LoadCurrentPromptAsync()
    {
        try
        {
            var prompt = await _httpClient.GetStringAsync("/api/prompts/product-description");
            _cache.Set(PROMPT_CACHE_KEY, prompt, _cacheDuration);
            _logger.LogInformation("Prompt loaded and cached successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load prompt from API");
        }
    }

    public async Task<string> GenerateDescriptionAsync(string productInfo)
    {
        if (!_cache.TryGetValue(PROMPT_CACHE_KEY, out string currentPrompt))
        {
            await LoadCurrentPromptAsync();
            currentPrompt = _cache.Get<string>(PROMPT_CACHE_KEY) ?? string.Empty;
        }

        // Rest of the implementation remains the same...
        var userMessage = $"Product Info: {productInfo}";
        var messages = new List<ChatMessage>
        {
            new ChatMessage { Role = "system", Content = currentPrompt },
            new ChatMessage { Role = "user", Content = userMessage }
        };

        var request = new PromptRequest { Messages = messages };
        var response = await _httpClient.PostAsJsonAsync("/api/chat", request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}