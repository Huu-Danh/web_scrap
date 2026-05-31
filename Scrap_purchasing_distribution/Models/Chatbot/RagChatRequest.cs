using Newtonsoft.Json;

namespace Scrap_purchasing_distribution.Models.Chatbot
{
    public class RagChatRequest
    {
        [JsonProperty("session_id")]
        public string SessionId { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("top_k")]
        public int TopK { get; set; } = 5;

        [JsonProperty("score_threshold")]
        public double ScoreThreshold { get; set; } = 0.2;
    }
}
