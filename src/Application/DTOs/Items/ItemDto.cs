namespace ProductsAPI.Application.DTOs.Items;

public class ItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
}
