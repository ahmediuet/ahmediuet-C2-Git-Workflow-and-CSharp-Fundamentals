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

    decimal targetAchievement = (netSales / monthlyTarget) * 100m;

    decimal commissionRate = 0m;

    if (targetAchievement < 50m)
    {
        commissionRate = 0m;
    }
    else if (targetAchievement < 100m)
    {
        commissionRate = 0.02m;
    }
    else if (targetAchievement < 150m)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }

    decimal commission = netSales * commissionRate;
    decimal commission = netSales * commissionRate;

    decimal returnRate = 0m;

    if (grossSales > 0m)
    {
        returnRate = (returnedProducts / grossSales) * 100m;
    }

    if (returnRate > 10m)
    {
        commission = commission * 0.5m;
    }

    decimal bonus = 0m;

    if (targetAchievement >= 150m && returnRate <= 5m)
    {
        bonus = 2000m;
    }

    decimal finalCompensation = basicSalary + commission + bonus;
    Console.WriteLine("SALES COMMISSION REPORT");
    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Basic Salary: {basicSalary:F2} EGP");
    Console.WriteLine($"Gross Sales: {grossSales:F2} EGP");
    Console.WriteLine($"Returned Products: {returnedProducts:F2} EGP");
    Console.WriteLine($"Net Sales: {netSales:F2} EGP");
    Console.WriteLine($"Monthly Target: {monthlyTarget:F2} EGP");
    Console.WriteLine($"Target Achievement: {targetAchievement:F2}%");
    Console.WriteLine($"Return Rate: {returnRate:F2}%");
    Console.WriteLine($"Commission Rate: {commissionRate * 100m:F2}%");
    Console.WriteLine($"Commission: {commission:F2} EGP");
    Console.WriteLine($"Performance Bonus: {bonus:F2} EGP");
    Console.WriteLine($"Final Compensation: {finalCompensation:F2} EGP");
    Console.WriteLine("===== DEBUG OUTPUT =====");
    Console.WriteLine($"employeeName: {employeeName}");
    Console.WriteLine($"basicSalary: {basicSalary}");
    Console.WriteLine($"grossSales: {grossSales}");
    Console.WriteLine($"returnedProducts: {returnedProducts}");
    Console.WriteLine($"monthlyTarget: {monthlyTarget}");
    Console.WriteLine($"isValid: {isValid}");
    Console.WriteLine($"errorMessage: {errorMessage}");
    Console.WriteLine($"netSales: {netSales}");
    Console.WriteLine($"targetAchievement: {targetAchievement}");
    Console.WriteLine($"commissionRate: {commissionRate}");
    Console.WriteLine($"commission: {commission}");
    Console.WriteLine($"returnRate: {returnRate}");
    Console.WriteLine($"bonus: {bonus}");
    Console.WriteLine($"finalCompensation: {finalCompensation}");
    Console.WriteLine($"performanceStatus: {performanceStatus}");
}
else
{
    Console.WriteLine(errorMessage);
}