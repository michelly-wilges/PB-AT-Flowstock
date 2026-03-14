namespace FlowStock_Backend.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string Action { get; set; }
        public string Entity { get; set; }
        public string? Details { get; set; }
        public string UserName { get; set; }
        public DateTime Date { get; set; }
    }
}
