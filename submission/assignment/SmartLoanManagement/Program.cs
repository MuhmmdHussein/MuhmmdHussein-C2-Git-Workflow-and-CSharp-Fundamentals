using System.Globalization;



// --- Story 2.1: Application Input, Validation & Summary ---

CultureInfo inv = CultureInfo.InvariantCulture;
string fmt = "dd/MM/yyyy";

string appDateInput = (Console.ReadLine() ?? "").Trim();
if (!DateTime.TryParseExact(appDateInput, fmt, inv, DateTimeStyles.None, out DateTime appDate))
{
    Console.WriteLine("Error: Invalid application date format. Expected dd/MM/yyyy.");
    return;
}

string fullNameRaw = (Console.ReadLine() ?? "").Trim();
string nationalId = (Console.ReadLine() ?? "").Trim();
string email = (Console.ReadLine() ?? "").Trim().ToLower();

string birthDateInput = (Console.ReadLine() ?? "").Trim();
if (!DateTime.TryParseExact(birthDateInput, fmt, inv, DateTimeStyles.None, out DateTime birthDate))
{
    Console.WriteLine("Error: Invalid date of birth format. Expected dd/MM/yyyy.");
    return;
}

string empStartInput = (Console.ReadLine() ?? "").Trim();
if (!DateTime.TryParseExact(empStartInput, fmt, inv, DateTimeStyles.None, out DateTime empStart))
{
    Console.WriteLine("Error: Invalid employment start date format. Expected dd/MM/yyyy.");
    return;
}

decimal.TryParse(Console.ReadLine(), NumberStyles.Any, inv, out decimal income);
decimal.TryParse(Console.ReadLine(), NumberStyles.Any, inv, out decimal living);
decimal.TryParse(Console.ReadLine(), NumberStyles.Any, inv, out decimal debt);
decimal.TryParse(Console.ReadLine(), NumberStyles.Any, inv, out decimal amount);
int.TryParse(Console.ReadLine(), NumberStyles.Any, inv, out int months);
decimal.TryParse(Console.ReadLine(), NumberStyles.Any, inv, out decimal rate);

bool validId = nationalId.Length == 14;
if (validId)
{
    foreach (char c in nationalId)
    {
        if (!char.IsDigit(c))
        {
            validId = false;
            break;
        }
    }
}

if (!validId)
{
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;
}

if (birthDate > appDate)
{
    Console.WriteLine("Error: Date of birth cannot be in the future.");
    return;
}

if (empStart > appDate)
{
    Console.WriteLine("Error: Employment start date cannot be in the future.");
    return;
}

if (empStart < birthDate)
{
    Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
    return;
}

if (income <= 0)
{
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    return;
}

if (living < 0)
{
    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    return;
}

if (debt < 0)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}

if (amount <= 0)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}

if (months <= 0)
{
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}

if (rate < 0)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}

string[] nameParts = fullNameRaw.Split(' ', StringSplitOptions.RemoveEmptyEntries);
for (int i = 0; i < nameParts.Length; i++)
{
    string word = nameParts[i].ToLower();
    if (word.Length > 0)
    {
        nameParts[i] = char.ToUpper(word[0]) + word[1..];
    }
}
string name = string.Join(" ", nameParts);

int atIndex = email.IndexOf('@');
string provider = atIndex >= 0 ? email[(atIndex + 1)..] : "";

string last4 = nationalId[^4..];
string maskedId = "**********" + last4;
string refCode = $"LN-{appDate:yyyyMMdd}-{last4}";

int age = appDate.Year - birthDate.Year;
if (appDate.Month < birthDate.Month || (appDate.Month == birthDate.Month && appDate.Day < birthDate.Day))
{
    age--;
}

int empMonths = (appDate.Year - empStart.Year) * 12 + (appDate.Month - empStart.Month);
if (appDate.Day < empStart.Day)
{
    empMonths--;
}
if (empMonths < 0)
{
    empMonths = 0;
}

