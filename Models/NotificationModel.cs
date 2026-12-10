using Microsoft.AspNetCore.Http;

namespace NotificationApp.Models
{
    public class NotificationModel
    {
        public string Channel { get; set; } // "email" или "telegram"
        public string Recipient { get; set; } // Email или Chat ID
        public string Subject { get; set; }
        public string Message { get; set; }
        public IFormFile Attachment { get; set; } // Файл
    }
} 