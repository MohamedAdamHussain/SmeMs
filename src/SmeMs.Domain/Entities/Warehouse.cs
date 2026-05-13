using SmeMs.Domain.Exceptions;

namespace SmeMs.Domain.Entities;

public class Warehouse : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Location { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Warehouse() { }

    public static Warehouse Create(string name, string? location = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("اسم المستودع مطلوب");

        return new Warehouse { Name = name, Location = location };
    }

    public void Deactivate() => IsActive = false;
}