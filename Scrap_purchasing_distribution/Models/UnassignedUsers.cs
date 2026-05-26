using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class UnassignedUsers
    {
        public List<string> Drivers { get; set; }

        public List<string> Collectors { get; set; }
    }
    public class ApiUnassignedUsers
    {
        public string Message { get; set; }

        public UnassignedUsers Data { get; set; }
    }
}