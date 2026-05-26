using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class ApiVehicleWrapper
    {
        public string Message { get; set; }

        public List<VehicleWrapper> Vehicles { get; set; }
    }

    public class VehicleWrapper
    {
        public Vehicle1 Vehicle { get; set; }

        public string DriverEmail { get; set; }

        public string CollectorEmail { get; set; }

        public string District { get; set; }
    }

    public class Vehicle1
    {
        public DateTime CreatedAt { get; set; }

        public string VehicleLoad { get; set; }

        public string VehiclePlate { get; set; }

        public string Status { get; set; }
    }
}