//Console.WriteLine($"Ref: {refCode}");
//Console.WriteLine($"Name: {name}");
//Console.WriteLine($"ID: {maskedId}");
//Console.WriteLine($"Email: {email} ({provider})");
//Console.WriteLine($"Age: {age}, Work: {empMonths} months");





// --- Story 2.2: Installment & DTI Calculation ---



decimal disposableBefore = income - living - debt;
decimal currentDti = income > 0m ? (debt / income) * 100m : 0m;

decimal monthlyRate = (rate / 100m) / 12m;
decimal installment;
if (rate == 0m)
{
    installment = amount / months;
}
else
{
    double baseFactor = 1.0 + (double)monthlyRate;
    decimal factor = (decimal)Math.Pow(baseFactor, months);
    installment = amount * (monthlyRate * factor) / (factor - 1m);
}
installment = Math.Round(installment, 2, MidpointRounding.AwayFromZero);

decimal totalDebtAfter = debt + installment;
decimal updatedDti = income > 0m ? (totalDebtAfter / income) * 100m : 0m;
decimal remainingIncome = income - living - totalDebtAfter;

//Console.WriteLine($"Disposable Income: {disposableBefore:F2}");
//Console.WriteLine($"Current DTI: {currentDti:F2}%");
//Console.WriteLine($"New Installment: {installment:F2}");
//Console.WriteLine($"Total Debt After: {totalDebtAfter:F2}");
//Console.WriteLine($"Updated DTI: {updatedDti:F2}%");
//Console.WriteLine($"Remaining Income: {remainingIncome:F2}");





// --- Story 2.3: Financing Plans and Comparison ---
decimal annualRate = rate / 100m;
decimal flatMonthlyRate = annualRate / 12m;

decimal flatInterest = Math.Round(amount * annualRate * months / 12m, 2, MidpointRounding.AwayFromZero);
decimal flatTotal = Math.Round(amount + flatInterest, 2, MidpointRounding.AwayFromZero);
decimal flatInstallment = Math.Round(flatTotal / months, 2, MidpointRounding.AwayFromZero);

decimal reducingBalance = amount;
decimal reducingInterest = 0m;
for (int m = 0; m < months; m++)
{
    decimal monthInterest = Math.Round(reducingBalance * flatMonthlyRate, 2, MidpointRounding.AwayFromZero);
    decimal monthPrincipal = installment - monthInterest;
    reducingInterest += monthInterest;
    reducingBalance -= monthPrincipal;
}
reducingInterest = Math.Round(reducingInterest, 2, MidpointRounding.AwayFromZero);
decimal reducingTotal = Math.Round(amount + reducingInterest, 2, MidpointRounding.AwayFromZero);

decimal installmentDiff = Math.Abs(flatInstallment - installment);
decimal interestDiff = Math.Abs(flatInterest - reducingInterest);
decimal totalDiff = Math.Abs(flatTotal - reducingTotal);

string lowerCostPlan = flatTotal < reducingTotal
    ? "Flat interest"
    : reducingTotal < flatTotal
        ? "Reducing balance"
        : "Both cost the same";

//Console.WriteLine("--- Plan Comparison ---");
//Console.WriteLine($"Flat -> Installment: {flatInstallment.ToString("F2", inv)}, Interest: {flatInterest.ToString("F2", inv)}, Total: {flatTotal.ToString("F2", inv)}");
//Console.WriteLine($"Reducing -> Installment: {installment.ToString("F2", inv)}, Interest: {reducingInterest.ToString("F2", inv)}, Total: {reducingTotal.ToString("F2", inv)}");
//Console.WriteLine($"Difference -> Installment: {installmentDiff.ToString("F2", inv)}, Interest: {interestDiff.ToString("F2", inv)}, Total: {totalDiff.ToString("F2", inv)}");
//Console.WriteLine($"Lower total cost: {lowerCostPlan}");




