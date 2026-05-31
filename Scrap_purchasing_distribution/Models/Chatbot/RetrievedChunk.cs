using System.Collections.Generic;
using Newtonsoft.Json;

namespace Scrap_purchasing_distribution.Models.Chatbot
{
    public class RetrievedChunk
    {
        [JsonProperty("chunk_id")]
        public string ChunkId { get; set; }

        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("score")]
        public double Score { get; set; }

        [JsonProperty("chunk_index")]
        public int ChunkIndex { get; set; }

        [JsonProperty("metadata")]
        public Dictionary<string, object> Metadata { get; set; }
    }
}
