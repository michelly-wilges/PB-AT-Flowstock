namespace FlowStock_Backend.Models;

public class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public string Type { get; set; }

    public int Quantity { get; set; }

    public DateTime Date { get; set; }

    public string? Reason { get; set; }
}