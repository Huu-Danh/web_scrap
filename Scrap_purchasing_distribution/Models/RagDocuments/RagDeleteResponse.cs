using Newtonsoft.Json;

namespace Scrap_purchasing_distribution.Models.RagDocuments
{
    public class RagDeleteResponse
    {
        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("deleted")]
        public int Deleted { get; set; }
    }
}
