using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using backend.Data;
using backend.Models;
using backend.DTOs;

namespace backend.Controllers;

[ApiController]
[Authorize]
public class AccountController : ControllerBase
{
    private readonly BankingDbContext _context;

    public AccountController(BankingDbContext context)
    {
        _context = context;
    }

    [HttpGet("accounts")]
    public async Task<IActionResult> GetAccountDetails()
    {
        try
        {
            var userId = GetCurrentUserId();
            var customer = await _context.Customers.FindAsync(userId);
            if (customer == null)
            {
                return NotFound(new { message = "Account details not found." });
            }

            return Ok(new
            {
                customerName = customer.CustomerName,
                accountNumber = customer.AccountNumber,
                balance = customer.Balance
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("beneficiary/add")]
    public async Task<IActionResult> AddBeneficiary([FromBody] AddBeneficiaryRequest request)
    {
        if (request == null) return BadRequest(new { message = "Invalid request." });

        // 1. Validate name
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length < 3)
        {
            return BadRequest(new { message = "Beneficiary name is required and must be at least 3 characters." });
        }

        // 2. Validate account number
        var cleanAccountNumber = request.AccountNumber.Trim();
        if (string.IsNullOrWhiteSpace(cleanAccountNumber) || !System.Text.RegularExpressions.Regex.IsMatch(cleanAccountNumber, @"^[0-9]{9,18}$"))
        {
            return BadRequest(new { message = "Account number is required and must be a numeric value of 9 to 18 digits." });
        }

        // 3. Validate bank name
        if (string.IsNullOrWhiteSpace(request.BankName) || request.BankName.Trim().Length < 3)
        {
            return BadRequest(new { message = "Bank name is required and must be at least 3 characters." });
        }

        // 4. Validate IFSC code
        var cleanIfsc = request.IfscCode.Trim();
        if (!System.Text.RegularExpressions.Regex.IsMatch(cleanIfsc, @"^[A-Za-z]{4}0[A-Za-z0-9]{6}$"))
        {
            return BadRequest(new { message = "Invalid IFSC code format. It must be exactly 11 characters (e.g., HDFC0001234)." });
        }

        // 5. Cross-check name match for intra-bank accounts
        var matchingCustomer = await _context.Customers
            .FirstOrDefaultAsync(c => c.AccountNumber == cleanAccountNumber);
        if (matchingCustomer != null)
        {
            if (!string.Equals(matchingCustomer.CustomerName.Trim(), request.Name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Beneficiary name does not match the account holder name on file." });
            }
        }

        try
        {
            var userId = GetCurrentUserId();

            // Check duplicate beneficiary for this customer
            var exists = await _context.Beneficiaries.AnyAsync(b =>
                b.CustomerId == userId && b.AccountNumber == cleanAccountNumber);

            if (exists)
            {
                return BadRequest(new { message = "Beneficiary with this account number is already registered." });
            }

            var beneficiary = new Beneficiary
            {
                CustomerId = userId,
                Name = request.Name.Trim(),
                AccountNumber = cleanAccountNumber,
                BankName = request.BankName.Trim(),
                IfscCode = cleanIfsc.ToUpper()
            };

            _context.Beneficiaries.Add(beneficiary);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Beneficiary added successfully." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("beneficiary/list")]
    public async Task<IActionResult> ListBeneficiaries()
    {
        try
        {
            var userId = GetCurrentUserId();
            var beneficiaries = await _context.Beneficiaries
                .Where(b => b.CustomerId == userId)
                .Select(b => new
                {
                    id = b.Id,
                    name = b.Name,
                    accountNumber = b.AccountNumber,
                    bankName = b.BankName,
                    ifscCode = b.IfscCode
                })
                .ToListAsync();

            return Ok(beneficiaries);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> TransferFunds([FromBody] TransferRequest request)
    {
        if (request == null) return BadRequest(new { message = "Invalid transfer request." });
        if (request.Amount <= 0) return BadRequest(new { message = "Transfer amount must be greater than zero." });

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var userId = GetCurrentUserId();
            
            // Get sender details
            var sender = await _context.Customers.FindAsync(userId);
            if (sender == null)
            {
                return NotFound(new { message = "Sender account not found." });
            }

            // Validate balance
            if (sender.Balance < request.Amount)
            {
                return BadRequest(new { message = "Insufficient account balance." });
            }

            // Validate beneficiary
            var beneficiary = await _context.Beneficiaries.FirstOrDefaultAsync(b =>
                b.Id == request.BeneficiaryId && b.CustomerId == userId);

            if (beneficiary == null)
            {
                return NotFound(new { message = "Selected beneficiary not found or does not belong to this account." });
            }

            // Deduct from sender
            sender.Balance -= request.Amount;

            // Credit recipient customer if their account number is in our system (intra-bank simulation)
            var recipient = await _context.Customers.FirstOrDefaultAsync(c => c.AccountNumber == beneficiary.AccountNumber);
            if (recipient != null)
            {
                recipient.Balance += request.Amount;
            }

            // Log transaction
            var dbTransaction = new Transaction
            {
                SenderCustomerId = userId,
                BeneficiaryId = beneficiary.Id,
                Amount = request.Amount,
                TransactionDate = DateTime.UtcNow,
                Status = "SUCCESS"
            };

            _context.Transactions.Add(dbTransaction);
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Transfer completed successfully.",
                newBalance = sender.Balance
            });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return BadRequest(new { message = "Transfer failed: " + ex.Message });
        }
    }

    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactions()
    {
        try
        {
            var userId = GetCurrentUserId();
            var customer = await _context.Customers.FindAsync(userId);
            if (customer == null)
            {
                return NotFound(new { message = "User not found." });
            }

            var list = await _context.Transactions
                .Include(t => t.Beneficiary)
                .Include(t => t.SenderCustomer)
                .Where(t => t.SenderCustomerId == userId || t.Beneficiary!.AccountNumber == customer.AccountNumber)
                .OrderByDescending(t => t.TransactionDate)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    BeneficiaryName = t.SenderCustomerId == userId ? t.Beneficiary!.Name : t.SenderCustomer!.CustomerName,
                    BeneficiaryAccountNumber = t.SenderCustomerId == userId ? t.Beneficiary!.AccountNumber : t.SenderCustomer!.AccountNumber,
                    BeneficiaryBankName = t.SenderCustomerId == userId ? t.Beneficiary.BankName : "Apex Digital Bank",
                    Amount = t.Amount,
                    TransactionDate = t.TransactionDate,
                    Status = t.SenderCustomerId == userId ? "DEBIT" : "CREDIT"
                })
                .ToListAsync();

            return Ok(list);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private int GetCurrentUserId()
    {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(idClaim, out var id))
        {
            return id;
        }
        throw new UnauthorizedAccessException("User is not authenticated.");
    }
}
