namespace FlowStock_Backend.Models;

public class User

{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Email { get; set; }

    public string Login { get; set; }

    public string Cpf { get; set; }

    public string Password { get; set; }

    public bool Active { get; set; }

    public int AccessProfileId { get; set; }

    public AccessProfile AccessProfile { get; set; }
}