using System.Text.Json.Serialization;

namespace YMH219_Translator
{
    public class CeviriYaniti
    {
        [JsonPropertyName("responseData")]
        public ResponseData? ResponseData { get; set; }

        [JsonPropertyName("responseStatus")]
        public int ResponseStatus { get; set; }

        [JsonPropertyName("responseDetails")]
        public string? ResponseDetails { get; set; }
    }

    public class ResponseData
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; set; }
    }
}