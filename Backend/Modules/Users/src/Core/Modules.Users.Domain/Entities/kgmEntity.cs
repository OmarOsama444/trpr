using Modules.Users.Domain.Abstractions;

namespace Modules.Users.Domain.Entities;

public class KgmEntity : Entity
{
    public int Id { get; set; }
    public string Dolphone { get; set; } = string.Empty;
}
