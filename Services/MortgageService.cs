using MortgageCalculator.Models;

namespace MortgageCalculator.Services;

public class MortgageService
{
    public static decimal CalculateTotalLoanAmount(LoanModel loan)
    {
        decimal baseLoanAmount = loan.PurchasePrice - loan.DownPayment;
        decimal originationFee = baseLoanAmount * 0.01m;  // 1% of base loan amount
        decimal taxesAndClosingCosts = 2500m; // fix $2500
        return baseLoanAmount + originationFee + taxesAndClosingCosts;
    }

    public static (decimal percentage, decimal value) CalculateEquity(LoanModel loan)
    {
        decimal totalLoanAmount = CalculateTotalLoanAmount(loan);
        decimal equityAmount = loan.MarketValue + loan.DownPayment - totalLoanAmount;
        decimal equityPercentage = loan.MarketValue > 0 
            ? (equityAmount / loan.MarketValue) * 100m 
            : 0m;
        return (equityPercentage, equityAmount);
    }

    public static decimal CalculatePrincipleAndInterest(LoanModel loan)
    {
        decimal loanAmount = CalculateTotalLoanAmount(loan);
        decimal monthlyInterestRate = loan.InterestRate / 12m;
        int totalPayments = loan.TermsInYears * 12;

        if (monthlyInterestRate == 0) return loanAmount / totalPayments;
        
        decimal factor = (decimal)Math.Pow((double)(1 + monthlyInterestRate), totalPayments);
        decimal principleAndInterest = loanAmount * (monthlyInterestRate * factor) / (factor - 1);
        return principleAndInterest;
    }

    public static (decimal insurance, decimal taxes) CalculateEscrow(LoanModel loan)
    {
        decimal propertyValue = loan.MarketValue > 0 ? loan.MarketValue : loan.PurchasePrice;
        decimal monthlyPropertyTaxes = (propertyValue * 0.0125m) / 12m;  // 1.25% annually
        decimal monthlyHomeInsurance = (loan.PurchasePrice * 0.0075m) / 12m;  // 0.75% annually
        return (monthlyHomeInsurance, monthlyPropertyTaxes);
    }

    public static decimal CalculateHOAMonthly(LoanModel loan)
    {
        return loan.HOAYearly / 12;
    }

    public static decimal CalculatePMImonthly(LoanModel loan)
    {
        (decimal equityPercentage, _) = CalculateEquity(loan);
        if (equityPercentage >= 10m) return 0m;  // No PMI if equity >= 10% of market value
        
        decimal loanAmount = CalculateTotalLoanAmount(loan);
        return (loanAmount * 0.01m) / 12m;  // 1% of initial loan value per year, monthly
    }
    public static bool IsApproved(LoanModel loan, decimal monthlyPayment)
    {
        decimal monthlyIncome = loan.YearlyIncome / 12m;
        return monthlyPayment <= monthlyIncome * 0.25m;
    }
    

    public static MonthlyPayment CalculateMonthlyPayment(LoanModel loan)
    {
        var payment = new MonthlyPayment();
        
        // Calculate loan amount breakdown
        payment.BaseLoanAmount = loan.PurchasePrice - loan.DownPayment;
        payment.OriginationFee = payment.BaseLoanAmount * 0.01m;  // 1% of base loan amount
        payment.TaxesAndClosingCosts = 2500m;  // Fixed $2500
        payment.LoanAmount = payment.BaseLoanAmount + payment.OriginationFee + payment.TaxesAndClosingCosts;
        
        // Calculate equity (both percentage and value)
        (payment.EquityPercentage, payment.EquityValue) = CalculateEquity(loan);
        
        payment.PrincipalAndInterest = CalculatePrincipleAndInterest(loan);
        
        // Calculate escrow (insurance and taxes separately)
        (payment.EscrowInsurance, payment.EscrowTaxes) = CalculateEscrow(loan);
        payment.Escrow = payment.EscrowInsurance + payment.EscrowTaxes;
        
        payment.HOAMonthly = CalculateHOAMonthly(loan);
        payment.LoanInsurance = CalculatePMImonthly(loan);
        payment.IsApproved = IsApproved(loan, payment.TotalMonthlyPayment);
        return payment;
    }
}