// --- Story 2.4: Eligibility and Risk ---

bool isEligible = true;
string reasons = "";

if (age < 21 || age > 60)
{
    isEligible = false;
    reasons += "- Customer age must be between 21 and 60 years.\n";
}

if (income < 5000m)
{
    isEligible = false;
    reasons += "- Monthly net income must be at least 5,000.00 EGP.\n";
}

if (empMonths < 6)
{
    isEligible = false;
    reasons += "- Employment duration must be at least 6 completed months.\n";
}

if (months < 6 || months > 60)
{
    isEligible = false;
    reasons += "- Financing duration must be between 6 and 60 months.\n";
}

if (amount > 500000m)
{
    isEligible = false;
    reasons += "- Requested financing amount must not exceed 500,000.00 EGP.\n";
}

if (updatedDti > 40m)
{
    isEligible = false;
    reasons += "- Updated debt-to-income ratio must not exceed 40.00%.\n";
}

if (remainingIncome < 2000m)
{
    isEligible = false;
    reasons += "- Remaining monthly income must be at least 2,000.00 EGP.\n";
}

string riskLevel = updatedDti <= 20m ? "Low Risk"
    : updatedDti <= 30m ? "Medium Risk"
    : updatedDti <= 40m ? "High Risk"
    : "Unacceptable Risk";

//Console.WriteLine("--- Eligibility & Risk ---");
//Console.WriteLine($"Decision: {(isEligible ? "Approved" : "Rejected")}");
//Console.WriteLine($"Risk Level: {riskLevel}");
//if (!isEligible)
//{
//    Console.WriteLine("Reasons:");
//    Console.Write(reasons.TrimEnd('\n'));
//    Console.WriteLine();
//}






// --- Story 2.5: Repayment Schedule ---
if (isEligible)
{
    //Console.WriteLine("--- Repayment Schedule ---");
    decimal balance = amount;

    for (int m = 1; m <= months; m++)
    {
        DateTime dueDate = appDate.AddMonths(m);
        decimal interest = Math.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);

        decimal payment = m == months
            ? Math.Round(balance + interest, 2, MidpointRounding.AwayFromZero)
            : installment;

        decimal principal = payment - interest;
        decimal nextBalance = m == months ? 0m : balance - principal;

        string dateText = dueDate.ToString(fmt, inv);
        //Console.WriteLine(
        //    $"{m}. {dateText} | Open: {balance.ToString("F2", inv)} | Pay: {payment.ToString("F2", inv)} | " +
        //    $"Int: {interest.ToString("F2", inv)} | Prin: {principal.ToString("F2", inv)} | Close: {nextBalance.ToString("F2", inv)}"
        //);

        balance = nextBalance;
    }
}


// --- Story 2.6: Final Financing Report ---
DateTime firstPaymentDate = appDate.AddMonths(1);
DateTime finalPaymentDate = appDate.AddMonths(months);

