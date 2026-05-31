using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Scrap_purchasing_distribution.Models.RagDocuments;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Scrap_purchasing_distribution.Controllers
{
    public class RagDocumentController : Controller
    {
        private const string DefaultRagChatApiBaseUrl = "http://localhost:8000/api/v1";
        private const int MaxSourceLength = 512;
        private static readonly string[] AllowedExtensions = { ".pdf", ".docx" };

        private static string RagChatApiBaseUrl
        {
            get
            {
                var configuredUrl = ConfigurationManager.AppSettings["RagChatApiBaseUrl"];
                return string.IsNullOrWhiteSpace(configuredUrl)
                    ? DefaultRagChatApiBaseUrl
                    : configuredUrl.TrimEnd('/');
            }
        }

        [HttpGet]
        public ActionResult Index()
        {
            var denied = EnsureAdminAccess();
            if (denied != null)
            {
                return denied;
            }

            return View(new RagDocumentImportViewModel());
        }

        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> Upload(HttpPostedFileBase file, string source, string note)
        {
            var denied = EnsureAdminAccess();
            if (denied != null)
            {
                return denied;
            }

            var model = new RagDocumentImportViewModel
            {
                UploadSource = source,
                UploadNote = note,
                LastOperation = "upload"
            };

            if (file == null || file.ContentLength == 0)
            {
                return ViewResult(model, false, "Vui lòng chọn tệp PDF hoặc DOCX để import.");
            }

            var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                return ViewResult(model, false, "Chỉ hỗ trợ tệp .pdf và .docx.");
            }

            if (!string.IsNullOrWhiteSpace(source) && source.Trim().Length > MaxSourceLength)
            {
                return ViewResult(model, false, "Tên nguồn (source) không được vượt quá 512 ký tự.");
            }

            try
            {
                using (var client = CreateHttpClient())
                using (var content = new MultipartFormDataContent())
                {
                    if (file.InputStream.CanSeek)
                    {
                        file.InputStream.Position = 0;
                    }

                    var streamContent = new StreamContent(file.InputStream);
                    streamContent.Headers.ContentType = new MediaTypeHeaderValue(GetContentType(extension));
                    content.Add(streamContent, "file", Path.GetFileName(file.FileName));

                    if (!string.IsNullOrWhiteSpace(source))
                    {
                        content.Add(new StringContent(source.Trim()), "source");
                    }

                    var metadataJson = BuildMetadataJson(note);
                    content.Add(new StringContent(metadataJson, Encoding.UTF8, "application/json"), "metadata");

                    var response = await client.PostAsync(RagChatApiBaseUrl + "/documents/upload", content);
                    return await HandleIngestResponse(model, response, "Import tài liệu thành công.");
                }
            }
            catch (Exception)
            {
                return ViewResult(model, false, "Không thể kết nối dịch vụ chatbot. Vui lòng kiểm tra RAG API đang chạy.");
            }
        }

        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> ImportText(string source, string text, string note)
        {
            var denied = EnsureAdminAccess();
            if (denied != null)
            {
                return denied;
            }

            var model = new RagDocumentImportViewModel
            {
                TextSource = source,
                TextContent = text,
                TextNote = note,
                LastOperation = "text"
            };

            if (string.IsNullOrWhiteSpace(source))
            {
                return ViewResult(model, false, "Vui lòng nhập tên nguồn (source).");
            }

            if (source.Trim().Length > MaxSourceLength)
            {
                return ViewResult(model, false, "Tên nguồn (source) không được vượt quá 512 ký tự.");
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                return ViewResult(model, false, "Vui lòng nhập nội dung cần import.");
            }

            try
            {
                using (var client = CreateHttpClient())
                {
                    var payload = new
                    {
                        source = source.Trim(),
                        text = text,
                        metadata = BuildMetadata(note)
                    };

                    var json = JsonConvert.SerializeObject(payload);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(RagChatApiBaseUrl + "/documents/text", content);
                    return await HandleIngestResponse(model, response, "Import nội dung thành công.");
                }
            }
            catch (Exception)
            {
                return ViewResult(model, false, "Không thể kết nối dịch vụ chatbot. Vui lòng kiểm tra RAG API đang chạy.");
            }
        }

        [HttpPost]
        public async Task<ActionResult> DeleteSource(string source)
        {
            var denied = EnsureAdminAccess();
            if (denied != null)
            {
                return denied;
            }

            var model = new RagDocumentImportViewModel
            {
                DeleteSource = source,
                LastOperation = "delete"
            };

            if (string.IsNullOrWhiteSpace(source))
            {
                return ViewResult(model, false, "Vui lòng nhập tên nguồn (source) cần xóa.");
            }

            if (source.Trim().Length > MaxSourceLength)
            {
                return ViewResult(model, false, "Tên nguồn (source) không được vượt quá 512 ký tự.");
            }

            try
            {
                using (var client = CreateHttpClient())
                {
                    var encodedSource = EncodeSourceForUrl(source.Trim());
                    var response = await client.DeleteAsync(RagChatApiBaseUrl + "/documents/" + encodedSource);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseJson = await response.Content.ReadAsStringAsync();
                        var deleteResult = JsonConvert.DeserializeObject<RagDeleteResponse>(responseJson);
                        model.LastDeleteResult = deleteResult;
                        model.LastSuccess = true;
                        model.LastMessage = "Xóa dữ liệu chatbot thành công.";
                        return View("Index", model);
                    }

                    var errorMessage = await ParseApiErrorMessage(response);
                    return ViewResult(model, false, errorMessage);
                }
            }
            catch (Exception)
            {
                return ViewResult(model, false, "Không thể kết nối dịch vụ chatbot. Vui lòng kiểm tra RAG API đang chạy.");
            }
        }

        private ActionResult EnsureAdminAccess()
        {
            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan == null)
            {
                return RedirectToAction("Signin", "Admin");
            }

            string role = taiKhoan?.role;
            if (role != "admin")
            {
                ViewBag.Error = "Bạn không có quyền truy cập trang quản lý dữ liệu chatbot.";
                return View("Error");
            }

            return null;
        }

        private static HttpClient CreateHttpClient()
        {
            return new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        }

        private Dictionary<string, object> BuildMetadata(string note)
        {
            var metadata = new Dictionary<string, object>
            {
                { "imported_by", "admin" },
                { "imported_at", DateTime.UtcNow.ToString("o") }
            };

            var taiKhoan = Session["TaiKhoan"] as dynamic;
            if (taiKhoan != null)
            {
                var email = taiKhoan?.email as string;
                if (!string.IsNullOrWhiteSpace(email))
                {
                    metadata["imported_by"] = email;
                }

                var fullName = taiKhoan?.fullName as string;
                if (!string.IsNullOrWhiteSpace(fullName))
                {
                    metadata["imported_by_name"] = fullName;
                }
            }

            if (!string.IsNullOrWhiteSpace(note))
            {
                metadata["note"] = note.Trim();
            }

            return metadata;
        }

        private string BuildMetadataJson(string note)
        {
            return JsonConvert.SerializeObject(BuildMetadata(note));
        }

        private async Task<ActionResult> HandleIngestResponse(
            RagDocumentImportViewModel model,
            HttpResponseMessage response,
            string successMessage)
        {
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                var ingestResult = JsonConvert.DeserializeObject<RagIngestResponse>(responseJson);
                model.LastIngestResult = ingestResult;
                model.LastSuccess = true;
                model.LastMessage = successMessage;
                return View("Index", model);
            }

            var errorMessage = await ParseApiErrorMessage(response);
            return ViewResult(model, false, errorMessage);
        }

        private ActionResult ViewResult(RagDocumentImportViewModel model, bool success, string message)
        {
            model.LastSuccess = success;
            model.LastMessage = message;
            return View("Index", model);
        }

        private static async Task<string> ParseApiErrorMessage(HttpResponseMessage response)
        {
            var body = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(body))
            {
                return "Dịch vụ chatbot trả về lỗi (HTTP " + (int)response.StatusCode + ").";
            }

            try
            {
                var json = JObject.Parse(body);

                var error = json["error"];
                if (error != null)
                {
                    var message = error["message"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(message))
                    {
                        return message;
                    }
                }

                var detail = json["detail"];
                if (detail != null)
                {
                    if (detail.Type == JTokenType.String)
                    {
                        return detail.ToString();
                    }

                    if (detail.Type == JTokenType.Array && detail.HasValues)
                    {
                        var first = detail.First;
                        var msg = first["msg"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(msg))
                        {
                            return msg;
                        }
                    }
                }
            }
            catch (JsonException)
            {
                // Fall through to generic message.
            }

            return "Dịch vụ chatbot trả về lỗi (HTTP " + (int)response.StatusCode + ").";
        }

        private static string GetContentType(string extension)
        {
            switch (extension)
            {
                case ".pdf":
                    return "application/pdf";
                case ".docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                default:
                    return "application/octet-stream";
            }
        }

        private static string EncodeSourceForUrl(string source)
        {
            return string.Join("/", source.Split('/').Select(Uri.EscapeDataString));
        }
    }
}
