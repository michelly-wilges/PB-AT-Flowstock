using System.Collections.Generic;

namespace FlowStock_Backend.Models;

public class AccessProfile

{
    public int Id { get; set; }

    public string ProfileName { get; set; }

    public ICollection<User> Users { get; set; }
}