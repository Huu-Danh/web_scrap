using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Scrap_purchasing_distribution.Models
{
    public class InventoryResponse
    {
        public bool Success { get; set; }
        public InventoryData Data { get; set; }
    }

    public class InventoryData
    {
        public Period Period { get; set; }
        public List<Warehouse> ByWarehouse { get; set; }
        public List<Transaction> Transactions { get; set; }
    }

    public class Period
    {
        public string Type { get; set; }
        public string Value { get; set; }
    }

    public class Warehouse
    {
        public string WarehouseName { get; set; }
        public string WarehouseLocation { get; set; } 
        public List<StoredScrap> StoredScraps { get; set; }
    }

    public class StoredScrap
    {
        public string ScrapName { get; set; }

        [JsonConverter(typeof(Neo4jLongJsonConverter))]
        public decimal TotalQuantity { get; set; }

        [JsonConverter(typeof(Neo4jLongJsonConverter))]
        public decimal? StoredQuantity { get; set; }
    }

    public class Transaction
    {
        public string Date { get; set; }
        public string ScrapName { get; set; }
        public int Imports { get; set; }
        public int Exports { get; set; }
    }
}