Console.WriteLine("==============================================================================");
Console.WriteLine("               SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
Console.WriteLine("==============================================================================");
Console.WriteLine($"Customer Reference               : {refCode}");
Console.WriteLine($"Application Date                 : {appDate.ToString(fmt, inv)}");
Console.WriteLine("------------------------------------------------------------------------------");

Console.WriteLine("CUSTOMER PROFILE");
Console.WriteLine($"Full Name                        : {name}");
Console.WriteLine($"National ID                      : {maskedId}");
Console.WriteLine($"Email                            : {email}");
Console.WriteLine($"Email Provider                   : {provider}");
Console.WriteLine($"Date of Birth                    : {birthDate.ToString(fmt, inv)}");
Console.WriteLine($"Age                              : {age} years");
Console.WriteLine($"Employment Start Date            : {empStart.ToString(fmt, inv)}");
Console.WriteLine($"Employment Duration              : {empMonths} months");
Console.WriteLine("------------------------------------------------------------------------------");

Console.WriteLine("REQUESTED FINANCING");
Console.WriteLine($"Financing Amount                 : {amount.ToString("N2", inv)} EGP");
Console.WriteLine($"Financing Duration               : {months} months");
Console.WriteLine($"Annual Interest Rate             : {rate.ToString("F2", inv)}%");
Console.WriteLine("------------------------------------------------------------------------------");

Console.WriteLine("FINANCIAL POSITION");
Console.WriteLine($"Monthly Net Income               : {income.ToString("N2", inv)} EGP");
Console.WriteLine($"Monthly Living Expenses          : {living.ToString("N2", inv)} EGP");
Console.WriteLine($"Existing Monthly Debt Payments   : {debt.ToString("N2", inv)} EGP");
Console.WriteLine($"Disposable Income Before Financing : {disposableBefore.ToString("N2", inv)} EGP");
Console.WriteLine($"Current Debt-to-Income Ratio     : {currentDti.ToString("F2", inv)}%");
Console.WriteLine($"Total Monthly Debt After Financing : {totalDebtAfter.ToString("N2", inv)} EGP");
Console.WriteLine($"Updated Debt-to-Income Ratio     : {updatedDti.ToString("F2", inv)}%");
Console.WriteLine($"Remaining Monthly Income         : {remainingIncome.ToString("N2", inv)} EGP");
Console.WriteLine("------------------------------------------------------------------------------");

Console.WriteLine("FINANCING PLANS COMPARISON");
Console.WriteLine("EGP                 Flat Interest      Reducing Balance        Difference");
Console.WriteLine($"Monthly Installment {flatInstallment.ToString("N2", inv),15} {installment.ToString("N2", inv),21} {installmentDiff.ToString("N2", inv),18}");
Console.WriteLine($"Total Interest      {flatInterest.ToString("N2", inv),15} {reducingInterest.ToString("N2", inv),21} {interestDiff.ToString("N2", inv),18}");
Console.WriteLine($"Total Repayment     {flatTotal.ToString("N2", inv),15} {reducingTotal.ToString("N2", inv),21} {totalDiff.ToString("N2", inv),18}");
Console.WriteLine($"Lower Total Cost                 : {lowerCostPlan}");
Console.WriteLine("------------------------------------------------------------------------------");

Console.WriteLine("RISK AND ELIGIBILITY");
Console.WriteLine($"Risk Classification              : {riskLevel}");
Console.WriteLine($"Application Decision             : {(isEligible ? "APPROVED" : "REJECTED")}");

if (isEligible)
{
    Console.WriteLine($"First Payment Date               : {firstPaymentDate.ToString(fmt, inv)}");
    Console.WriteLine($"Final Payment Date               : {finalPaymentDate.ToString(fmt, inv)}");
    Console.WriteLine("------------------------------------------------------------------------------");

    Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
    Console.WriteLine("No.  Due Date     Opening Balance     Payment    Interest   Principal  Closing Balance");

    decimal balance = amount;
    for (int m = 1; m <= months; m++)
    {
        DateTime dueDate = appDate.AddMonths(m);
        decimal interest = Math.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);

        decimal payment = m == months
            ? Math.Round(balance + interest, 2, MidpointRounding.AwayFromZero)
            : installment;

        decimal principal = payment - interest;
        decimal nextBalance = m == months ? 0m : balance - principal;

        string dueText = dueDate.ToString(fmt, inv);
        Console.WriteLine(
            $"{m,3}  {dueText,-10} {balance.ToString("N2", inv),15} {payment.ToString("N2", inv),11} " +
            $"{interest.ToString("N2", inv),11} {principal.ToString("N2", inv),11} {nextBalance.ToString("N2", inv),16}"
        );

        balance = nextBalance;
    }
}
else
{
    Console.WriteLine("Rejection Reasons                :");
    Console.WriteLine(reasons.Trim());
}