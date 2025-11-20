namespace MortgageCalculator.Models;

public class LoanModel
{
    // Loan Terms
    public decimal PurchasePrice { get; set; }
    public decimal DownPayment { get; set; }
    public decimal MarketValue { get; set; }
    public decimal InterestRate { get; set; }
    public int TermsInYears { get; set; }  // 15 or 30 years
    
    // Home Information
    public decimal HOAYearly { get; set; }
    
    // Buyer Information
    public decimal YearlyIncome { get; set; }
}