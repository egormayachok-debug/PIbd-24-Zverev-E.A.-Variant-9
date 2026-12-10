using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Sellers")]
public class Seller
{
    protected Seller() { }

    [Key]
    public int Id { get; protected set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; protected set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; protected set; } = string.Empty;

    [Required]
    public SellerPost SellerPost { get; protected set; }

    public virtual ICollection<FuelSale> FuelSales { get; protected set; } = new List<FuelSale>();

    public static Seller CreateEntity(int id, string firstName, string lastName, SellerPost sellerPost)
    {
        return new Seller
        {
            Id = id,
            FirstName = firstName ?? string.Empty,
            LastName = lastName ?? string.Empty,
            SellerPost = sellerPost
        };
    }
}