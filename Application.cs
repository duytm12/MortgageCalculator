using MortgageCalculator.Helpers;
using MortgageCalculator.Models;
using MortgageCalculator.Services;

namespace MortgageCalculator;

public class Application
{
    public static void Run()
    {
        Console.WriteLine("Welcome to Mortgage Calculator");
        
        // Create LoanModel instance from User Input
        LoanModel loan = new()
        {
            PurchasePrice = InputHelpers.GetInputAsDecimal("What is the house price $?"),
            DownPayment = InputHelpers.GetInputAsDecimal("How much is your down payment $?"),
            MarketValue = InputHelpers.GetInputAsDecimal("How much is the market value for that house? $"),
            InterestRate = InputHelpers.GetInputAsDecimal("What is the interest rate (in %)?") / 100m,
            TermsInYears = InputHelpers.GetLoanTerm("How long is the loan term (15 years or 30 years)?"),
            HOAYearly = InputHelpers.GetInputAsDecimal("How much is the HOA fee per year?"),
            YearlyIncome = InputHelpers.GetInputAsDecimal("What is your family yearly Combined Income (you and your spouse)? $")
        };
        
        // Calculate all mortgage payment components
        MonthlyPayment payment = MortgageService.CalculateMonthlyPayment(loan);
        
        // Display Results
        Console.WriteLine("\n" + new string('=', 44));
        Console.WriteLine("\tMORTGAGE CALCULATION RESULTS");
        Console.WriteLine(new string('=', 44));
        
        Console.WriteLine("\n--- Loan Information ---");
        Console.WriteLine($"Total Loan Amount:\t\t\t${payment.LoanAmount:N2}");
        Console.WriteLine($"\tBase Loan Amount:\t${payment.BaseLoanAmount:N2}");
        Console.WriteLine($"\tLoan Terms:\t\t{loan.TermsInYears} years");
        Console.WriteLine($"\tNumber of Payments:\t{loan.TermsInYears * 12} payments");
        Console.WriteLine($"\tOrigination Fee (1%):\t${payment.OriginationFee:N2}");
        Console.WriteLine($"\tTaxes & Closing Costs:\t${payment.TaxesAndClosingCosts:N2}");
        
        Console.WriteLine("\n--- Monthly Payment ---");
        Console.WriteLine($"Principal & Interest:\t\t${payment.PrincipalAndInterest:N2}");
        Console.WriteLine($"Escrow:\t\t\t\t${payment.Escrow:N2}");
        Console.WriteLine($"\tEscrow Insurance:\t${payment.EscrowInsurance:N2}");
        Console.WriteLine($"\tEscrow Taxes:\t\t${payment.EscrowTaxes:N2}");
        Console.WriteLine($"HOA Monthly:\t\t\t${payment.HOAMonthly:N2}");
        Console.WriteLine($"Loan Insurance (PMI):\t\t${payment.LoanInsurance:N2}");
        Console.WriteLine(new string('-', 44));
        Console.WriteLine($"TOTAL MONTHLY PAYMENT:\t${payment.TotalMonthlyPayment:N2}");
        
        Console.WriteLine("\n--- Equity Information ---");
        Console.WriteLine($"Combined Monthly Income:\t${loan.YearlyIncome / 12m:N2}");
        Console.WriteLine($"Down Payment:\t\t\t${loan.DownPayment:N2}");
        Console.WriteLine($"Equity Percentage:\t\t{payment.EquityPercentage:N2}%");
        Console.WriteLine($"Equity Value:\t\t\t${payment.EquityValue:N2}");
        
        Console.WriteLine("\n--- Approval Status ---");
        Console.WriteLine($"Approved:\t\t\t{(payment.IsApproved ? "YES ✓" : "NO ✗")}");
        
        if (payment.IsApproved)
        {
            Console.WriteLine("\nCongratulations! You are pre-approved for this loan.");
        }
        else
        {
            Console.WriteLine("\nUnfortunately! You are not qualified for this loan.");
            Console.WriteLine("Consider adding more down payment or looking at a more affordable home.");
        }
        
        Console.WriteLine("\n" + new string('=', 44));
    }
}

