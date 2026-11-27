using System;
using System.Collections.Generic;
using ECommerceApp.Application.Dtos.Common;

namespace ECommerceApp.Application.Dtos;

public class CartDto : BaseDto
{
    public Guid UserId { get; set; }
    public List<CartItemDto> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public bool IsActive { get; set; }
}

public class CartItemDto : BaseDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; }
    public string ProductImage { get; set; }
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

public class AddToCartDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public class UpdateCartItemDto
{
    public Guid CartItemId { get; set; }
    public int Quantity { get; set; }
}

public class MergeCartDto
{
    public List<MergeCartItemDto> Items { get; set; } = new();
}

public class MergeCartItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}