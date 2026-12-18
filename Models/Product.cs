namespace PhoenixRewards.Models;

public class Product
{
    public int Id {get; set;}
    public string? Name {get; set;}
    public decimal Price {get; set;}
    public int QuantityInStock {get; set;}
    public bool IsEligible {get; set;}
}
