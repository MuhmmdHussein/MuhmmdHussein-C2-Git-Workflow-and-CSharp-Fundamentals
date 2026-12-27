// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary <= 0m)
{
    isValid = false;
    errorMessage = "Basic salary must be greater than zero.";
}
else if (grossSales < 0m)
{
    isValid = false;
    errorMessage = "Gross sales cannot be negative.";
}
else if (returnedProducts < 0m)
{
    isValid = false;
    errorMessage = "Returned products cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Returned products cannot exceed gross sales.";
}



else if (monthlyTarget <= 0m)
{
    isValid = false;
    errorMessage = "Monthly target must be greater than zero.";
}



if (isValid)
{






 // ========== CALCULATIONS ==========



    decimal netSales = grossSales - returnedProducts;

    decimal targetAchievement = (netSales / monthlyTarget) * 100m;


    decimal commissionRate = 0m;
    if (targetAchievement >= 150m)
    {
        commissionRate = 0.15m;
    }
    else if (targetAchievement >= 120m)
    {
        commissionRate = 0.10m;
    }
    else if (targetAchievement >= 100m)
    {
        commissionRate = 0.05m;
    }

    decimal originalCommission = netSales * commissionRate;

    decimal returnRate = grossSales == 0m ? 0m : (returnedProducts / grossSales) * 100m;
    decimal returnPenalty = returnRate > 10m ? originalCommission * 0.50m : 0m;
    decimal finalCommission = originalCommission - returnPenalty;

    decimal performanceBonus = targetAchievement >= 150m ? basicSalary * 0.10m
        : targetAchievement >= 120m ? basicSalary * 0.05m
        : 0m;

    decimal finalMonthlyCompensation = basicSalary + finalCommission + performanceBonus;


    // ========== REPORT ==========

    Console.WriteLine("===== MONTHLY SALES COMPENSATION REPORT =====");


    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Basic Salary: {basicSalary}");
    Console.WriteLine($"Gross Sales: {grossSales}");
    Console.WriteLine($"Returned Products: {returnedProducts}");
    Console.WriteLine($"Net Sales: {netSales}");
    Console.WriteLine($"Monthly Target: {monthlyTarget}");
    Console.WriteLine($"Target Achievement: {targetAchievement:F2}%");
    Console.WriteLine($"Return Rate: {returnRate:F2}%");
    Console.WriteLine($"Commission Rate: {commissionRate * 100m:F2}%");
    Console.WriteLine($"Original Commission: {originalCommission:F2}");
    Console.WriteLine($"Deduction: {returnPenalty:F2}");
    Console.WriteLine($"Final Commission: {finalCommission:F2}");
    Console.WriteLine($"Performance Bonus: {performanceBonus:F2}");
    Console.WriteLine($"Final Monthly Compensation: {finalMonthlyCompensation:F2}");
    string performanceStatus = targetAchievement >= 150m ? "Excellent"
        : targetAchievement >= 120m ? "Very Good"
        : targetAchievement >= 100m ? "Good"
        : "Needs Improvement";
    Console.WriteLine($"Performance Status: {performanceStatus}");
}
else
{
    Console.WriteLine(errorMessage);
}
