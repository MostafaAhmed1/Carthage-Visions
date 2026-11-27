using System;
using System.Collections.Generic;

namespace ECommerceApp.Domain.Entities;

public class Cart : EntityBase
{
    public Guid UserId { get; set; }
    public User User { get; set; }
    public List<CartItem> Items { get; set; } = new();
    public decimal TotalAmount => Items.Count > 0 ? Items.Where(w => w.IsActive).Sum(item => item.Subtotal) : 0;
    public bool IsActive { get; set; } = true;
}