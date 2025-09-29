using Lecture_012;

/*
Employee[] emps = new Employee[]
{
    new Employee 
    {
        EmployeeId = 1,
        EmployeeName = "Mustafa A.",
        EmployeeGender = "Male",
        EmployeeTotalSales = 60000m
    },

    new Employee 
    {
        EmployeeId = 2,
        EmployeeName = "Gamal S.",
        EmployeeGender = "Male",
        EmployeeTotalSales = 66000m
    },

    new Employee 
    {
        EmployeeId = 3,
        EmployeeName = "Yassmen H.",
        EmployeeGender = "Female",
        EmployeeTotalSales = 55000m
    },

    new Employee 
    {
        EmployeeId = 4,
        EmployeeName = "Naira H.",
        EmployeeGender = "Female",
        EmployeeTotalSales = 70000m
    },

    new Employee 
    {
        EmployeeId = 5,
        EmployeeName = "Amr A.",
        EmployeeGender = "Male",
        EmployeeTotalSales = 40000m
    },

    new Employee 
    {
        EmployeeId = 6,
        EmployeeName = "Basmala H.",
        EmployeeGender = "Female",
        EmployeeTotalSales = 29000m
    },
};
*/

// Scenario before delegate

/*
Report report = new();

System.Console.WriteLine("\n\n");
report.ProcessEmployeesWithSales30000Minus(emps);
report.ProcessEmployeesWithSalesBetween30000And59999(emps);
report.ProcessEmployeesWithSales60000Plus(emps);
*/

// Scenario after delegate (version #1)

/*
Report report = new();

report.ProcessEmployees(emps,"Employees with sales $60,000+", IsGreaterThanOrEqual60000);
report.ProcessEmployees(emps,"Employees with sales between $30,000 and $59,999", IsGreaterThan30000AndLessThan60000);
report.ProcessEmployees(emps,"Employees with sales $30,000-", IsLessThan30000);

bool IsGreaterThanOrEqual60000(Employee e) => e.EmployeeTotalSales >= 60000m; 
bool IsGreaterThan30000AndLessThan60000(Employee e) => e.EmployeeTotalSales >= 30000m && e.EmployeeTotalSales < 60000m; 
bool IsLessThan30000(Employee e) => e.EmployeeTotalSales < 30000m; 
*/

// Scenario after delegate (version #2)

/*
Report report = new();

report.ProcessEmployees(emps,"Employees with sales $60,000+", delegate (Employee e) {return e.EmployeeTotalSales >= 60000m; } );
report.ProcessEmployees(emps,"Employees with sales between $30,000 and $59,999", delegate (Employee e) {return e.EmployeeTotalSales >= 30000m && e.EmployeeTotalSales < 60000m; });
report.ProcessEmployees(emps,"Employees with sales $30,000-", delegate (Employee e) {return e.EmployeeTotalSales < 30000m; });
*/

// Scenario after delegate (version #3)

/*
Report report = new();

report.ProcessEmployees(emps,"Employees with sales $60,000+", e => e.EmployeeTotalSales >= 60000m );
report.ProcessEmployees(emps,"Employees with sales between $30,000 and $59,999",  e => e.EmployeeTotalSales >= 30000m && e.EmployeeTotalSales < 60000m);
report.ProcessEmployees(emps,"Employees with sales $30,000-", e => e.EmployeeTotalSales < 30000m);
*/

// Multi-casting delegate

/*
RectangleHelper rect = new();

RectDelegate rectDelegate = rect.GetArea;
rectDelegate += rect.GetPerimeter;

rectDelegate(4,5);

rectDelegate -= rect.GetPerimeter;

rectDelegate(4,5);
*/

// Event handling 

/*
Stock stock = new("Amazon");

stock.StockPrice = 100m;
stock.OnPriceChanged += StockPriceChangeHandling;

stock.ChangeStockPriceBy(0.05m);

stock.StockPrice = 100m;
stock.ChangeStockPriceBy(-0.05m);

stock.StockPrice = 100m;
stock.ChangeStockPriceBy(0.00m);


static void StockPriceChangeHandling(Stock stock, decimal oldPrice)
{
    if (stock.StockPrice > oldPrice)
    {
        Console.ForegroundColor = ConsoleColor.Green;
    }
    else if (stock.StockPrice < oldPrice)
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }
    else 
    {
        Console.ForegroundColor = ConsoleColor.Gray;
    }

    Console.WriteLine($"{stock.StockName} : {stock.StockPrice}");
}

*/

