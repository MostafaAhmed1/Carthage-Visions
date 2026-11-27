using System.ComponentModel.DataAnnotations;

namespace ECommerceApp.Application.DTOs
{
    public class EmailDto
    {
        [Required]
        [EmailAddress]
        public string To { get; set; } = string.Empty;
        
        public string? ToName { get; set; }
        
        [Required]
        public string Subject { get; set; } = string.Empty;
        
        [Required]
        public string Body { get; set; } = string.Empty;
        
        public bool IsHtml { get; set; } = true;
        
        public List<string>? Cc { get; set; }
        
        public List<string>? Bcc { get; set; }
        
        public Dictionary<string, string>? Attachments { get; set; }
    }

    public class ContactEmailDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        public string Message { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class EmailTemplateDto
    {
        public string TemplateName { get; set; } = string.Empty;
        public Dictionary<string, object> Parameters { get; set; } = new();
    }
}