using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class ApiResponseOrder
    {
        public bool Success { get; set; }
        public List<Order> Orders { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public bool IsConfirm { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime DeliveryDate { get; set; }
        public DateTime OrderDate { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public string ScrapItems { get; set; } // Deserialize từ chuỗi JSON
    }

 
}