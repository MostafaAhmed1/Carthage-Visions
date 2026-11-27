namespace ECommerceApp.Domain.Entities;

public class Address : EntityBase
{
    public Guid UserId { get; set; }
    public User User { get; set; }
    public string Country { get; set; } = "уеб";
    public string Phone { get; set; }
    public string Governorate { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
    public string? PostalCode { get; set; }
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
}