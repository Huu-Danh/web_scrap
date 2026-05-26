using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class ApiResponseReport
    {
        public string Message { get; set; }
        public List<BrokenReport> BrokenReports { get; set; }
    }
    public class BrokenReport
    {
        public string Reason { get; set; }
        public string StatusOfVehicle { get; set; }
        public string Id { get; set; }
        public DateTime ReportTime { get; set; }
        public string Status { get; set; }
        public string DriverEmail { get; set; }
        public string DriverName { get; set; }
    }

}