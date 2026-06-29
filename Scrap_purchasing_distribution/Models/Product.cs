using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Scrap_purchasing_distribution.Models
{
    public class Product
    {
        private string _imageForWeb;

        public string Name { get; set; }
        public string Description { get; set; }

        public string imageForWeb
        {
            get
            {
                return string.IsNullOrWhiteSpace(_imageForWeb) ? GetFallbackImage(Name) : _imageForWeb;
            }
            set
            {
                _imageForWeb = value;
            }
        }

        public string Image { get; set; }

        [JsonConverter(typeof(Neo4jLongJsonConverter))]
        public decimal BuyPrice { get; set; }

        [JsonConverter(typeof(Neo4jLongJsonConverter))]
        public decimal SellPrice { get; set; }

        [JsonConverter(typeof(Neo4jLongJsonConverter))]
        public decimal Quantity { get; set; }

        public string Type { get; set; }

        private static string GetFallbackImage(string productName)
        {
            var name = RemoveDiacritics(productName ?? string.Empty).ToLowerInvariant();

            if (name.Contains("nhom")) return "aluminum.jpeg";
            if (name.Contains("niken")) return "niken.jpeg";
            if (name.Contains("dong")) return "copper.jpeg";
            if (name.Contains("inox")) return "inox.jpeg";
            if (name.Contains("sat") || name.Contains("thep")) return "metal.jpeg";

            if (name.Contains("pet")) return "pet_plastic.jpeg";
            if (name.Contains("hdpe")) return "hdpe_plastic.jpeg";
            if (name.Contains("pvc")) return "pvc_plastic.jpeg";
            if (name.Contains("pp")) return "pp_plastic.jpeg";
            if (name.Contains("ps")) return "ps_plastic.jpeg";
            if (name.Contains("nhua")) return "plastic.jpeg";

            if (name.Contains("tap chi")) return "tapchi.jpeg";
            if (name.Contains("bao")) return "newspaper.jpeg";
            if (name.Contains("bia cung")) return "carton.jpeg";
            if (name.Contains("mau")) return "color_paper.jpeg";
            if (name.Contains("giay tap") || name.Contains("giayy tap")) return "giaytap.jpeg";
            if (name.Contains("giay")) return "white_paper.jpeg";

            if (name.Contains("tam van") || name.Contains("thanh go")) return "wooden_planks.jpeg";
            if (name.Contains("phoi go") || name.Contains("go")) return "wooden_pillets.jpeg";

            return "plastic.jpeg";
        }

        private static string RemoveDiacritics(string value)
        {
            var normalized = value.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);

            foreach (var character in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(character);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }
    }

    public class Neo4jLongJsonConverter : JsonConverter
    {
        private const decimal UInt32Size = 4294967296m;

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(decimal) || objectType == typeof(decimal?);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
            {
                return 0m;
            }

            if (reader.TokenType == JsonToken.Integer || reader.TokenType == JsonToken.Float)
            {
                return Convert.ToDecimal(reader.Value, CultureInfo.InvariantCulture);
            }

            if (reader.TokenType == JsonToken.String)
            {
                decimal value;
                return decimal.TryParse((string)reader.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out value)
                    ? value
                    : 0m;
            }

            if (reader.TokenType == JsonToken.StartObject)
            {
                var token = JObject.Load(reader);
                var low = token.Value<long?>("low") ?? 0L;
                var high = token.Value<long?>("high") ?? 0L;
                var lowValue = low < 0 ? low + UInt32Size : low;

                return high * UInt32Size + lowValue;
            }

            return 0m;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            writer.WriteValue(value);
        }
    }
}
