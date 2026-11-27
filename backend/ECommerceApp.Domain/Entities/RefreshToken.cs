using System;

namespace ECommerceApp.Domain.Entities
{
    public class RefreshToken : EntityBase
    {
        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsRevoked { get; set; }
        public bool IsUsed { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
    }
}