namespace PhoenixRewards.Models;

public class PurchaseTransaction
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateTime TransactionDateUtc { get; set; }
    public decimal EligibleAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal RewardDiscountAmount { get; set; }
}
