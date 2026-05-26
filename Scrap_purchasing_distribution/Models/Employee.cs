using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class EmployeeResponse
    {
        public string Message { get; set; }
        public List<Employee> Data { get; set; }
    }

    public class Employee
    {
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string DeviceToken { get; set; } 
        public bool IsEnabled { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Gender { get; set; }
        public string DateOfBirth { get; set; }
        public DateTime? JoinedAt { get; set; } 
    }
    
}