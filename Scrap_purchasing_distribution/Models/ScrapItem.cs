using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Scrap_purchasing_distribution.Models
{
    public class ScrapItem
    {
        public string Name { get; set; }
        public float Quantity { get; set; }
    }

    public class Schedule
    {
        public int Id { get; set; }
        public string Date { get; set; }

        [JsonConverter(typeof(Neo4jLongJsonConverter))]
        public decimal Total { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string TimeSchedule { get; set; }
        public double Latitude { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public double Longitude { get; set; }
        public string Status { get; set; }
        public object ScrapItems { get; set; } // Dữ liệu này có thể là một danh sách hoặc chuỗi JSON
    }

    public class ApiScrapItem
    {
        public bool Success { get; set; }
        public List<Schedule> Schedules { get; set; }
    }


}