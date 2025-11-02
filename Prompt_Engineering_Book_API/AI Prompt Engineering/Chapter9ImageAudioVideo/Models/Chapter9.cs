namespace Chapter9ImageAudioVideo.Models
{
    // Models/ImageGenRequest.cs
    namespace ImageGenAPI.Models
    {
        public class ImageGenRequest
        {
            public string Prompt { get; set; } = string.Empty;
            public string Size { get; set; } = "1024x1024";
            public string Quality { get; set; } = "standard";
        }

        public class ImageGenResponse
        {
            public string Url { get; set; } = string.Empty;
            public string? Error { get; set; }
            public bool Success => string.IsNullOrEmpty(Error);
        }

        public class OpenAIImageRequest
        {
            public string model { get; set; } = "dall-e-3";
            public string prompt { get; set; } = string.Empty;
            public string size { get; set; } = "1024x1024";
            public string quality { get; set; } = "standard";
            public int n { get; set; } = 1;
        }

        public class OpenAIImageResponse
        {
            public OpenAIImageData[]? data { get; set; }
            public OpenAIError? error { get; set; }
        }

        public class OpenAIImageData
        {
            public string? url { get; set; }
            public string? revised_prompt { get; set; }
        }

        public class OpenAIError
        {
            public string? message { get; set; }
            public string? type { get; set; }
        }
    }
}
