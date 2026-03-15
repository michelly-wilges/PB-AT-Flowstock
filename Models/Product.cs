namespace FlowStock_Backend.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string? Barcode { get; set; }

    public string? Description { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public int MinimumStock { get; set; }

    public int? SupplierId { get; set; }

    public Supplier? Supplier { get; set; }
}

/*O Fornecedor representa as empresas que fornecem produtos para o sistema de inventário.
O estoque varia ao longo do tempo.
Devemos registrar entrada de ações saída de ações*/
   
