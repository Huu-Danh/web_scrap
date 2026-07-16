using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using Scrap_purchasing_distribution.Models;
using Scrap_purchasing_distribution.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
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
            ItemCart cart = new ItemCart(
                pro.Name,
                (double)pro.SellPrice,
                (double)pro.Quantity,
                pro.imageForWeb);
            lstCart.Add(cart);
            return Redirect(strUrl);
        }

        [HttpGet]
        public ActionResult UpdateCart(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return RedirectToAction("ViewCart");
            }

            List<ItemCart> lstCart = GetCart();
            ItemCart checkCart = lstCart.FirstOrDefault(
                t => string.Equals(t.Name, name, StringComparison.Ordinal));

            if (checkCart == null)
            {
                TempData["Mess"] = "Không tìm thấy sản phẩm trong giỏ hàng.";
                return RedirectToAction("ViewCart");
            }

            ViewBag.Cart = lstCart;
            return View(checkCart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UpdateCart(string name, string quantity)
        {
            List<ItemCart> lstCart = GetCart();
            ItemCart itemUpdate = lstCart.FirstOrDefault(
                t => string.Equals(t.Name, name, StringComparison.Ordinal));

            if (itemUpdate == null)
            {
                TempData["Mess"] = "Không tìm thấy sản phẩm trong giỏ hàng.";
                return RedirectToAction("ViewCart");
            }

            double parsedQuantity;
            bool isValidQuantity =
                double.TryParse(quantity, NumberStyles.Float, CultureInfo.InvariantCulture, out parsedQuantity)
                || double.TryParse(quantity, NumberStyles.Float, CultureInfo.CurrentCulture, out parsedQuantity);

            if (!isValidQuantity
                || parsedQuantity <= 0
                || double.IsNaN(parsedQuantity)
                || double.IsInfinity(parsedQuantity))
            {
                TempData["Mess"] = "Số lượng phải lớn hơn 0.";
                return RedirectToAction("UpdateCart", new { name });
            }

            var products = await GetProduct();
            var product = products.FirstOrDefault(
                t => string.Equals(t.Name, name, StringComparison.Ordinal));

            if (product == null)
            {
                TempData["Mess"] = "Sản phẩm không còn tồn tại.";
                return RedirectToAction("ViewCart");
            }

            if (parsedQuantity > (double)product.Quantity)
            {
                TempData["Mess"] = "Số lượng yêu cầu vượt quá số lượng tồn.";
                return RedirectToAction("UpdateCart", new { name });
            }

            itemUpdate.Quantity = parsedQuantity;
            itemUpdate.Total = itemUpdate.Quantity * itemUpdate.Price;
            Session["Cart"] = lstCart;
            TempData["Mess"] = "Cập nhật giỏ hàng thành công.";

            return RedirectToAction("ViewCart");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteCart(string name)
        {
            List<ItemCart> lstCart = GetCart();
            ItemCart checkCart = lstCart.FirstOrDefault(
                t => string.Equals(t.Name, name, StringComparison.Ordinal));

            if (checkCart == null)
            {
                TempData["Mess"] = "Không tìm thấy sản phẩm trong giỏ hàng.";
                return RedirectToAction("ViewCart");
            }

            lstCart.Remove(checkCart);
            Session["Cart"] = lstCart;
            TempData["Mess"] = "Đã xóa sản phẩm khỏi giỏ hàng.";

            return RedirectToAction("ViewCart");
        }

        [HttpPost]
        public async Task<ActionResult> Order(FormCollection f)
        {
            var apiUrl = ApiClient.Url("customer/createOrder");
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

            var content = ApiClient.JsonContent(data);
            try
            {
                using (var client = ApiClient.CreateClient())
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
            var apiUrl = ApiClient.Url("customer/confirmOrder");
            string email = f["Email"].ToString();
            string token = f["txtToken"].ToString();
            var data = new
            {
                email = email,
                token = token,
            };

            var content = ApiClient.JsonContent(data);
            try
            {
                using (var client = ApiClient.CreateClient())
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
            using (var client = ApiClient.CreateClient())
            {
                var apiUrl = ApiClient.Url("user/getAllScrap");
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