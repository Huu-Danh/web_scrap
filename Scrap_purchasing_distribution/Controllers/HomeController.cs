using Newtonsoft.Json;
using Scrap_purchasing_distribution.Models;
using Scrap_purchasing_distribution.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Scrap_purchasing_distribution.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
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

        [HttpGet]
        public async Task<ActionResult> Products()
        {
            var products = await GetProduct();
            return View(products);
        }

        [HttpGet]
        public async Task<ActionResult> Details(string pName) {
            if (string.IsNullOrWhiteSpace(pName))
            {
                return RedirectToAction("Products");
            }

            var products = await GetProduct();
            var details = products.Where(t => string.Equals(t.Name, pName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
            if (details == null)
            {
                TempData["Mess"] = "Không tìm thấy sản phẩm.";
                return RedirectToAction("Products");
            }

            var relatedProduct = products
                .Where(t => !string.Equals(t.Name, details.Name, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(t.Type, details.Type, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!relatedProduct.Any())
            {
                relatedProduct = products
                    .Where(t => !string.Equals(t.Name, details.Name, StringComparison.OrdinalIgnoreCase))
                    .Take(4)
                    .ToList();
            }

            var data = Tuple.Create(relatedProduct, details);
            return View(data);  
        }

        public ActionResult RelatedProductPartial()
        {
            return PartialView();
        }

        
    }
}
