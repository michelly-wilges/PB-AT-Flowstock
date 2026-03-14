namespace FlowStock_Backend.Models;

public class Supplier
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string? Cnpj { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public int DeliveryDays { get; set; }
}


