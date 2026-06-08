namespace DiagnostikaMStore.Models;

internal sealed class OrderCheckout
{
    public const decimal StandardDeliveryPrice = 0m;
    public const decimal InsuranceRate = 0.01m;

    public string DeliveryAddress { get; init; } = string.Empty;
    public string PaymentMethod { get; init; } = "Наличными при получении";
    public decimal ItemsPrice { get; init; }
    public decimal DeliveryPrice { get; init; } = StandardDeliveryPrice;
    public bool InsuranceEnabled { get; init; }
    public decimal InsurancePrice { get; init; }
    public decimal TotalPrice => ItemsPrice + DeliveryPrice + InsurancePrice;
}
