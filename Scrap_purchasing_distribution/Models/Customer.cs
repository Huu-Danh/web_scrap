using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class Customer
    {
        public string email { get; set; }
        public string phone { get; set; }
        public string address { get; set; }
        public string deliveryDate { get; set; }

        public Customer() { }
        public Customer(string email, string phone, string address, string deliveryDate)
        {
            this.email = email;
            this.phone = phone;
            this.address = address;
            this.deliveryDate = deliveryDate;
        }
    }
}