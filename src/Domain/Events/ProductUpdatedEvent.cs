namespace ProductsAPI.Domain.Events;

public class ProductUpdatedEvent : DomainEvent
{
    public int ProductId { get; }
    public string ProductName { get; }

    public ProductUpdatedEvent(int productId, string productName)
    {
        ProductId = productId;
        ProductName = productName;
    }
}
