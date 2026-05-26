using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class Vehicle
    {
        public DateTime CreatedAt { get; set; }
        public string VehicleLoad { get; set; }
        public string VehiclePlate { get; set; }
        public string Status { get; set; }
    }

    public class VehicleInfo
    {
        public Vehicle Vehicle { get; set; }
        public string DriverEmail { get; set; }
    }

    public class ApiResponse
    {
        public string Message { get; set; }
        public List<VehicleInfo> Vehicles { get; set; }
    }

}