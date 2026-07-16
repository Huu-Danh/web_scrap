using System;

namespace Scrap_purchasing_distribution.Models
{
    [Serializable]
    public class TaiKhoanSession
    {
        public string accessToken { get; set; }
        public string role { get; set; }
        public string fullName { get; set; }
        public string email { get; set; }
    }
}
