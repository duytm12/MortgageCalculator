namespace MortgageCalculator.Models;
public class MonthlyPayment
{
    // Loan Information
    public decimal LoanAmount { get; set; }
    public decimal BaseLoanAmount { get; set; }  // Purchase Price - Down Payment
    public decimal OriginationFee { get; set; }   // 1% of base loan amount
    public decimal TaxesAndClosingCosts { get; set; }  // $2500
    
    // Payment Components
    public decimal PrincipalAndInterest { get; set; }
    public decimal EscrowInsurance { get; set; }
    public decimal EscrowTaxes { get; set; }
    public decimal Escrow { get; set; }
    public decimal HOAMonthly { get; set; }
    public decimal LoanInsurance { get; set; }  // PMI
    
    // Total Payment
    public decimal TotalMonthlyPayment => PrincipalAndInterest + Escrow + HOAMonthly + LoanInsurance;
    
    // Equity Information
    public decimal EquityPercentage { get; set; }
    public decimal EquityValue { get; set; }
    
    // Approval Status
    public bool IsApproved { get; set; }
}
