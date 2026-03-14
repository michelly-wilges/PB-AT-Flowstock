using FlowStock_Backend.Data;
using FlowStock_Backend.Models;

namespace FlowStock_Backend
{
    public class AuditService
    {
        private readonly ApplicationDbContext _context;

        public AuditService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Log(string action, string entity, string userName, string? details = null)
        {
            _context.AuditLogs.Add(new AuditLog
            {
                Action = action,
                Entity = entity,
                UserName = userName,
                Details = details,
                Date = DateTime.Now
            });
            _context.SaveChanges();
        }
    }
}