// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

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


    // ========== REPORT ==========
    Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
}
else
{


    Console.WriteLine(errorMessage);
}
