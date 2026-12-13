string employeeName = "Mona Adel";
decimal basicsalary = 8000m;
decimal grossSalse = 210000m;
decimal returnedProudects = 6000m;
decimal monthlyTarget = 120000m;
decimal netsales = grossSalse - returnedProudects;
Console.WriteLine($"Employee Name: {employeeName}");
Console.WriteLine($"NetSales: {netsales:N2}");