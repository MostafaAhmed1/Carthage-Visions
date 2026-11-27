using ECommerceApp.Domain.Enums;

namespace ECommerceApp.Domain.Entities;

public class Discount : EntityBase
{
    public string Code { get; set; }              // ãËÇá: "NEWUSER10"

    public decimal Value { get; set; }            // ŞíãÉ ÇáÎÕã (äÓÈÉ Ãæ ãÈáÛ ËÇÈÊ)
    public DiscountType Type { get; set; }        // Enum: Percentage Ãæ FixedAmount

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int? MaxUsageCount { get; set; }       // ÚÏÏ ãÑÇÊ ÇáÇÓÊÎÏÇã ÇáãÓãæÍ Èå (ÇÎÊíÇÑí)
    public int UsedCount { get; set; } = 0;

    public decimal? MinimumOrderAmount { get; set; } // ÇáÍÏ ÇáÃÏäì ááØáÈ ÚáÔÇä ÇáÎÕã íÊØÈŞ

    public bool IsActive { get; set; } = true;

    public List<Order> Orders { get; set; }
}
