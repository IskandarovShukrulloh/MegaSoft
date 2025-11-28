using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CartItem
{
    [Key]
    public int CartItemId { get; set; }

    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public bool IsCustomPc { get; set; } = false;

    [ForeignKey("Cart")]
    public int CartId { get; set; }
    public Cart? Cart { get; set; }
}
