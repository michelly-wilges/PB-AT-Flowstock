using System;

namespace FlowStock_Backend.Models;

public class Alert
{
    public int Id { get; set; }

    public string Type { get; set; }

    public string Message { get; set; }

    public DateTime Date { get; set; }

    public bool IsRead { get; set; }

    public int ProductId { get; set; }

    public Product Product { get; set; }
}