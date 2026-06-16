using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

[Table("customers")]
public class Customer
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("customer_id")]
    [MaxLength(50)]
    public string CustomerId { get; set; } = null!;

    [Required]
    [Column("password")]
    [MaxLength(255)]
    public string Password { get; set; } = null!;

    [Required]
    [Column("customer_name")]
    [MaxLength(100)]
    public string CustomerName { get; set; } = null!;

    [Required]
    [Column("account_number")]
    [MaxLength(20)]
    public string AccountNumber { get; set; } = null!;

    [Required]
    [Column("balance")]
    public decimal Balance { get; set; }
}
