using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

[Table("transactions")]
public class Transaction
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("sender_customer_id")]
    public int SenderCustomerId { get; set; }

    [Required]
    [Column("beneficiary_id")]
    public int BeneficiaryId { get; set; }

    [Required]
    [Column("amount")]
    public decimal Amount { get; set; }

    [Column("transaction_date")]
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

    [Required]
    [Column("status")]
    [MaxLength(20)]
    public string Status { get; set; } = null!;

    [ForeignKey("SenderCustomerId")]
    public Customer? SenderCustomer { get; set; }

    [ForeignKey("BeneficiaryId")]
    public Beneficiary? Beneficiary { get; set; }
}
