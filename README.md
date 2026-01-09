# Mortgage Calculator

A console application that calculates mortgage payments, equity, and loan approval status for fixed-rate loans.

## Features

- Calculate loan payments for fixed-rate loans (15 or 30 years)
- Calculate total loan amount including origination fee (1%) and closing costs ($2,500)
- Display equity percentage and value
- Calculate PMI when equity < 10% of market value
- Calculate monthly escrow (insurance + property taxes) and HOA fees
- Determine loan approval based on payment-to-income ratio

## Project Structure

```
MortgageCalculator/
├── Program.cs                 # Application entry point
├── Application.cs             # Main application logic
├── Models/
│   ├── LoanModel.cs           # Input data model
│   └── MonthlyPayment.cs      # Output data model
├── Services/
│   └── MortgageService. cs     # Mortgage calculation logic
└── Helpers/
    ├── InputHelpers.cs        # Input validation
    └── OutputHelpers.cs       # Output formatting
```

## Calculation Details

**Loan Amount:**
- Base Loan = Purchase Price - Down Payment
- Origination Fee = 1% of base loan
- Total Loan = Base + Origination Fee + $2,500 closing costs

**Equity:**
- Equity = Market Value + Down Payment - Total Loan
- Equity % = (Equity / Market Value) × 100

**PMI:** 1% of loan amount annually (if equity < 10%)

**Escrow:**
- Insurance: 0.75% of purchase price annually
- Property Taxes:  1.25% of market value annually

**Loan Approval:** Denied if monthly payment ≥ 25% of monthly income

## Usage

Run the application and provide: 
1. Purchase price
2. Down payment
3. Market value
4. Interest rate
5. Loan term (15 or 30 years)
6. Yearly HOA fee
7. Yearly income

The app displays payment breakdown, equity info, and approval status. 
