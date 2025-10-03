using Google.Cloud.Translation.V2;
using LanguageTranslator.Models;
using Microsoft.Extensions.Logging;

namespace LanguageTranslator.Services
{
    public interface ITranslationService
    {
        Task<TranslationResponse> TranslateTextAsync(TranslationRequest request);
        List<LanguageOption> GetSupportedLanguages();
    }

    public class GoogleTranslationService : ITranslationService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<GoogleTranslationService> _logger;
        private TranslationClient _translationClient;

        public GoogleTranslationService(IConfiguration configuration, ILogger<GoogleTranslationService> logger)
        {
            _configuration = configuration;
            _logger = logger;
            InitializeTranslationClient();
        }

        private void InitializeTranslationClient()
        {
            try
            {
                var apiKey = _configuration["GoogleTranslation:ApiKey"];

                if (string.IsNullOrEmpty(apiKey))
                {
                    _logger.LogWarning("Google Translation API key is not configured");
                    return;
                }

                _translationClient = TranslationClient.CreateFromApiKey(apiKey);
                _logger.LogInformation("Google Translation client initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize Google Translation client");
            }
        }

        public async Task<TranslationResponse> TranslateTextAsync(TranslationRequest request)
        {
            try
            {
                // Check if client is initialized
                if (_translationClient == null)
                {
                    return new TranslationResponse
                    {
                        Success = false,
                        Message = "Translation service is not configured properly. Please check API key."
                    };
                }

                // Input validation
                if (string.IsNullOrWhiteSpace(request.Text))
                {
                    return new TranslationResponse
                    {
                        Success = false,
                        Message = "Please enter text to translate"
                    };
                }

                if (request.Text.Length > 5000)
                {
                    return new TranslationResponse
                    {
                        Success = false,
                        Message = "Text too long. Maximum 5000 characters allowed."
                    };
                }

                // Perform translation
                var response = await _translationClient.TranslateTextAsync(
                    request.Text,
                    request.TargetLanguage,
                    request.SourceLanguage);

                return new TranslationResponse
                {
                    OriginalText = request.Text,
                    TranslatedText = response.TranslatedText,
                    SourceLanguage = response.DetectedSourceLanguage ?? request.SourceLanguage,
                    TargetLanguage = request.TargetLanguage,
                    Success = true,
                    Message = "Translation completed successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Translation failed for text: {Text}", request.Text);

                return new TranslationResponse
                {
                    Success = false,
                    Message = $"Translation failed: {ex.Message}"
                };
            }
        }

        public List<LanguageOption> GetSupportedLanguages()
        {
            return new List<LanguageOption>
            {
                new LanguageOption { Code = "es", Name = "Spanish" },
                new LanguageOption { Code = "fr", Name = "French" },
                new LanguageOption { Code = "de", Name = "German" },
                new LanguageOption { Code = "it", Name = "Italian" },
                new LanguageOption { Code = "pt", Name = "Portuguese" },
                new LanguageOption { Code = "ru", Name = "Russian" },
                new LanguageOption { Code = "ja", Name = "Japanese" },
                new LanguageOption { Code = "ko", Name = "Korean" },
                new LanguageOption { Code = "zh", Name = "Chinese (Simplified)" },
                new LanguageOption { Code = "ar", Name = "Arabic" },
                new LanguageOption { Code = "hi", Name = "Hindi" },
                new LanguageOption { Code = "ms", Name = "Malay" },
                new LanguageOption { Code = "th", Name = "Thai" },
                new LanguageOption { Code = "vi", Name = "Vietnamese" }
            };
        }
    }
}