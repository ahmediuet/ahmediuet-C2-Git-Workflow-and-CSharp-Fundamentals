string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Returns cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Returns cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Monthly target must be greater than zero.";
}

if (isValid)
{
    decimal netSales = grossSales - returnedProducts;


    Console.WriteLine($"Net Sales: {netSales}");
    decimal targetAchievement = (netSales / monthlyTarget) * 100m;
}
else
{
    Console.WriteLine(errorMessage);
}