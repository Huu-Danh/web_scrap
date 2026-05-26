using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{

    public class ApiResponseOrders
    {
        public bool Success { get; set; }
        public List<CollectorData> Data { get; set; }
    }

    public class CollectorData
    {
        public string VehiclePlate { get; set; }
        public string CollectorEmail { get; set; }
        public string CollectorName { get; set; }
        public List<Orders> Orders { get; set; }
    }

    public class Orders
    {
        public int OrderId { get; set; }
        public Identity Identity { get; set; }
        public List<string> Labels { get; set; }
        public OrderProperties Properties { get; set; }
        public string ElementId { get; set; }
    }

    public class Identity
    {
        public int Low { get; set; }
        public int High { get; set; }
    }

    public class OrderProperties
    {
       public string PhoneNumber { get; set; }
    public string Address { get; set; }
    public bool IsConfirm { get; set; }
    public decimal TotalPrice { get; set; }
    public string Staff { get; set; }
    public DateTime DeliveryDate { get; set; }
    public DateTime OrderDate { get; set; }
    public string Email { get; set; }
    public string Status { get; set; }
    public string ScrapItems { get; set; }
    }

}