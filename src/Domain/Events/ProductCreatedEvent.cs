namespace ProductsAPI.Domain.Events;

public class ProductCreatedEvent : DomainEvent
{
    public int ProductId { get; }
    public string ProductName { get; }

    public ProductCreatedEvent(int productId, string productName)
    {
        ProductId = productId;
        ProductName = productName;
    }
}
