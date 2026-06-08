namespace DiagnostikaMStore.Models;

internal sealed class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal ItemsPrice { get; set; }
    public decimal DeliveryPrice { get; set; }
    public bool InsuranceEnabled { get; set; }
    public decimal InsurancePrice { get; set; }
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}
