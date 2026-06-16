using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

[Table("beneficiaries")]
public class Beneficiary
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("customer_id")]
    public int CustomerId { get; set; }

    [Required]
    [Column("name")]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Required]
    [Column("account_number")]
    [MaxLength(20)]
    public string AccountNumber { get; set; } = null!;

    [Required]
    [Column("bank_name")]
    [MaxLength(100)]
    public string BankName { get; set; } = null!;

    [Required]
    [Column("ifsc_code")]
    [MaxLength(20)]
    public string IfscCode { get; set; } = null!;

    [ForeignKey("CustomerId")]
    public Customer? Customer { get; set; }
}
