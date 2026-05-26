using Newtonsoft.Json;
using Scrap_purchasing_distribution.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace Scrap_purchasing_distribution.Controllers
{
    public class EmployeeController : Controller
    {
        public async Task<ActionResult> Index()
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var employees = await GetEmployees(token);
                return View("Index", employees);
            }
            return View("Error");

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

        public ActionResult Update_Employee_Partial()
        {
            return PartialView();
        }

        [HttpGet]
        public async Task<ActionResult> Update_Employee(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["Mess"] = "Vui lòng chọn nhân viên cần cập nhật.";
                return RedirectToAction("Index");
            }

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var employees = await GetEmployees(token);
                var employee = employees.Where(t=> t.Email == email).FirstOrDefault();
                if (employee == null)
                {
                    TempData["Mess"] = "Không tìm thấy nhân viên cần cập nhật.";
                    return RedirectToAction("Index");
                }

                return View("Update_Employee", employee);
            }
            return View("Error");
        }

        [HttpPost]
        public async Task<ActionResult> Update_Employee(FormCollection f)
        {
            string sEmail = f["Email"]?.ToString();
            string sNewEmail = f["txtNewEmail"]?.ToString();
            string sFullName = f["FullName"]?.ToString();
            string sPhone = f["PhoneNumber"]?.ToString();
            string sAddress = f["Address"]?.ToString();
            string sBirthDay = f["DateOfBirth"]?.ToString();
            string sGender = f["Gender"]?.ToString();
            string sRole = f["Role"]?.ToString();
            string IsEnabled = f["IsEnabled"].ToString();

            if (string.IsNullOrEmpty(sEmail) || string.IsNullOrEmpty(sNewEmail) || string.IsNullOrEmpty(sFullName) ||
                string.IsNullOrEmpty(sPhone) || string.IsNullOrEmpty(sAddress) || string.IsNullOrEmpty(sBirthDay) ||
                string.IsNullOrEmpty(sGender) || string.IsNullOrEmpty(sRole) || string.IsNullOrEmpty(IsEnabled))
            {
                ViewBag.ErrorUpdate = "Vui lòng nhập đầy đủ thông tin!";
                return View("Error");
            }

            var apiUrl = $"http://localhost:333/admin/updateEmployee";
            var taiKhoan = Session["TaiKhoan"] as dynamic;

            if (taiKhoan == null)
            {
                ViewBag.ErrorUpdate = "Phiên làm việc đã hết hạn hoặc bạn chưa đăng nhập!";
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || role != "admin")
            {
                ViewBag.ErrorUpdate = "Token không hợp lệ hoặc bạn không có quyền truy cập!";
                return View("Error");
            }

            var data = new
            {
                email = sEmail,
                newEmail = sNewEmail,
                fullName = sFullName,
                phoneNumber = sPhone,
                address = sAddress,
                dateOfBirth = sBirthDay,
                gender = sGender,
                roleName = sRole,
                isEnabled = IsEnabled
            };

            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                try
                {
                    var response = await client.PutAsync(apiUrl, content);
                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        var responseData = JsonConvert.DeserializeObject<dynamic>(responseContent);
                        ViewBag.MessUpdate = responseData?.message ?? "Cập nhật thành công!";
                        var employees = await GetEmployees(token);
                        return View("Index", employees);
                    }
                    else
                    {
                        ViewBag.ErrorUpdate = $"Cập nhật thất bại! Mã lỗi: {response.StatusCode}";
                        return View("Error");
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorUpdate = $"Lỗi khi gọi API: {ex.Message}";
                    return View("Error");
                }
            }
        }

        public ActionResult Delete_Employee_Partial()
        {
            return PartialView();
        }

        [HttpGet]
        public async Task<ActionResult> Delete_Employee(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["Mess"] = "Vui lòng chọn nhân viên cần xóa.";
                return RedirectToAction("Index");
            }

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            // Kiểm tra tài khoản và quyền admin
            if (taiKhoan != null)
            {
                string token = taiKhoan?.accessToken;
                string role = taiKhoan?.role;
                var employees = await GetEmployees(token);
                var employee = employees.Where(t => t.Email == email).FirstOrDefault();
                if (employee == null)
                {
                    TempData["Mess"] = "Không tìm thấy nhân viên cần xóa.";
                    return RedirectToAction("Index");
                }

                return View(employee);
            }
            return View("Error");
        }

        [HttpPost]
        public async Task<ActionResult> Delete_Employee(FormCollection f)
        {
            string sEmail = f["Email"]?.ToString();


            if (string.IsNullOrEmpty(sEmail))
            {
                ViewBag.ErrorDel = "Vui lòng nhập đầy đủ thông tin!";
                return View("Error");
            }

            var apiUrl = $"http://localhost:333/admin/deleteEmployee";
            var taiKhoan = Session["TaiKhoan"] as dynamic;

            if (taiKhoan == null)
            {
                ViewBag.ErrorDel = "Phiên làm việc đã hết hạn hoặc bạn chưa đăng nhập!";
                return View("Error");
            }

            string token = taiKhoan?.accessToken;
            string role = taiKhoan?.role;

            if (string.IsNullOrEmpty(token) || role != "admin")
            {
                ViewBag.ErrorDel = "Token không hợp lệ hoặc bạn không có quyền truy cập!";
                return View("Error");
            }

            var data = new
            {
                email = sEmail,
            };

            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                try
                {
                    var response = await client.PutAsync(apiUrl, content);
                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        var responseData = JsonConvert.DeserializeObject<dynamic>(responseContent);
                        ViewBag.MessDel = responseData?.message ?? "Xóa nhân viên thành công!";
                        var employees = await GetEmployees(token);
                        return View("Index", employees);
                    }
                    else
                    {
                        ViewBag.ErrorDel = $"Xóa thất bại! Mã lỗi: {response.StatusCode}";
                        return View("Error");
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.ErrorDel = $"Lỗi khi gọi API: {ex.Message}";
                    return View("Error");
                }
            }
        }

    }
}
