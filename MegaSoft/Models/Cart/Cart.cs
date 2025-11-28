using System.ComponentModel.DataAnnotations;

public class Cart
{
    [Key]
    public int CartId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public List<CartItem> Items { get; set; } = new();
}
