using System.Net.Http.Json;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using Scrap_purchasing_distribution.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Google.Apis.Drive.v3.Data;
using System.Text;

namespace Scrap_purchasing_distribution.Controllers
{
    public class ProductManagementController : Controller
    {
        
        // GET: ProductManagement
        public async Task<ActionResult> Index()
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                var products = await GetProduct();
                return View("Index", products);

            }
            return View("Error");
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

        public ActionResult Create_Scrap_Partial()
        {
            return PartialView();
        }

        [HttpPost]
        public async Task<ActionResult> CreateScrap(FormCollection f, HttpPostedFileBase file)
        {
            // URL API của bạn
            var apiUrl = "http://localhost:333/admin/createScrap";
            // Lấy thông tin từ form
            string sType = f["Type"].ToString();
            string sName = f["txtName"].ToString();
            string sSellPrice = f["txtSellPrice"].ToString();
            string sBuyPrice = f["txtBuyPrice"].ToString();
            string sDescription = f["txtDescription"].ToString();
            string sImageForWeb = file.FileName;
            string sImage = file.FileName;
            
            // Kiểm tra xem tất cả thông tin có đầy đủ không
            if (string.IsNullOrEmpty(sType) || string.IsNullOrEmpty(sName) ||
                string.IsNullOrEmpty(sSellPrice) || string.IsNullOrEmpty(sBuyPrice) ||
                string.IsNullOrEmpty(sDescription) || string.IsNullOrEmpty(sImageForWeb) || file == null)
            {
                return View("Error");
            }

            try
            {
                if(float.Parse(sSellPrice) <= float.Parse(sBuyPrice))
                {
                    ViewBag.MessCre = "Giá mua phải thấp hơn giá bán";
                    var products = await GetProduct();
                    return View("Index", products); 
                }    
                // Lưu file tạm vào thư mục Uploads trên server
                string uploadPath = Server.MapPath("~/Content/images/Scrap");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                string localFilePath = Path.Combine(uploadPath, file.FileName);
                file.SaveAs(localFilePath);

                // Kết nối Google Drive
                string serviceAccountPath = Server.MapPath("~/App_Data/service_account_key.json");
                var credential = GoogleCredential.FromFile(serviceAccountPath)
                    .CreateScoped(DriveService.ScopeConstants.DriveFile);

                var driveService = new DriveService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "ScrapPurchasing",
                });

                // Upload file lên Google Drive
                var fileMetadata = new Google.Apis.Drive.v3.Data.File
                {
                    Name = file.FileName
                };

                string sImageUrl; // Đường dẫn Google Drive
                using (var stream = new FileStream(localFilePath, FileMode.Open))
                {
                    var request = driveService.Files.Create(fileMetadata, stream, file.ContentType);
                    request.Fields = "id, webViewLink";
                    var uploadResult = await request.UploadAsync();

                    if (uploadResult.Status != Google.Apis.Upload.UploadStatus.Completed)
                    {
                        throw new Exception("Upload to Google Drive failed.");
                    }

                    // Lấy thông tin file đã upload
                    var uploadedFile = request.ResponseBody;
                    sImageUrl = uploadedFile.WebViewLink;

                    var emails = new[] { "truongdangminhtan333@gmail.com" };

                    foreach (var email in emails)
                    {
                        var permission = new Permission
                        {
                            Type = "user",
                            Role = "reader",
                            EmailAddress = email
                        };

                        await driveService.Permissions.Create(permission, uploadedFile.Id).ExecuteAsync();
                    }
                }

