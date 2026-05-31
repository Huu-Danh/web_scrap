using Newtonsoft.Json;
using Scrap_purchasing_distribution.Models.Chatbot;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Scrap_purchasing_distribution.Controllers
{
    public class ConsultantChatController : Controller
    {
        private const string DefaultRagChatApiBaseUrl = "http://localhost:8000/api/v1";
        private const string ErrorMessage = "Hiện tại hệ thống tư vấn đang bận. Vui lòng thử lại sau.";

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

        [HttpPost]
        public async Task<ActionResult> Send()
        {
            ConsultantChatRequest request;

            try
            {
                if (Request.InputStream.CanSeek)
                {
                    Request.InputStream.Position = 0;
                }

                using (var reader = new StreamReader(Request.InputStream))
                {
                    var body = await reader.ReadToEndAsync();
                    request = JsonConvert.DeserializeObject<ConsultantChatRequest>(body);
                }
            }
            catch
            {
                return Json(new { success = false, message = ErrorMessage });
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return Json(new { success = false, message = ErrorMessage });
            }

            var sessionId = string.IsNullOrWhiteSpace(request.SessionId)
                ? "web-" + (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalMilliseconds + "-" + Guid.NewGuid().ToString("N").Substring(0, 8)
                : request.SessionId.Trim();

            try
            {
                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) })
                {
                    var ragRequest = new RagChatRequest
                    {
                        SessionId = sessionId,
                        Message = request.Message.Trim(),
                        TopK = 5,
                        ScoreThreshold = 0.2
                    };

                    var json = JsonConvert.SerializeObject(ragRequest);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(RagChatApiBaseUrl + "/chat", content);

                    if (!response.IsSuccessStatusCode)
                    {
                        return Json(new { success = false, message = ErrorMessage });
                    }

                    var responseJson = await response.Content.ReadAsStringAsync();
                    var ragResponse = JsonConvert.DeserializeObject<RagChatResponse>(responseJson);

                    if (ragResponse == null || string.IsNullOrWhiteSpace(ragResponse.Answer))
                    {
                        return Json(new { success = false, message = ErrorMessage });
                    }

                    var sources = (ragResponse.Sources ?? new List<RetrievedChunk>())
                        .Select(s => new
                        {
                            chunkId = s.ChunkId,
                            source = s.Source,
                            text = s.Text,
                            score = s.Score,
                            chunkIndex = s.ChunkIndex
                        })
                        .ToList();

                    return Json(new
                    {
                        success = true,
                        sessionId = string.IsNullOrWhiteSpace(ragResponse.SessionId) ? sessionId : ragResponse.SessionId,
                        answer = ragResponse.Answer,
                        sources
                    });
                }
            }
            catch
            {
                return Json(new { success = false, message = ErrorMessage });
            }
        }
    }
}
