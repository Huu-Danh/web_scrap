using System.Collections.Generic;
using Newtonsoft.Json;

namespace Scrap_purchasing_distribution.Models.Chatbot
{
    public class RagChatResponse
    {
        [JsonProperty("session_id")]
        public string SessionId { get; set; }

        [JsonProperty("answer")]
        public string Answer { get; set; }

        [JsonProperty("sources")]
        public List<RetrievedChunk> Sources { get; set; }

        [JsonProperty("usage")]
        public Dictionary<string, object> Usage { get; set; }
    }
}