                // Tạo payload để gửi tới API
                var data = new
                {
                    type = sType,
                    name = sName,
                    sellPrice = sSellPrice,
                    buyPrice = sBuyPrice,
                    description = sDescription,
                    image = sImageUrl,
                    imageForWeb = sImageForWeb
                };
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Lấy thông tin tài khoản từ session
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan == null)
                {
                    ViewBag.ErrorUpdate = "Phiên làm việc đã hết hạn hoặc bạn chưa đăng nhập!";
                    return View("Error");
                }

                string token = taiKhoan?.accessToken;

                // Gửi dữ liệu tới API
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    var response = await client.PostAsync(apiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        ViewBag.MessCre = "Thêm phế liệu thành công!";
                        var products = await GetProduct();
                        return View("Index", products); // Điều hướng tới trang thành công
                    }
                    else
                    {
                        return new HttpStatusCodeResult((int)response.StatusCode, "Failed to create scrap in API.");
                    }
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, $"Error: {ex.Message}");
            }
        }

        public ActionResult Update_Scrap_Partial()
        {
            return PartialView();
        }

        [HttpGet]
        public async Task<ActionResult> Update_Scrap(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Mess"] = "Vui lòng chọn phế liệu cần cập nhật.";
                return RedirectToAction("Index");
            }

            var products = await GetProduct();
            Product product = products.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase));
            if (product == null)
            {
                TempData["Mess"] = "Không tìm thấy phế liệu cần cập nhật.";
                return RedirectToAction("Index");
            }

            return View("Update_Scrap",product);
        }

        [HttpPost]
        public async Task<ActionResult> Update_Scrap(FormCollection f, HttpPostedFileBase file)
        {
            var apiUrl = "http://localhost:333/admin/updateScrap";

            // Lấy thông tin từ form
            string sType = f["Type"].ToString();
            string sName = f["Name"].ToString();
            string sSellPrice = f["SellPrice"].ToString();
            string sBuyPrice = f["BuyPrice"].ToString();
            string sDescription = f["Description"].ToString();
            string sImageForWeb = file.FileName;
            string sImage = file.FileName;
            // Kiểm tra xem tất cả thông tin có đầy đủ không
            if (string.IsNullOrEmpty(sType) || string.IsNullOrEmpty(sName) ||
                string.IsNullOrEmpty(sSellPrice) || string.IsNullOrEmpty(sBuyPrice) ||
                string.IsNullOrEmpty(sDescription) || string.IsNullOrEmpty(sImageForWeb) || file == null)
            {
                return View("Error");
            }

            try
            {
                // Lưu file tạm vào thư mục Uploads trên server
                string uploadPath = Server.MapPath("~/Content/images/Scrap");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                string localFilePath = Path.Combine(uploadPath, file.FileName);
                file.SaveAs(localFilePath);

                // Kết nối Google Drive
                string serviceAccountPath = Server.MapPath("~/App_Data/service_account_key.json");
                var credential = GoogleCredential.FromFile(serviceAccountPath)
                    .CreateScoped(DriveService.ScopeConstants.DriveFile);

                var driveService = new DriveService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "ScrapPurchasing",
                });

                // Upload file lên Google Drive
                var fileMetadata = new Google.Apis.Drive.v3.Data.File
                {
                    Name = file.FileName
                };

                string sImageUrl; // Đường dẫn Google Drive
                using (var stream = new FileStream(localFilePath, FileMode.Open))
                {
                    var request = driveService.Files.Create(fileMetadata, stream, file.ContentType);
                    request.Fields = "id, webViewLink";
                    var uploadResult = await request.UploadAsync();

                    if (uploadResult.Status != Google.Apis.Upload.UploadStatus.Completed)
                    {
                        throw new Exception("Upload to Google Drive failed.");
                    }

                    // Lấy thông tin file đã upload
                    var uploadedFile = request.ResponseBody;
                    sImageUrl = uploadedFile.WebViewLink;

                    var emails = new[] { "truongdangminhtan333@gmail.com" };

                    foreach (var email in emails)
                    {
                        var permission = new Permission
                        {
                            Type = "user",
                            Role = "writer",
                            EmailAddress = email
                        };

                        await driveService.Permissions.Create(permission, uploadedFile.Id).ExecuteAsync();
                    }
                }

                // Tạo payload để gửi tới API
                var data = new
                {
                    type = sType,
                    name = sName,
                    sellPrice = sSellPrice,
                    buyPrice = sBuyPrice,
                    description = sDescription,
                    image = sImageUrl,
                    imageForWeb = sImageForWeb
                };
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                // Lấy thông tin tài khoản từ session
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan == null)
                {
                    ViewBag.ErrorUpdate = "Phiên làm việc đã hết hạn hoặc bạn chưa đăng nhập!";
                    return View("Error");
                }

                string token = taiKhoan?.accessToken;

                // Gửi dữ liệu tới API
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    var response = await client.PutAsync(apiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        ViewBag.MessCre = "Cập nhật phế liệu thành công!";
                        var products = await GetProduct();
                        return View("Index", products); // Điều hướng tới trang thành công
                    }
                    else
                    {
                        return new HttpStatusCodeResult((int)response.StatusCode, "Failed to create scrap in API.");
                    }
                }
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, $"Error: {ex.Message}");
            }

        }

        public ActionResult Delete_Scrap_Partial()
        {
            return PartialView();
        }

        [HttpGet]
        public async Task<ActionResult> Delete_Scrap(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Mess"] = "Vui lòng chọn phế liệu cần xóa.";
                return RedirectToAction("Index");
            }

            var products = await GetProduct();
            Product product = products.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.OrdinalIgnoreCase));
            if (product == null)
            {
                TempData["Mess"] = "Không tìm thấy phế liệu cần xóa.";
                return RedirectToAction("Index");
            }

            return View("Delete_Scrap",product);
        }

        [HttpPost]
        public async Task<ActionResult> Delete_Scrap(FormCollection f)
        {

            string sNameProduct = f["Name"].ToString();
            if (string.IsNullOrEmpty(sNameProduct))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin!";
                return View("Error");
            }

            var apiUrl = $"http://localhost:333/admin/deleteScrap/{sNameProduct}";
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                ViewBag.Error = "Phiên làm việc đã hết hạn hoặc bạn chưa đăng nhập!";
                return View("Error");
            }
            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;
            if (!string.IsNullOrEmpty(token) && role == "admin")
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                    var requestMessage = new HttpRequestMessage(HttpMethod.Delete, apiUrl);
                    var response = await client.SendAsync(requestMessage);
                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        var responseData = JsonConvert.DeserializeObject<dynamic>(responseContent);
                        ViewBag.Mess = responseData.message;
                    }
                    else
                    {
                        ViewBag.Error = "Xóa xe thất bại";
                    }
                    var products = await GetProduct();
                    return View("Index", products);
                }
            }
            else
            {
                ViewBag.Error = "Token không hợp lệ!";
            }
            return View("Error");
        }
    }
}
