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

    // ========== REPORT ==========
    Console.WriteLine(employeeName);
    Console.WriteLine(netSales);
}
else
{
    Console.WriteLine(errorMessage);
}
