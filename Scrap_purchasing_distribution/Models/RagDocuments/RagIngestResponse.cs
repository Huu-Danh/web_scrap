using Newtonsoft.Json;

namespace Scrap_purchasing_distribution.Models.RagDocuments
{
    public class RagIngestResponse
    {
        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("chunks_created")]
        public int ChunksCreated { get; set; }

        [JsonProperty("total_tokens")]
        public int TotalTokens { get; set; }
    }
}
