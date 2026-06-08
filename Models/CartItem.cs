namespace DiagnostikaMStore.Models;

internal sealed class CartItem
{
    public Product Product { get; }
    public int Quantity { get; set; }

    public CartItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public int ProductId => Product.Id;
    public string ProductName => Product.Name;
    public decimal Price => Product.Price;
    public int AvailableQuantity => Product.Quantity;
    public decimal LineTotal => Price * Quantity;
}
