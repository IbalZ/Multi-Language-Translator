namespace LanguageTranslator.Models
{
    public class TranslationRequest
    {
        public string Text { get; set; }
        public string TargetLanguage { get; set; } = "es";
        public string SourceLanguage { get; set; } = "auto";
    }

    public class TranslationResponse
    {
        public string OriginalText { get; set; }
        public string TranslatedText { get; set; }
        public string SourceLanguage { get; set; }
        public string TargetLanguage { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
    }

    public class LanguageOption
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}