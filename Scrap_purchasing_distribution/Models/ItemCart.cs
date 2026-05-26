using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace Scrap_purchasing_distribution.Models
{
    public class ItemCart
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public double Quantity { get; set; }
        public double Total {  get; set; }
        public string Imgae { get; set; }

        public ItemCart() { 
        } 
        public ItemCart(string name, double price, double quantity, string image)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
            Total = price * quantity;
            Imgae = image;
        }
    }
}