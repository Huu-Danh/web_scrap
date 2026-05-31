using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace Scrap_purchasing_distribution.Services
{
    public static class ApiClient
    {
        private const string DefaultBaseUrl = "http://localhost:333";

        public static string BaseUrl
        {
            get
            {
                var configuredBaseUrl = ConfigurationManager.AppSettings["ApiBaseUrl"];
                return string.IsNullOrWhiteSpace(configuredBaseUrl)
                    ? DefaultBaseUrl
                    : configuredBaseUrl.TrimEnd('/');
            }
        }

        public static string JavaScriptBaseUrl
        {
            get
            {
                return BaseUrl.Replace("\\", "\\\\").Replace("'", "\\'");
            }
        }

        public static string Url(string relativeUrl)
        {
            if (string.IsNullOrWhiteSpace(relativeUrl))
            {
                return BaseUrl;
            }

            if (Uri.IsWellFormedUriString(relativeUrl, UriKind.Absolute))
            {
                return relativeUrl;
            }

            return BaseUrl + "/" + relativeUrl.TrimStart('/');
        }

        public static HttpClient CreateClient(string bearerToken = null)
        {
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };

            if (!string.IsNullOrWhiteSpace(bearerToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            }

            return client;
        }

        public static StringContent JsonContent(object value)
        {
            var json = JsonConvert.SerializeObject(value);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }
    }
}
