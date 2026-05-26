using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using Scrap_purchasing_distribution.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Management;
using System.Web.Mvc;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;

namespace Scrap_purchasing_distribution.Controllers
{
    public class CartController : Controller
    {
        public List<ItemCart> GetCart()
        {
            List<ItemCart> lstCart = Session["Cart"] as List<ItemCart>;
            if (lstCart == null)
            {
                lstCart = new List<ItemCart>();
                Session["Cart"] = lstCart;
            }
            return lstCart;
        }

        public Customer GetCustomer()
        {
            Customer customer = Session["Customer"] as Customer;
            if (customer == null)
            {
                customer = new Customer();
                Session["Customer"] = customer;
            }
            return customer;
        }

        public async Task<ActionResult> AddCart(string name, string strUrl)
        {
            var products = await GetProduct();
            var pro = products.Where(t => t.Name.Equals(name)).FirstOrDefault();
            if (pro == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            List<ItemCart> lstCart = GetCart();
            ItemCart checkCart = lstCart.FirstOrDefault(t => t.Name.Equals(name));
            if (checkCart != null)
            {
                TempData["Mess"] = "Sản phẩm đã được thêm vào giỏ hàng";
                return Redirect(strUrl);
            }
            if (pro.Quantity == 0)
            {
                TempData["Mess"] = "Sản phẩm đã hết hàng !!!";
                return Redirect(strUrl);
            }
            ItemCart cart = new ItemCart(pro.Name, (double)pro.SellPrice, 100, pro.imageForWeb);
            lstCart.Add(cart);
            return Redirect(strUrl);
        }

        public async Task<ActionResult> UpdateCart(string name)
        {
            if (Session["Cart"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var products = await GetProduct();
            var pro = products.Where(t => t.Name.Equals(name)).FirstOrDefault();
            if (pro == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            List<ItemCart> lstCart = GetCart();
            ItemCart checkCart = lstCart.FirstOrDefault(t => t.Name.Equals(name));
            if (checkCart == null)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Cart = lstCart;
            return View(checkCart);
        }

        [HttpPost]
        public async Task<ActionResult> UpdateCart(ItemCart item)
        {
            var product = await GetProduct();
            var checkItem = product.Where(t => t.Name == item.Name).FirstOrDefault();
            if ((float)item.Quantity > (float)checkItem.Quantity)
            {
                TempData["Mess"] = "Số lượng yêu vượt quá số lượng tồn";
            }
            else
            {
                List<ItemCart> lstCart = GetCart();
                ItemCart itemUpdate = lstCart.Find(t => t.Name.Equals(item.Name));
                itemUpdate.Quantity = item.Quantity;
                itemUpdate.Total = itemUpdate.Quantity * itemUpdate.Price;
            }
            return RedirectToAction("ViewCart");
        }

        public async Task<ActionResult> DeleteCart(string name)
        {
            if (Session["Cart"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            var products = await GetProduct();
            var pro = products.Where(t => t.Name.Equals(name)).FirstOrDefault();
            if (pro == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            List<ItemCart> lstCart = GetCart();
            ItemCart checkCart = lstCart.FirstOrDefault(t => t.Name.Equals(name));
            if (checkCart == null)
            {
                return RedirectToAction("Index", "Home");
            }
            lstCart.Remove(checkCart);
            return RedirectToAction("ViewCart");
        }

        [HttpPost]
        public async Task<ActionResult> Order(FormCollection f)
        {
            var apiUrl = "http://localhost:333/customer/createOrder";
            string way = f["txtWay"];
            string ward = f["wards"].Replace("Phường ", "").Replace("Xã ", "").Trim();
            string district = f["districts"].Replace("Quận ", "").Replace("Huyện ", "").Trim();

            string address = $"{way}, {ward}, {district}";
            Customer customer = GetCustomer();
            customer.email = f["txtEmail"].ToString();
            customer.phone = f["txtPhone"].ToString();
            customer.address = $"{way},Phường {ward},Quận {district}, TP.Hồ Chí Minh"; ;
            customer.deliveryDate = f["deliveryDate"].ToString();

            // Kiểm tra ngày giao
            DateTime deliveryDate;
            if (DateTime.TryParse(customer.deliveryDate, out deliveryDate))
            {
                if (deliveryDate.Date <= DateTime.Now.Date)
                {
                    TempData["Mess"] = "Ngày giao phải lớn hơn ngày hiện tại. Vui lòng nhập lại ngày giao.";
                    return RedirectToAction("ViewCart");
                }
            }

            if (Session["Cart"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var scrapItems = ((List<ItemCart>)Session["Cart"])
                    .Select(item => new Dictionary<string, object>
                    {
                 { "name", item.Name },
                 { "quantity", item.Quantity }
                    }).ToList();

            var data = new
            {
                email = customer.email,
                phoneNumber = customer.phone,
                scrapItems = scrapItems,
                deliveryDate = customer.deliveryDate,
                address = address
            };

            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.PostAsync(apiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["Mess"] = "Vui lòng nhập mã token để xác nhận";
                    }
                    else
                    {
                        TempData["Mess"] = "Đặt hàng thất bại";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Mess"] = $"Error occurred: {ex.Message}";
            }
            return RedirectToAction("ViewOrder");
        }


        [HttpPost]
        public async Task<ActionResult> ConfirmOrder(FormCollection f)
        {
            var apiUrl = "http://localhost:333/customer/confirmOrder";
            string email = f["Email"].ToString();
            string token = f["txtToken"].ToString();
            var data = new
            {
                email = email,
                token = token,
            };

            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.PostAsync(apiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        TempData["Mess"] = "Đơn đặt hàng thành công chờ xác nhận";
                        Session["Cart"] = null;
                        Session["Customer"] = null;
                    }
                    else
                    {
                        TempData["Mess"] = "Đặt hàng thất bại";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Mess"] = $"Error occurred: {ex.Message}";
            }
            return RedirectToAction("ViewCart");
        }

        public ActionResult ViewOrder()
        {
            Customer customer = GetCustomer() as Customer;
            ViewBag.Email = customer.email;
            ViewBag.PhoneNumber = customer.phone;
            ViewBag.DeliveryDate = customer.deliveryDate;
            ViewBag.Address = customer.address;
            List<ItemCart> lstCart = GetCart();
            return View(lstCart);
        }

        public double SumQuantity()
        {
            List<ItemCart> lst = Session["Cart"] as List<ItemCart>;
            if (lst == null)
            {
                return 0;
            }
            return lst.Count();
        }

        public double SumPrice()
        {
            List<ItemCart> lst = Session["Cart"] as List<ItemCart>;
            if (lst == null)
            {
                return 0;
            }
            return lst.Sum(t => t.Total);
        }

        public ActionResult CartPartial()
        {
            if (SumQuantity() == 0)
            {
                ViewBag.Quantity = 0;
                return PartialView();
            }
            ViewBag.Quantity = SumQuantity();
            ViewBag.Price = SumPrice();
            return PartialView();
        }

        public ActionResult ViewCart()
        {
            List<ItemCart> lstCart = GetCart();
            return View(lstCart);
        }

        private async Task<List<Product>> GetProduct()
        {
            using (var client = new HttpClient())
            {
                var apiUrl = "http://localhost:333/user/getAllScrap";
                HttpResponseMessage response = await client.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<List<Product>>(jsonData);
                    return apiResponse;
                }
                else
                {
                    return new List<Product>();
                }
            }
        }
    }
}