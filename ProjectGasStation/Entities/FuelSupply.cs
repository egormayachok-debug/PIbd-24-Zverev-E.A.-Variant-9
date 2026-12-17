using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectGasStation.Entities
{
    [Table("FuelSupplies")]
    public class FuelSupply
    {
        protected FuelSupply() { }

        [Key]
        public int Id { get; protected set; }

        public int SupplierId { get; protected set; }
        public DateTime DateReceipt { get; protected set; }

        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier? Supplier { get; protected set; }

        public virtual ICollection<FuelSupplyItem> FuelSupplyItems { get; protected set; } = new List<FuelSupplyItem>();

        internal void SetSupplyItems(IEnumerable<FuelSupplyItem> items)
        {
            FuelSupplyItems = items?.ToList() ?? new List<FuelSupplyItem>();
        }

        public static FuelSupply CreateOperation(int id, int supplierId, IEnumerable<FuelSupplyItem> items)
        {
            return CreateOperation(id, supplierId, items, DateTime.UtcNow);
        }

        public static FuelSupply CreateOperation(int id, int supplierId, IEnumerable<FuelSupplyItem> items, DateTime dateReceipt)
        {
            return new FuelSupply
            {
                Id = id,
                SupplierId = supplierId,
                DateReceipt = dateReceipt.Kind == DateTimeKind.Utc
                    ? dateReceipt
                    : dateReceipt.ToUniversalTime(),
                FuelSupplyItems = items?.ToList() ?? new List<FuelSupplyItem>()
            };
        }
    }
}