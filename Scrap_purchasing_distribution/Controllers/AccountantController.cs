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
using Scrap_purchasing_distribution.Services;
namespace Scrap_purchasing_distribution.Controllers
{
    public class AccountantController : Controller
    {
        private static bool CanAccessAccountingFeatures(string role)
        {
            return string.Equals(role, "accountant", StringComparison.OrdinalIgnoreCase)
                || string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<ActionResult> ExportWarehouse()
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                if (!string.IsNullOrWhiteSpace(token) && CanAccessAccountingFeatures(role))
                {
                    var data = await getOrdersByVehicle(token);
                    return View(data);
                }
            }
            return View("Error");
        }

        [HttpGet]
        public async Task<ActionResult> createWarehouseExportNote(string OrderId)
        {
            string apiUrl = ApiClient.Url("accountant/createWarehouseExportNote");
            if (OrderId == null)
            {
                return View("Error");
            }
            var data = new
            {
                orderIds = "[" + OrderId + "]",
            };
            var content = ApiClient.JsonContent(data);
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                if (!string.IsNullOrEmpty(token) && CanAccessAccountingFeatures(role))
                {
                    using (var client = ApiClient.CreateClient(token))
                    {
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
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                if (!string.IsNullOrWhiteSpace(token) && CanAccessAccountingFeatures(role))
                {
                    var data = await getCollectionScheduleFinishedByVehicle(token);
                    return View(data);
                }
            }
            return View("Error");
        }

        [HttpGet]
        public async Task<ActionResult> createWarehouseReceipt(string ScheduleId)
        {
            string apiUrl = ApiClient.Url("accountant/createWarehouseReceipt");
            if (ScheduleId == null)
            {
                return View("Error");
            }
            var data = new
            {
                scheduleIds = "[" + ScheduleId + "]",
            };
            var content = ApiClient.JsonContent(data);
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                if (!string.IsNullOrEmpty(token) && CanAccessAccountingFeatures(role))
                {
                    using (var client = ApiClient.CreateClient(token))
                    {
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
            var apiUrl = ApiClient.Url($"accountant/inventoryImportOrExportStatistics/date/{DateTime.Now.Date.ToString("yyyy-MM-dd")}");

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || !CanAccessAccountingFeatures(role))
            {
                return View("Error");
            }

            using (var client = ApiClient.CreateClient(token))
            {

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

            var apiUrl = ApiClient.Url($"accountant/inventoryImportOrExportStatistics/{statisticsType}/{statisticsParam}");

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || !CanAccessAccountingFeatures(role))
            {
                return View("Error");
            }

            using (var client = ApiClient.CreateClient(token))
            {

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
            ViewBag.TodayVisitCount = VisitCounterService.GetTodayCount();
            var apiUrl = ApiClient.Url($"accountant/getRevenueAndProfitStatistics/month/{DateTime.Now.Date.ToString("yyyy-MM")}");

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || !CanAccessAccountingFeatures(role))
            {
                return View("Error");
            }

            using (var client = ApiClient.CreateClient(token))
            {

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
            ViewBag.TodayVisitCount = VisitCounterService.GetTodayCount();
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

            var apiUrl = ApiClient.Url($"accountant/getRevenueAndProfitStatistics/{statisticsType}/{statisticsParam}");

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || !CanAccessAccountingFeatures(role))
            {
                return View("Error");
            }

            using (var client = ApiClient.CreateClient(token))
            {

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
            using (var client = ApiClient.CreateClient())
            {
                var apiUrl = ApiClient.Url("accountant/getOrdersByVehicle");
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
            using (var client = ApiClient.CreateClient())
            {
                var apiUrl = ApiClient.Url("accountant/getCollectionScheduleFinishedByVehicle");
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
