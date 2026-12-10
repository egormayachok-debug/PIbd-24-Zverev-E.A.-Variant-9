using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectGasStation.Entities
{
    [Table("Fuels")]
    public class Fuel
    {
        protected Fuel() { }

        [Key]
        public int Id { get; protected set; }

        [Required]
        public FuelType FuelType { get; protected set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; protected set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; protected set; }

        [MaxLength(500)]
        public string Description { get; protected set; } = string.Empty;

        public virtual ICollection<FuelSale> FuelSales { get; protected set; } = new List<FuelSale>();
        public virtual ICollection<FuelSupplyItem> FuelSupplyItems { get; protected set; } = new List<FuelSupplyItem>();

        public static Fuel CreateEntity(int id, FuelType fuelType, string name, decimal price, string description)
        {
            return new Fuel
            {
                Id = id,
                FuelType = fuelType,
                Name = name ?? string.Empty,
                Price = price,
                Description = description ?? string.Empty
            };
        }
    }
}