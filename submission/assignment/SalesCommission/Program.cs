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

    // ========== REPORT ==========
    Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
}
else
{


    Console.WriteLine(errorMessage);
}
