namespace ECommerceApp.Domain.Entities;

public class DirectTransferWallet : EntityBase
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
