using Newtonsoft.Json;

namespace Scrap_purchasing_distribution.Models.Chatbot
{
    public class ConsultantChatRequest
    {
        [JsonProperty("sessionId")]
        public string SessionId { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
