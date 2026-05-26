using Google.Apis.Util;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using Scrap_purchasing_distribution.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using static System.Net.WebRequestMethods;

namespace Scrap_purchasing_distribution.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient httpClient;

        public AdminController()
        {
            httpClient = new HttpClient();
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Signin()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Signin(FormCollection f)
        {
            var apiUrl = "http://localhost:333/auth/signin";

            // Lấy username và password từ form
            string sUsername = f["txtUsername"].ToString();
            string sPassword = f["txtPassword"].ToString();

            // Dữ liệu gửi đến API
            var data = new
            {
                email = sUsername,
                password = sPassword,
            };

            // Chuyển đổi dữ liệu thành JSON
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Gửi request POST tới API
            var response = await httpClient.PostAsync(apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                // Giả sử API trả về một mã token khi đăng nhập thành công
                var responseData = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(responseData);
                if (result.role == "admin" || result.role == "accountant")
                {
                    Session["TaiKhoan"] = result;
                    // Chuyển hướng đến trang Admin nếu đăng nhập thành công
                    return RedirectToAction("Index", "Admin");
                }
                ViewBag.Error = "Đăng nhập thất bại. Vui lòng kiểm tra thông tin.";
                return View("Signin");  // Trả về trang đăng nhập nếu lỗi
            }
            else
            {
                // Xử lý khi đăng nhập thất bại, ví dụ như trả về lỗi hoặc hiển thị lại form đăng nhập
                ViewBag.Error = "Đăng nhập thất bại. Vui lòng kiểm tra thông tin.";
                return View("Signin");  // Trả về trang đăng nhập nếu lỗi
            }
        }

        public ActionResult Logout()
        {
            Session["TaiKhoan"] = null;
            return View("Signin");
        }

        public ActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Signup(FormCollection f)
        {
            var apiUrl = "http://localhost:333/admin/createEmployee";
            string sFullName = f["txtFullName"].ToString();
            string sEmail = f["txtEmail"].ToString();
            string sPhone = f["txtPhone"].ToString();
            string sPassword = f["txtPassword"].ToString();
            string sConfirm = f["txtConfirm"].ToString();
            string sGender = f["Gender"].ToString();
            string sBirthDay = f["txtBirthDay"].ToString();
            string sAddress = f["txtAddress"].ToString();
            string sRole = f["Role"].ToString();
            if (sPassword != sConfirm)
            {
                ViewBag.MessError = "Password không trùng khớp!";
                return View("Signup");
            }
            else
            {
                var data = new
                {
                    fullName = sFullName,
                    email = sEmail,
                    phoneNumber = sPhone,
                    password = sPassword,
                    dateOfBirth = sBirthDay,
                    address = sAddress,
                    gender = sGender,
                    roleName = sRole,
                };

                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan != null)
                {
                    string token = taiKhoan?.accessToken;
                    string role = taiKhoan?.role;
                    if (role != "admin")
                    {
                        ViewBag.Mess = "Bạn không có quyền đăng ký tài khoản nhân viên" + sFullName;
                        return RedirectToAction("Signup");
                    }
                    if (!string.IsNullOrEmpty(token))
                    {
                        using (var client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                            var response = await client.PostAsync(apiUrl, content);
                            if (response.IsSuccessStatusCode)
                            {
                                ViewBag.Mess = "Đăng ký thành công cho nhân viên " + sFullName;
                                return View("Signup");
                            }
                            else
                            {
                                ViewBag.MessError = "Đăng ký thất bại!";
                            }
                        }
                    }
                    else
                    {
                        ViewBag.MessError = "Token không hợp lệ!";
                    }
                }
                else
                {
                    ViewBag.MessError = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                }
            }
            return View("Signup");
        }

        public ActionResult Forgot_Password()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Forgot_Password(FormCollection f)
        {
            var apiUrl = "http://localhost:333/auth/forgotPassword";
            string sEmail = f["txtEmail"].ToString();
            if (!string.IsNullOrEmpty(sEmail))
            {
                var data = new
                {
                    email = sEmail
                };
                // Chuyển đổi dữ liệu thành JSON
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Gửi request POST tới API
                var response = await httpClient.PostAsync(apiUrl, content);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Email"] = sEmail;
                    return RedirectToAction("Reset_Password", "Admin");
                }
                else
                {
                    // Xử lý khi đăng nhập thất bại, ví dụ như trả về lỗi hoặc hiển thị lại form đăng nhập
                    ViewBag.Mess = "Mail không tồn tại";
                    return View("Forgot_Password");  // Trả về trang đăng nhập nếu lỗi
                }
            }
            return View();
        }

        public ActionResult Reset_Password()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Reset_Password(FormCollection f)
        {
            var apiUrl = "http://localhost:333/auth/resetPassword";
            string sEmail = TempData["Email"] as string;
            string sToken = f["txtToken"].ToString();
            string sNewPassword = f["txtNewPassword"].ToString();
            if (!string.IsNullOrEmpty(sEmail) || !string.IsNullOrEmpty(sToken) || !string.IsNullOrEmpty(sNewPassword))
            {
                var data = new
                {
                    email = sEmail,
                    token = sToken,
                    newPassword = sNewPassword
                };
                // Chuyển đổi dữ liệu thành JSON
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Gửi request POST tới API
                var response = await httpClient.PutAsync(apiUrl, content);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Signin", "Admin");
                }
                else
                {
                    ViewBag.Mess = "Vui lòng nhập lại mã token hợp lệ";
                    return View("Reset_Password");
                }

            }
            return View();
        }

        public ActionResult Create_Collection_Vehicle_Partial()
        {
            return PartialView();
        }

        [HttpGet]
        public async Task<ActionResult> Create_Collection_Vehicle()
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;

            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;

                if (!string.IsNullOrEmpty(token) && role == "admin")
                {
                    var apiUrl = "http://localhost:333/admin/getAllCollectionVehicles";

                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token); // Thêm token vào header

                        try
                        {
                            HttpResponseMessage response = await client.GetAsync(apiUrl);

                            if (response.IsSuccessStatusCode)
                            {
                                var jsonData = await response.Content.ReadAsStringAsync();

                                // Deserialize JSON thành đối tượng ApiResponse
                                var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(jsonData);
                                // Truyền danh sách xe thu gom và tài xế tới View
                                return View(apiResponse.Vehicles);
                            }
                            else
                            {
                                ViewBag.ErrorCre = $"API returned status code: {response.StatusCode}";
                                return View("Error");
                            }
                        }
                        catch (Exception ex)
                        {
                            ViewBag.ErrorCre = ex.Message;
                            return View("Error");
                        }
                    }
                }
                else
                {
                    ViewBag.ErrorCre = "Bạn không có quyền truy cập.";
                    return View("Error");
                }
            }
            else
            {
                ViewBag.ErrorCre = "Vui lòng đăng nhập để tiếp tục.";
                return View("Error");
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create_Collection_Vehicle(FormCollection f)
        {
            var apiUrl = "http://localhost:333/admin/createCollectionVehicle";
            string sVehiclePlate = f["txtVehiclePlate"].ToString();
            string sVehicleLoad = f["txtVehicleLoad"].ToString();
            string sEmail = f["txtEmail"].ToString();
            if (!string.IsNullOrEmpty(sVehiclePlate) && !string.IsNullOrEmpty(sVehicleLoad) && !string.IsNullOrEmpty(sEmail))
            {
                var data = new
                {
                    vehiclePlate = sVehiclePlate,
                    email = sEmail,
                    vehicleLoad = sVehicleLoad,
                };

                // Chuyển đổi dữ liệu thành JSON
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                // Lấy token từ session
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan != null)
                {
                    string token = taiKhoan?.accessToken;
                    string role = taiKhoan?.role;

                    if (!string.IsNullOrEmpty(token) && role == "admin")
                    {
                        // Nếu token tồn tại, tiếp tục gửi yêu cầu API
                        using (var client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                            var response = await client.PostAsync(apiUrl, content);
                            if (response.IsSuccessStatusCode)
                            {
                                // Lấy dữ liệu JSON từ phản hồi của API
                                var responseContent = await response.Content.ReadAsStringAsync();
                                var responseData = JsonConvert.DeserializeObject<dynamic>(responseContent);
                                ViewBag.MessCre = responseData.message;
                            }
                            else
                            {
                                ViewBag.ErrorCre = "Thêm xe mới thất bại";
                            }
                            var vehicles = await GetVehicleListFromApi(token);
                            return View("Create_Collection_Vehicle", vehicles);
                        }
                    }
                    else
                    {
                        ViewBag.Error = "Token không hợp lệ!";
                    }
                }
                else
                {
                    ViewBag.Error = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                }
            }
            return View("Create_Collection_Vehicle");
        }

        public ActionResult Delete_Collection_Vehicle_Partial()
        {
            return PartialView();
        }

        [HttpGet]
        public async Task<ActionResult> Delete_Collection_Vehicle(string VehiclePlate)
        {
            if (string.IsNullOrWhiteSpace(VehiclePlate))
            {
                TempData["Mess"] = "Vui lòng chọn xe cần xóa.";
                return RedirectToAction("Create_Collection_Vehicle");
            }

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var Vehicles = await GetVehicleListFromApi(token);
                var VehicleInfo = Vehicles.Where(t => t.Vehicle.VehiclePlate == VehiclePlate).FirstOrDefault();
                if (VehicleInfo == null)
                {
                    TempData["Mess"] = "Không tìm thấy xe cần xóa.";
                    return RedirectToAction("Create_Collection_Vehicle");
                }

                return View(VehicleInfo);
            }
            return View("Error");
        }

        [HttpPost]
        public async Task<ActionResult> Delete_Collection_Vehicle(FormCollection f)
        {
            var vehiclePlate = f["Vehicle.VehiclePlate"].ToString();
            if (!string.IsNullOrEmpty(vehiclePlate))
            {
                var apiUrl = $"http://localhost:333/admin/deleteCollectionVehicle/{vehiclePlate}";
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan != null)
                {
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
                                ViewBag.MessDel = responseData.message;
                            }
                            else
                            {
                                ViewBag.ErrorDel = "Xóa xe thất bại";
                            }
                            var vehicles = await GetVehicleListFromApi(token);
                            return View("Create_Collection_Vehicle", vehicles);
                        }
                    }
                    else
                    {
                        ViewBag.ErrorDel = "Token không hợp lệ!";
                    }
                }
                else
                {
                    ViewBag.Error = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                }
            }
            return View("Error");
        }

        [HttpGet]
        public async Task<ActionResult> Collection_Schedule()
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var data = await GetCollectionSchedules(token);

                return View(data);
            }
            return View("Error");

        }

        [HttpGet]
        public async Task<ActionResult> Confirm_Collection_Schedules(string id)
        {
            var apiUrl = "http://localhost:333/admin/confirmCollectionSchedules";
            if (id != null)
            {

                var data = new
                {
                    scheduleIds = "[" + id + "]",
                };
                // Chuyển đổi dữ liệu thành JSON
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                // Lấy token từ session
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan != null)
                {
                    string token = taiKhoan?.accessToken;
                    string role = taiKhoan?.role;

                    if (!string.IsNullOrEmpty(token) && role == "admin")
                    {
                        // Nếu token tồn tại, tiếp tục gửi yêu cầu API
                        using (var client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                            var response = await client.PostAsync(apiUrl, content);
                            if (response.IsSuccessStatusCode)
                            {
                                ViewBag.Mess = "Xác nhận thành công";
                            }
                            else
                            {
                                ViewBag.Error = "Xác nhận thất bại";
                            }
                            var Schedules = await GetCollectionSchedules(token);
                            return View("Collection_Schedule", Schedules);
                        }
                    }
                    else
                    {
                        ViewBag.Error = "Token không hợp lệ!";
                    }
                }
                else
                {
                    ViewBag.Error = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                }
            }
            return View("Error");
        }

        [HttpGet]
        public async Task<ActionResult> Cancel_Collection_Schedule(int? id)
        {
            if (!id.HasValue)
            {
                TempData["Mess"] = "Vui lòng chọn lịch thu gom cần hủy.";
                return RedirectToAction("Collection_Schedule");
            }

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var data = await GetCollectionSchedules(token);
                var Schedule = data.Where(t => t.Id == id.Value).FirstOrDefault();
                if (Schedule == null)
                {
                    TempData["Mess"] = "Không tìm thấy lịch thu gom cần hủy.";
                    return RedirectToAction("Collection_Schedule");
                }

                return View(Schedule);
            }
            return View("Error");
        }

        [HttpPost]
        public async Task<ActionResult> Cancel_Collection_Schedule(FormCollection f)
        {
            var apiUrl = $"http://localhost:333/admin/cancelCollectionSchedule";
            string sId = f["Id"].ToString();
            string sMsg = f["txtReason"].ToString();
            if (!string.IsNullOrEmpty(sMsg) || !string.IsNullOrEmpty(sId))
            {
                var data = new
                {
                    scheduleId = sId,
                    msg = sMsg,
                };
                // Chuyển đổi dữ liệu thành JSON
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                // Lấy token từ session
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan != null)
                {
                    string token = taiKhoan?.accessToken;
                    string role = taiKhoan?.role;

                    if (!string.IsNullOrEmpty(token) && role == "admin")
                    {
                        // Nếu token tồn tại, tiếp tục gửi yêu cầu API
                        using (var client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                            var response = await client.PostAsync(apiUrl, content);
                            if (response.IsSuccessStatusCode)
                            {
                                ViewBag.Mess = "Hủy lịch thu gom thành công";
                            }
                            else
                            {
                                ViewBag.Error = "Hủy lịch thu gom  thất bại";
                            }
                            var Schedules = await GetCollectionSchedules(token);
                            return View("Collection_Schedule", Schedules);
                        }
                    }
                    else
                    {
                        ViewBag.Error = "Token không hợp lệ!";
                    }
                }
                else
                {
                    ViewBag.Error = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                }
            }
            return View("Error");
        }

        [HttpGet]
        public async Task<ActionResult> ConfirmBrokenReport(string pVehiclePlate)
        {
            string apiUrl = "http://localhost:333/admin/confirmBrokenReport";

            if (pVehiclePlate == null)
            {
                return View("Error");
            }

            var data = new
            {
                vehiclePlate = pVehiclePlate,
            };
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var taiKhoan = Session["TaiKhoan"] as dynamic;

            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;

                if (!string.IsNullOrEmpty(token) && role == "admin")
                {
                    // If token exists, continue sending the API request
                    using (var client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                        var response = await client.PostAsync(apiUrl, content);
                        if (response.IsSuccessStatusCode)
                        {
                            ViewBag.Mess = "Duyệt báo cáo hỏng xe thành công";
                        }
                        else
                        {
                            ViewBag.Error = "Duyệt báo cáo hỏng xe thất bại";
                        }

                        var vehicles = await GetVehicleListFromApi(token);
                        return View("Create_Collection_Vehicle", vehicles);
                    }
                }
                else
                {
                    ViewBag.Error = "Token không hợp lệ!";
                    return View("Error"); // Explicit return for invalid token
                }
            }
            else
            {
                ViewBag.Error = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                return View("Error"); // Explicit return for session expiry
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetBrokenReport(string pVehiclePlate)
        {
            if (string.IsNullOrEmpty(pVehiclePlate))
            {
                ViewBag.Error = "Biển số xe không được để trống.";
                return View("Error");
            }

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                ViewBag.Error = "Phiên làm việc đã hết hạn hoặc bạn không có quyền truy cập.";
                return View("Error");
            }
            string token = taiKhoan.accessToken;
            string apiUrl = $"http://localhost:333/admin/getBrokenReport/{pVehiclePlate}";

            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                    var response = await client.GetAsync(apiUrl);

                    // Kiểm tra trạng thái trả về của API
                    if (!response.IsSuccessStatusCode)
                    {
                        ViewBag.Error = $"Lỗi từ API: {response.StatusCode} - {response.ReasonPhrase}";
                        return View("Error");
                    }

                    var jsonData = await response.Content.ReadAsStringAsync();
                    ApiResponseReport reports = JsonConvert.DeserializeObject<ApiResponseReport>(jsonData);
                    ViewBag.VehiclePlate = pVehiclePlate;
                    return View(reports);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Đã xảy ra lỗi: {ex.Message}";
                return View("Error");
            }
        }

        [HttpGet]
        public async Task<ActionResult> Assign_DriverAndCollector()
        {

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var unassignedUsers = await GetUnassignedUsers(token);
                var collectionVehicles = await GetAllCollectionVehiclesAndContainsInfor(token);
                var data = Tuple.Create(unassignedUsers, collectionVehicles);
                return View(data);
            }
            return View("Error");
        }

        [HttpPost]
        public async Task<ActionResult> Assign_DriverAndCollector(FormCollection f)
        {
            var apiUrl = "http://localhost:333/admin/assignDriverAndCollector";
            string sDrivers = f["Drivers"].ToString();
            string sCollectors = f["Collectors"].ToString();
            string sVehicles = f["VehiclePlate"].ToString();
            string sDistrict = f["District"].ToString();
            if (!string.IsNullOrEmpty(sDrivers) && !string.IsNullOrEmpty(sCollectors) && !string.IsNullOrEmpty(sDistrict))
            {
                var data = new
                {
                    driverEmail = sDrivers,
                    collectorEmail = sCollectors,
                    vehiclePlate = sVehicles,
                    districtName = sDistrict,
                };

                // Chuyển đổi dữ liệu thành JSON
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                // Lấy token từ session
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan != null)
                {
                    string token = taiKhoan?.accessToken;
                    string role = taiKhoan?.role;

                    if (!string.IsNullOrEmpty(token) && role == "admin")
                    {
                        // Nếu token tồn tại, tiếp tục gửi yêu cầu API
                        using (var client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                            var response = await client.PostAsync(apiUrl, content);
                            if (response.IsSuccessStatusCode)
                            {
                                ViewBag.Mess = "Phân công thành công";
                            }
                            else
                            {
                                ViewBag.ErrorCre = "Phân công thất bại";
                            }
                            var unassignedUsers = await GetUnassignedUsers(token);
                            var collectionVehicles = await GetAllCollectionVehiclesAndContainsInfor(token);
                            var datas = Tuple.Create(unassignedUsers, collectionVehicles);
                            return View("Assign_DriverAndCollector", datas);
                        }
                    }
                    else
                    {
                        ViewBag.Error = "Token không hợp lệ!";
                    }
                }
                else
                {
                    ViewBag.Error = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                }
            }
            return View("Assign_DriverAndCollector");
        }

        [HttpGet]
        public async Task<ActionResult> Update_Assign_Drier_AndCollector(string vehiclePlate)
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var user = await GetEmployees(token);
                List<Employee> filteredEmployees = user.Where(t => t.Role != "admin" && t.Role != "accountant" && t.Role != "user").ToList();
                var collectionVehicles = await GetAllCollectionVehiclesAndContainsInfor(token);
                var collectionVehicle = collectionVehicles.Vehicles.Where(t => t.Vehicle.VehiclePlate == vehiclePlate).FirstOrDefault();
                var datas = Tuple.Create(filteredEmployees, collectionVehicle);
                return View(datas);

            }
            return View("Error");

        }

        [HttpPost]
        public async Task<ActionResult> Update_Assign_Drier_AndCollector(FormCollection f)
        {
            var apiUrl = "http://localhost:333/admin/assignDriverAndCollector";
            string sDrivers = f["Drivers"].ToString();
            string sCollectors = f["Collectors"].ToString();
            string sVehicles = f["Item2.Vehicle.VehiclePlate"].ToString();
            string sDistrict = f["District"].ToString();
            if (!string.IsNullOrEmpty(sDrivers) && !string.IsNullOrEmpty(sCollectors) && !string.IsNullOrEmpty(sDistrict))
            {
                var data = new
                {
                    driverEmail = sDrivers,
                    collectorEmail = sCollectors,
                    vehiclePlate = sVehicles,
                    districtName = sDistrict,
                };

                // Chuyển đổi dữ liệu thành JSON
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                // Lấy token từ session
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan != null)
                {
                    string token = taiKhoan?.accessToken;
                    string role = taiKhoan?.role;

                    if (!string.IsNullOrEmpty(token) && role == "admin")
                    {
                        // Nếu token tồn tại, tiếp tục gửi yêu cầu API
                        using (var client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                            var response = await client.PostAsync(apiUrl, content);
                            if (response.IsSuccessStatusCode)
                            {
                                ViewBag.Mess = "Phân công thành công";
                            }
                            else
                            {
                                ViewBag.ErrorCre = "Phân công thất bại";
                            }
                            var unassignedUsers = await GetUnassignedUsers(token);
                            var collectionVehicles = await GetAllCollectionVehiclesAndContainsInfor(token);
                            var datas = Tuple.Create(unassignedUsers, collectionVehicles);
                            return View("Assign_DriverAndCollector", datas);
                        }
                    }
                    else
                    {
                        ViewBag.Error = "Token không hợp lệ!";
                    }
                }
                else
                {
                    ViewBag.Error = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                }
            }
            return View("Assign_DriverAndCollector");
        }

        [HttpGet]
        public async Task<ActionResult> ViewOrder()
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var data = await getAllOrder(token);
                return View(data);
            }
            return View("Error");
        }

        public async Task<ActionResult> ViewDetailOrder(int? id)
        {
            if (!id.HasValue)
            {
                TempData["Mess"] = "Vui lòng chọn đơn hàng cần xem.";
                return RedirectToAction("ViewOrder");
            }

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                ApiResponseOrder orders = await getAllOrder(token);
                var order = orders.Orders?.Where(t => t.Id.Equals(id.Value)).FirstOrDefault();
                if (order == null)
                {
                    TempData["Mess"] = "Không tìm thấy đơn hàng cần xem.";
                    return RedirectToAction("ViewOrder");
                }

                return View(order);
            }
            return View("Error");
        }

        [HttpGet]
        public async Task<ActionResult> confirmOrders(int? id)
        {
            var apiUrl = "http://localhost:333/admin/confirmOrders";
            if (id.HasValue)
            {
                var data = new
                {
                    orderIds = "[" + id.Value + "]"
                };
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                // Lấy token từ session
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan != null)
                {
                    string token = taiKhoan?.accessToken;
                    string role = taiKhoan?.role;

                    if (!string.IsNullOrEmpty(token) && role == "admin")
                    {
                        // Nếu token tồn tại, tiếp tục gửi yêu cầu API
                        using (var client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                            var response = await client.PostAsync(apiUrl, content);
                            if (response.IsSuccessStatusCode)
                            {
                                TempData["Mess"] = "Xác nhận thành công";
                            }
                            else
                            {
                                TempData["Mess"] = "Xác nhận thất bại";
                            }
                        }
                    }
                    else
                    {
                        TempData["Mess"] = "Token không hợp lệ!";
                    }
                }
                else
                {
                    TempData["Mess"] = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                }
            }
            return RedirectToAction("ViewOrder");
        }

        [HttpPost]
        public async Task<ActionResult> CancelOrder(FormCollection f)
        {
            var apiUrl = $"http://localhost:333/admin/cancelOrder";
            string sId = f["Id"].ToString();
            string sMsg = f["txtReason"].ToString();
            if (!string.IsNullOrEmpty(sMsg) || !string.IsNullOrEmpty(sId))
            {
                var data = new
                {
                    orderId = sId,
                    msg = sMsg,
                };
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var taiKhoan = Session["TaiKhoan"] as dynamic;
                if (taiKhoan != null)
                {
                    string token = taiKhoan?.accessToken;
                    string role = taiKhoan?.role;

                    if (!string.IsNullOrEmpty(token) && role == "admin")
                    {
                        using (var client = new HttpClient())
                        {
                            client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                            var response = await client.PostAsync(apiUrl, content);
                            if (response.IsSuccessStatusCode)
                            {
                                TempData["Mess"] = "Hủy lịch đặt thành công";
                            }
                            else
                            {
                                TempData["Mess"] = "Hủy lịch đặt thất bại";
                            }
                        }
                    }
                    else
                    {
                        TempData["Mess"] = "Token không hợp lệ!";
                    }
                }
                else
                {
                    TempData["Mess"] = "Phiên làm việc đã hết hạn hoặc chưa đăng nhập!";
                }
            }
            return RedirectToAction("ViewOrder");
        }

        public async Task<ApiUnassignedUsers> GetUnassignedUsers(string token)
        {
            using (var client = new HttpClient())
            {
                var apiUrl = "http://localhost:333/admin/getUnassignedUsers";
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();

                    // Deserialize JSON thành đối tượng ApiResponse
                    var apiResponse = JsonConvert.DeserializeObject<ApiUnassignedUsers>(jsonData);
                    return apiResponse;
                }
                else
                {
                    // Xử lý khi response không thành công
                    return new ApiUnassignedUsers();
                }
            }
        }

        public async Task<ApiVehicleWrapper> GetAllCollectionVehiclesAndContainsInfor(string token)
        {
            using (var client = new HttpClient())
            {
                var apiUrl = "http://localhost:333/admin/getAllCollectionVehiclesAndContainsInfor";
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();

                    // Deserialize JSON thành đối tượng ApiResponse
                    var apiResponse = JsonConvert.DeserializeObject<ApiVehicleWrapper>(jsonData);
                    return apiResponse;
                }
                else
                {
                    // Xử lý khi response không thành công
                    return new ApiVehicleWrapper();
                }
            }
        }

        public async Task<ApiResponseOrder> getAllOrder(string token)
        {

            using (var client = new HttpClient())
            {
                var apiUrl = "http://localhost:333/admin/getAllOrders";
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();

                    // Deserialize JSON thành đối tượng ApiResponse
                    var apiResponse = JsonConvert.DeserializeObject<ApiResponseOrder>(jsonData);
                    return apiResponse;
                }
                else
                {
                    // Xử lý khi response không thành công
                    return new ApiResponseOrder();
                }
            }
        }

        private async Task<List<Employee>> GetEmployees(string token)
        {
            using (var client = new HttpClient())
            {
                var apiUrl = "http://localhost:333/admin/getEmployees";
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                HttpResponseMessage response = await client.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();
                    // Deserialize JSON thành đối tượng ApiResponse
                    var apiResponse = JsonConvert.DeserializeObject<EmployeeResponse>(jsonData);
                    return apiResponse.Data;
                }
                else
                {
                    return new List<Employee>();
                }
            }
        }

        private async Task<List<VehicleInfo>> GetVehicleListFromApi(string token)
        {
            using (var client = new HttpClient())
            {
                var apiUrl = "http://localhost:333/admin/getAllCollectionVehicles";
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                HttpResponseMessage response = await client.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();

                    // Deserialize JSON thành đối tượng ApiResponse
                    var apiResponse = JsonConvert.DeserializeObject<ApiResponse>(jsonData);
                    return apiResponse.Vehicles;
                }
                else
                {
                    return new List<VehicleInfo>();
                }
            }
        }

        private async Task<List<Schedule>> GetCollectionSchedules(string token)
        {
            using (var client = new HttpClient())
            {
                var apiUrl = "http://localhost:333/admin/getAllCollectionSchedules";
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + token);
                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var jsonData = await response.Content.ReadAsStringAsync();

                    // Deserialize JSON thành đối tượng ApiResponse
                    var apiResponse = JsonConvert.DeserializeObject<ApiScrapItem>(jsonData);
                    var currentDate = DateTime.Now.Date;
                    var unconfirmedOrders = apiResponse?.Schedules?
                .Where(t => t.Status == "unconfirmed" && DateTime.Parse(t.Date) >= currentDate)
                .ToList();
                    // Kiểm tra và trả về danh sách nếu có dữ liệu
                    return unconfirmedOrders ?? new List<Schedule>();
                }
                else
                {
                    // Xử lý khi response không thành công
                    return new List<Schedule>();
                }
            }
        }

    }
}
