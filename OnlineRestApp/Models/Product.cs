using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineRestApp.Models
{
    public class Product
    {
        [Key]
        [Required]
        [Column]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Product ID must be a positive integer.")]
        public int ProductId { get; set; }
        [MaxLength(30, ErrorMessage = "Product name cannot exceed 30 characters.")]
        [Required]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Product name can only contain letters, numbers, and spaces.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Product name must be between 3 and 30 characters.")]
        public string ProductName { get; set; } = "";
        [MaxLength(100, ErrorMessage = "Description cannot exceed 100 characters.")]
        [Required]
        [Column]
        public string Quantity { get; set; } = "";
        [Required]
        [Column]
        public decimal Price { get; set; }
    }
}
