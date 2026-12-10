using ProjectGasStation.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("FuelSupplyItems")]
public class FuelSupplyItem
{
    protected FuelSupplyItem() { }

    [Key]
    public int Id { get; protected set; }

    public int FuelSupplyId { get; protected set; }
    public int FuelId { get; protected set; }
    public int Count { get; protected set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PurchasePrice { get; protected set; }

    [ForeignKey(nameof(FuelSupplyId))]
    public virtual FuelSupply? FuelSupply { get; protected set; }

    [ForeignKey(nameof(FuelId))]
    public virtual Fuel? Fuel { get; protected set; }

    internal void SetFuelSupplyId(int fuelSupplyId)
    {
        FuelSupplyId = fuelSupplyId;
    }

    public static FuelSupplyItem CreateElement(int id, int fuelId, int count, decimal purchasePrice)
    {
        return new FuelSupplyItem
        {
            Id = id,
            FuelId = fuelId,
            Count = count,
            PurchasePrice = purchasePrice
        };
    }
}
