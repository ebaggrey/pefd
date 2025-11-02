// Services/IInputSanitizer.cs
using System.Text.RegularExpressions;

namespace SecureChatApi.Services
{
    public interface IInputSanitizer
    {
        string Sanitize(string input);
    }
}



namespace SecureChatApi.Services
{
    public class InputSanitizer : IInputSanitizer
    {
        private readonly Regex _htmlTagRegex;
        private readonly Regex _scriptRegex;
        private readonly Regex _dangerousCommandsRegex;

        public InputSanitizer()
        {
            _htmlTagRegex = new Regex(@"<[^>]*(>|$)", RegexOptions.Compiled);
            _scriptRegex = new Regex(@"<script\b[^<]*(?:(?!<\/script>)<[^<]*)*<\/script>",
                RegexOptions.Compiled | RegexOptions.IgnoreCase);
            _dangerousCommandsRegex = new Regex(
                @"(\b(?:system|exec|eval|cmd|powershell|bash|sh|curl|wget)\b|`|\$\(|\.\./)",
                RegexOptions.Compiled | RegexOptions.IgnoreCase);
        }

        public string Sanitize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Remove HTML tags
            var sanitized = _htmlTagRegex.Replace(input, string.Empty);

            // Remove script tags specifically
            sanitized = _scriptRegex.Replace(sanitized, string.Empty);

            // Check for dangerous commands
            if (_dangerousCommandsRegex.IsMatch(sanitized))
            {
                // You might want to log this attempt
                return string.Empty;
            }

            // Trim and limit length
            sanitized = sanitized.Trim();
            if (sanitized.Length > 4000) // Limit input length
                sanitized = sanitized.Substring(0, 4000);

            return sanitized;
        }
    }
}