# Mortgage Calculator

A console application that calculates mortgage payments, equity, and loan approval status for fixed-rate loans.

## Features

- Calculate loan payments for fixed-rate loans (15 or 30 years)
- Calculate total loan amount including origination fee (1%) and closing costs ($2,500)
- Display equity percentage and value based on market value, purchase price, and down payment
- Calculate PMI (Private Mortgage Insurance) when equity < 10% of market value
- Calculate monthly escrow (insurance + property taxes)
- Calculate HOA fees (yearly fee divided by 12)
- Determine loan approval based on monthly payment vs. income ratio

## Project Structure

```
MortgageCalculator/
├── Program.cs                 # Application entry point - calls Application.Run()
├── Application.cs             # Main application logic - handles user input/output and orchestrates calculations
├── Models/
│   ├── LoanModel.cs           # Input data model - contains loan terms, home info, and buyer income
│   └── MonthlyPayment.cs      # Output data model - contains calculated payment breakdown and results
├── Services/
│   └── MortgageService.cs     # Business logic layer - all mortgage calculation methods
├── Helpers/
│   ├── InputHelpers.cs        # User input validation and collection methods
│   └── OutputHelpers.cs      # Console output formatting helpers (menu display, etc.)
└── README.md                  # Project documentation
```

### File Descriptions

- **Program.cs**: Entry point of the console application. Minimal code that calls `Application.Run()`.

- **Application.cs**: Main application controller. Handles:
  - Collecting user input via `InputHelpers`
  - Creating `LoanModel` from user input
  - Calling `MortgageService.CalculateMonthlyPayment()` to perform calculations
  - Displaying formatted results to the console

- **Models/LoanModel.cs**: Input data structure containing:
  - Loan terms (purchase price, down payment, market value, interest rate, term)
  - Home information (yearly HOA)
  - Buyer information (yearly income)

- **Models/MonthlyPayment.cs**: Output data structure containing:
  - Loan amount breakdown (base, origination fee, closing costs)
  - Payment components (principal & interest, escrow, HOA, PMI)
  - Equity information (percentage and value)
  - Approval status

- **Services/MortgageService.cs**: Business logic layer containing all calculation methods:
  - Loan amount calculations
  - Equity calculations
  - Principal and interest calculations
  - Escrow calculations (insurance and taxes)
  - PMI calculations
  - Loan approval logic

- **Helpers/InputHelpers.cs**: Static utility methods for:
  - Validating and collecting user input (decimal, int, string, boolean)
  - Loan term validation (15 or 30 years)
  - Input confirmation prompts

- **Helpers/OutputHelpers.cs**: Static utility methods for:
  - Console output formatting
  - Menu display 

## Requirements

1. **Loan Terms**: Fixed-rate loans for 15 or 30 years
2. **Loan Amount Calculation**:
   - Base Loan Amount = Purchase Price - Down Payment
   - Origination Fee = 1% of base loan amount
   - Taxes & Closing Costs = $2,500 (fixed)
   - Total Loan Amount = Base + Origination Fee + Closing Costs

3. **Equity Calculation**:
   - Equity Amount = Market Value + Down Payment - Total Loan Amount
   - Equity Percentage = (Equity Amount / Market Value) × 100%

4. **Loan Insurance (PMI)**:
   - Required when equity < 10% of market value
   - Calculation: 1% of total loan amount per year, divided by 12 for monthly payment

5. **HOA Fees**: Yearly HOA fee divided by 12 for monthly payment

6. **Escrow**:
   - Home Insurance: 0.75% of purchase price annually, divided by 12 for monthly
   - Property Taxes: 1.25% of market value annually, divided by 12 for monthly

7. **Loan Approval**:
   - Deny when monthly payment >= 25% of monthly income
   - Monthly income = Yearly income / 12

## Models

### LoanModel
Input data structure containing:
- **Loan Terms**: PurchasePrice, DownPayment, MarketValue, InterestRate, TermsInYears (15 or 30)
- **Home Information**: HOAYearly
- **Buyer Information**: YearlyIncome

### MonthlyPayment
Output data structure containing:
- **Loan Information**: LoanAmount, BaseLoanAmount, OriginationFee, TaxesAndClosingCosts
- **Payment Components**: PrincipalAndInterest, EscrowInsurance, EscrowTaxes, Escrow, HOAMonthly, LoanInsurance (PMI)
- **Total Payment**: TotalMonthlyPayment (calculated property)
- **Equity Information**: EquityPercentage, EquityValue
- **Approval Status**: IsApproved

## Services

### MortgageService

Main calculation methods:

1. **CalculateTotalLoanAmount(LoanModel loan)**
   - Returns total loan amount including fees

2. **CalculateEquity(LoanModel loan)**
   - Returns tuple: (equityPercentage, equityValue)
   - Based on market value, down payment, and total loan amount

3. **CalculatePrincipleAndInterest(LoanModel loan)**
   - Uses mortgage payment formula:
   - `M = P × [r(1+r)^n] / [(1+r)^n - 1]`
   - Where:
     - P = Loan Amount
     - r = Monthly interest rate (annual rate / 12)
     - n = Total number of payments (years × 12)

4. **CalculateEscrow(LoanModel loan)**
   - Returns tuple: (insurance, taxes)
   - Insurance: 0.75% of purchase price annually
   - Taxes: 1.25% of market value annually

5. **CalculateHOAMonthly(LoanModel loan)**
   - Returns yearly HOA fee divided by 12

6. **CalculatePMImonthly(LoanModel loan)**
   - Returns 0 if equity >= 10% of market value
   - Otherwise: 1% of total loan amount per year, divided by 12

7. **IsApproved(LoanModel loan, decimal monthlyPayment)**
   - Returns true if monthly payment < 25% of monthly income
   - Monthly income = Yearly income / 12

8. **CalculateMonthlyPayment(LoanModel loan)**
   - Main orchestrator method
   - Calculates all components and returns MonthlyPayment object

## Usage

Run the application and provide the following inputs:
1. House purchase price
2. Down payment amount
3. Market value of the house
4. Interest rate (as percentage)
5. Loan term (15 or 30 years)
6. Yearly HOA fee
7. Yearly combined family income

The application will display:
- Loan amount breakdown
- Monthly payment breakdown (Principal & Interest, Escrow, HOA, PMI)
- Equity information
- Loan approval status
