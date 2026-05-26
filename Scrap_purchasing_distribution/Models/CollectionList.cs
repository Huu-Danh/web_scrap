using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class ResponseCollection
    {
        public bool Success { get; set; }
        public List<DataModel> Data { get; set; }
    }

    public class DataModel
    {
        public string VehiclePlate { get; set; }
        public string CollectorEmail { get; set; }
        public string CollectorName { get; set; }
        public List<ScheduleModel> Schedules { get; set; }
    }

    public class ScheduleModel
    {
        public int ScheduleId { get; set; }
        public IdentityModel Identity { get; set; }
        public List<string> Labels { get; set; }
        public SchedulePropertiesModel Properties { get; set; }
        public string ElementId { get; set; }
    }

    public class IdentityModel
    {
        public int Low { get; set; }
        public int High { get; set; }
    }

    public class SchedulePropertiesModel
    {
          public string Date { get; set; }
        public double? Total { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string TimeSchedule { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Staff { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Status { get; set; }
        public double? Distance { get; set; }
        public string ScrapItems { get; set; }
    }
}