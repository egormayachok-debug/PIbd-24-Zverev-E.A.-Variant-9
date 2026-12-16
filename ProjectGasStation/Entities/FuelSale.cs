using ProjectGasStation.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("FuelSales")]
public class FuelSale
{
    protected FuelSale() { }

    [Key]
    public int Id { get; protected set; }

    public int FuelId { get; protected set; }
    public int SellerId { get; protected set; }
    public DateTime SaleDate { get; protected set; }
    public int Count { get; protected set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalSum { get; protected set; }

    [ForeignKey(nameof(FuelId))]
    public virtual Fuel? Fuel { get; protected set; }

    [ForeignKey(nameof(SellerId))]
    public virtual Seller? Seller { get; protected set; }

    public static FuelSale CreateOperation(int id, int fuelId, int sellerId, int count, decimal totalSum)
    {
        return CreateOperation(id, fuelId, sellerId, count, totalSum, DateTime.UtcNow);
    }

    public static FuelSale CreateOperation(int id, int fuelId, int sellerId, int count, decimal totalSum, DateTime saleDate)
    {
        return new FuelSale
        {
            Id = id,
            FuelId = fuelId,
            SellerId = sellerId,
            SaleDate = saleDate.Kind == DateTimeKind.Utc
                ? saleDate
                : saleDate.ToUniversalTime(),
            Count = count,
            TotalSum = totalSum
        };
    }
}