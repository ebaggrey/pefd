namespace Chapter9ImageAudioVideo.Services
{
    using Chapter9ImageAudioVideo.Models.ImageGenAPI.Models;
    // Services/IOpenAIService.cs
    //using ImageGenAPI.Models;

    namespace ImageGenAPI.Services
    {
        public interface IOpenAIService
        {
            Task<ImageGenResponse> GenerateImageAsync(ImageGenRequest request);
        }

        public class OpenAIService : IOpenAIService
        {
            private readonly HttpClient _httpClient;
            private readonly IConfiguration _configuration;
            private readonly ILogger<OpenAIService> _logger;

            public OpenAIService(
                HttpClient httpClient,
                IConfiguration configuration,
                ILogger<OpenAIService> logger)
            {
                _httpClient = httpClient;
                _configuration = configuration;
                _logger = logger;

                // Configure HttpClient for OpenAI API
                var apiKey = _configuration["OpenAI:ApiKey"]
                    ?? throw new ArgumentNullException("OpenAI:ApiKey is not configured");

                _httpClient.BaseAddress = new Uri("https://api.openai.com/v1/");
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
            }

            public async Task<ImageGenResponse> GenerateImageAsync(ImageGenRequest request)
            {
                try
                {
                    _logger.LogInformation("Generating image with prompt: {Prompt}", request.Prompt);

                    var openAIRequest = new OpenAIImageRequest
                    {
                        prompt = request.Prompt,
                        size = request.Size,
                        quality = request.Quality
                    };

                    var response = await _httpClient.PostAsJsonAsync("images/generations", openAIRequest);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        _logger.LogError("OpenAI API error: {StatusCode} - {Content}",
                            response.StatusCode, errorContent);

                        return new ImageGenResponse
                        {
                            Error = $"OpenAI API error: {response.StatusCode}"
                        };
                    }

                    var openAIResponse = await response.Content.ReadFromJsonAsync<OpenAIImageResponse>();

                    if (openAIResponse?.data?.Length > 0 && !string.IsNullOrEmpty(openAIResponse.data[0].url))
                    {
                        _logger.LogInformation("Image generated successfully");
                        return new ImageGenResponse
                        {
                            Url = openAIResponse.data[0].url
                        };
                    }
                    else if (openAIResponse?.error != null)
                    {
                        _logger.LogError("OpenAI error: {Error}", openAIResponse.error.message);
                        return new ImageGenResponse
                        {
                            Error = openAIResponse.error.message
                        };
                    }
                    else
                    {
                        return new ImageGenResponse
                        {
                            Error = "No image URL returned from OpenAI"
                        };
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error generating image with OpenAI");
                    return new ImageGenResponse
                    {
                        Error = $"Internal server error: {ex.Message}"
                    };
                }
            }
        }
    }
}
