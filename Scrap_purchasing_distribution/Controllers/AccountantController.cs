using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using Scrap_purchasing_distribution.Models;
namespace Scrap_purchasing_distribution.Controllers
{
    public class AccountantController : Controller
    {
        public async Task<ActionResult> ExportWarehouse()
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var data = await getOrdersByVehicle(token);
                return View(data);
            }
            return View("Error");
        }

        [HttpGet]
        public async Task<ActionResult> createWarehouseExportNote(string OrderId)
        {
            string apiUrl = "http://localhost:333/accountant/createWarehouseExportNote";
            if (OrderId == null)
            {
                return View("Error");
            }
            var data = new
            {
                orderIds = "[" + OrderId + "]",
            };
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                if (!string.IsNullOrEmpty(token) && role == "accountant")
                {
                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                        var response = await client.PostAsync(apiUrl, content);
                        if (response.IsSuccessStatusCode)
                        {
                            TempData["Mess"] = "Xác nhận xuất kho thành công";
                        }
                        else
                        {
                            TempData["Mess"] = "Xác nhận xuất kho thất bại";
                        }
                        return RedirectToAction("ExportWarehouse");
                    }
                }
                else
                {
                    TempData["Mess"] = "Token không hợp lệ!";
                    return View("Error");
                }
            }
            else
            {
                TempData["Mess"] = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                return View("Error");
            }
        }

        public async Task<ActionResult> ImportWarehouse()
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var data = await getCollectionScheduleFinishedByVehicle(token);
                return View(data);
            }
            return View("Error");
        }

        [HttpGet]
        public async Task<ActionResult> createWarehouseReceipt(string ScheduleId)
        {
            string apiUrl = "http://localhost:333/accountant/createWarehouseReceipt";
            if (ScheduleId == null)
            {
                return View("Error");
            }
            var data = new
            {
                scheduleIds = "[" + ScheduleId + "]",
            };
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                if (!string.IsNullOrEmpty(token) && role == "accountant")
                {
                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                        var response = await client.PostAsync(apiUrl, content);
                        if (response.IsSuccessStatusCode)
                        {
                            TempData["Mess"] = "Xác nhận nhập kho thành công";
                        }
                        else
                        {
                            TempData["Mess"] = "Xác nhận nhập kho thất bại";
                        }
                        return RedirectToAction("ImportWarehouse");
                    }
                }
                else
                {
                    TempData["Mess"] = "Token không hợp lệ!";
                    return View("Error");
                }
            }
            else
            {
                TempData["Mess"] = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                return View("Error");
            }
        }

        public async Task<ActionResult> InventoryImportOrExportStatistics()
        {
            var apiUrl = $"http://localhost:333/accountant/inventoryImportOrExportStatistics/date/{DateTime.Now.Date.ToString("yyyy-MM-dd")}";

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || role != "accountant")
            {
                return View("Error");
            }

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);

                var json = JsonConvert.SerializeObject(new { });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    var response = await client.GetAsync(apiUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        var jsonData = await response.Content.ReadAsStringAsync();
                        var apiResponse = JsonConvert.DeserializeObject<InventoryResponse>(jsonData);

                        return View(apiResponse);
                    }
                    else
                    {
                        ViewBag.ErrorMessage = "Không thể lấy thông tin từ API.";
                        return View("Error");
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Lỗi khi gọi API: {ex.Message}";
                    return View("Error");
                }
            }
        }

        [HttpPost]
        public async Task<ActionResult> InventoryImportOrExportStatistics(FormCollection f)
        {
            string statisticsParam = f["txtDate"];
            string statisticsType = f["options"];

            if (string.IsNullOrEmpty(statisticsType) || string.IsNullOrEmpty(statisticsParam))
            {
                statisticsType = "date";
                statisticsParam = DateTime.Now.Date.ToString("yyyy-MM-dd"); 
            }
            if (statisticsType == "month")
            {
                statisticsParam = DateTime.Parse(statisticsParam).ToString("yyyy-MM");
            }
            if (statisticsType == "year")
            {
                statisticsParam = DateTime.Parse(statisticsParam).ToString("yyyy");
            }

            var apiUrl = $"http://localhost:333/accountant/inventoryImportOrExportStatistics/{statisticsType}/{statisticsParam}";

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || role != "accountant")
            {
                return View("Error");
            }

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);

                var json = JsonConvert.SerializeObject(new { }); 
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    var response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        var jsonData = await response.Content.ReadAsStringAsync();
                        var apiResponse = JsonConvert.DeserializeObject<InventoryResponse>(jsonData);

                        return View(apiResponse);
                    }
                    else
                    {
                        ViewBag.ErrorMessage = "Không thể lấy thông tin từ API.";
                        return View("Error");
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Lỗi khi gọi API: {ex.Message}";
                    return View("Error");
                }
            }
        }

        public async Task<ActionResult> getRevenueAndProfitStatistics()
        {
            var apiUrl = $"http://localhost:333/accountant/getRevenueAndProfitStatistics/month/{DateTime.Now.Date.ToString("yyyy-MM")}";

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || role != "accountant")
            {
                return View("Error");
            }

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);

                var json = JsonConvert.SerializeObject(new { });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                try
                {
                    var response = await client.GetAsync(apiUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        var jsonData = await response.Content.ReadAsStringAsync();
                        var apiResponse = JsonConvert.DeserializeObject<FinancialStatistics>(jsonData);

                        return View(apiResponse);
                    }
                    else
                    {
                        ViewBag.ErrorMessage = "Không thể lấy thông tin từ API.";
                        return View("Error");
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Lỗi khi gọi API: {ex.Message}";
                    return View("Error");
                }
            }
        }

        [HttpPost]
        public async Task<ActionResult> getRevenueAndProfitStatistics(FormCollection f)
        {
            string statisticsParam = f["txtDate"];
            string statisticsType = f["options"];

            if (string.IsNullOrEmpty(statisticsType) || string.IsNullOrEmpty(statisticsParam))
            {
                statisticsType = "date";
                statisticsParam = DateTime.Now.Date.ToString("yyyy-MM-dd");
            }
            if (statisticsType == "month")
            {
                statisticsParam = DateTime.Parse(statisticsParam).ToString("yyyy-MM");
            }
            if (statisticsType == "year")
            {
                statisticsParam = DateTime.Parse(statisticsParam).ToString("yyyy");
            }

            var apiUrl = $"http://localhost:333/accountant/getRevenueAndProfitStatistics/{statisticsType}/{statisticsParam}";

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || role != "accountant")
            {
                return View("Error");
            }

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);

                var json = JsonConvert.SerializeObject(new { });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    var response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        var jsonData = await response.Content.ReadAsStringAsync();
                        var apiResponse = JsonConvert.DeserializeObject<FinancialStatistics>(jsonData);

                        return View(apiResponse);
                    }
                    else
                    {
                        ViewBag.ErrorMessage = "Không thể lấy thông tin từ API.";
                        return View("Error");
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorMessage = $"Lỗi khi gọi API: {ex.Message}";
                    return View("Error");
                }
            }
        }


        public async Task<ApiResponseOrders> getOrdersByVehicle(string token)
        {
            using (var client = new HttpClient())
            {
                var apiUrl = "http://localhost:333/accountant/getOrdersByVehicle";
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<ApiResponseOrders>(jsonData);
                    return apiResponse;
                }
                else
                {
                    return new ApiResponseOrders();
                }
            }
        }

        public async Task<ResponseCollection> getCollectionScheduleFinishedByVehicle(string token)
        {
            using (var client = new HttpClient())
            {
                var apiUrl = "http://localhost:333/accountant/getCollectionScheduleFinishedByVehicle";
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    var apiResponse = JsonConvert.DeserializeObject<ResponseCollection>(jsonData);
                    return apiResponse;
                }
                else
                {
                    return new ResponseCollection();
                }
            }
        }

    }
}
