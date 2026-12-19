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

Console.WriteLine($"Ref: {refCode}");
Console.WriteLine($"Name: {name}");
Console.WriteLine($"ID: {maskedId}");
Console.WriteLine($"Email: {email} ({provider})");
Console.WriteLine($"Age: {age}, Work: {empMonths} months");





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

Console.WriteLine($"Disposable Income: {disposableBefore:F2}");
Console.WriteLine($"Current DTI: {currentDti:F2}%");
Console.WriteLine($"New Installment: {installment:F2}");
Console.WriteLine($"Total Debt After: {totalDebtAfter:F2}");
Console.WriteLine($"Updated DTI: {updatedDti:F2}%");
Console.WriteLine($"Remaining Income: {remainingIncome:F2}");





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

Console.WriteLine("--- Plan Comparison ---");
Console.WriteLine($"Flat -> Installment: {flatInstallment.ToString("F2", inv)}, Interest: {flatInterest.ToString("F2", inv)}, Total: {flatTotal.ToString("F2", inv)}");
Console.WriteLine($"Reducing -> Installment: {installment.ToString("F2", inv)}, Interest: {reducingInterest.ToString("F2", inv)}, Total: {reducingTotal.ToString("F2", inv)}");
Console.WriteLine($"Difference -> Installment: {installmentDiff.ToString("F2", inv)}, Interest: {interestDiff.ToString("F2", inv)}, Total: {totalDiff.ToString("F2", inv)}");
Console.WriteLine($"Lower total cost: {lowerCostPlan}");