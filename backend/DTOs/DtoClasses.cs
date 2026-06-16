namespace backend.DTOs;

public class LoginRequest
{
    public string CustomerId { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public class LoginResponse
{
    public string Token { get; set; } = null!;
    public string CustomerName { get; set; } = null!;
    public string AccountNumber { get; set; } = null!;
    public decimal Balance { get; set; }
}

public class AddBeneficiaryRequest
{
    public string Name { get; set; } = null!;
    public string AccountNumber { get; set; } = null!;
    public string BankName { get; set; } = null!;
    public string IfscCode { get; set; } = null!;
}

public class TransferRequest
{
    public int BeneficiaryId { get; set; }
    public decimal Amount { get; set; }
}

public class TransactionDto
{
    public int Id { get; set; }
    public string BeneficiaryName { get; set; } = null!;
    public string BeneficiaryAccountNumber { get; set; } = null!;
    public string BeneficiaryBankName { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string Status { get; set; } = null!;
}
