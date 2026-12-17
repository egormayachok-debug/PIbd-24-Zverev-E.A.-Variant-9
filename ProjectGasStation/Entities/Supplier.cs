using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ProjectGasStation.Entities;

[Table("Suppliers")]
public class Supplier
{
    protected Supplier() { }

    [Key]
    public int Id { get; protected set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; protected set; } = string.Empty;

    [MaxLength(300)]
    public string Address { get; protected set; } = string.Empty;

    public virtual ICollection<FuelSupply> FuelSupplies { get; protected set; } = new List<FuelSupply>();

    public static Supplier CreateEntity(int id, string name, string address)
    {
        return new Supplier
        {
            Id = id,
            Name = name ?? string.Empty,
            Address = address ?? string.Empty
        };
    }
}