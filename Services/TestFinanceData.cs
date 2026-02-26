using FinanceService.Models;
using financeBackend;
using Microsoft.VisualBasic;
namespace financeBackend;

public class TestFinanceData
{

    public void Test()
    {
        UserData user = new UserData("Paul");
        FinancialData Finance = new FinancialData(user);
        Console.WriteLine("UserData:");
        Console.WriteLine($"{user.Id}, {user.InternalUserId}, {user.UserName}, {user.CreationDate}");

        Console.WriteLine("\n Financial Data");
        Console.WriteLine($"{Finance.Id}, {Finance.MoneyAmount}, {Finance.MonthlyIncome}, {Finance.FixCost},");

        Console.WriteLine("Adding Money to MonthlyIncome");
        Finance.EditMontlyIncom(1000);
        Console.WriteLine("\nremoving money");
        Finance.EditMontlyIncom(-2000);

        Console.WriteLine("\n Monetly Income: " + Finance.MonthlyIncome);

        Console.WriteLine("adding two new FixCost");
     

        Console.WriteLine("\n New Finance Data");
        Console.WriteLine($"{Finance.Id}, {Finance.MoneyAmount}, {Finance.MonthlyIncome}");
        Console.WriteLine("All FixCost");

        foreach(var f in Finance.FixCost)
        {
            Console.WriteLine($"{f.Id}, {f.FixCostName}, {f.FixCostDescription}, {f.FixCostAmount}");
        }
        
    }
}
