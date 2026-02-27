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
        Console.WriteLine($"{Finance.Id}, {Finance.MoneyAmount}, {Finance.MonthlyIncome}");

        Console.WriteLine("Adding Money to MonthlyIncome");
        Finance.EditMontlyIncom(1000);
        Console.WriteLine("\nremoving money");
        Finance.EditMontlyIncom(-2000);

        Console.WriteLine("\n Monetly Income: " + Finance.MonthlyIncome);

        Console.WriteLine("Adding FixCost and Subsciption");
        var fixCost = new FixCost("Strom", "nur stromkosten", 52);
        Finance.AddFixCost(fixCost);

        var fixCost1 = new FixCost("Internat", "Internet", 50);
        Finance.AddFixCost(fixCost1);

        var subcription = new Subscriptions("Soundcloud", "soundcloud abo", 12);
        Finance.AddSubscirptions(subcription);
        var subcription1 = new Subscriptions("Code Copilot", "AI abo", 10);
        Finance.AddSubscirptions(subcription1);

        Console.WriteLine("\n New Finance Data");
        Console.WriteLine($"{Finance.Id}, {Finance.MoneyAmount}, {Finance.MonthlyIncome}");
        Console.WriteLine("All FixCost");

        foreach (var f in Finance.FixCost)
        {
            Console.WriteLine($"{f.Id}, {f.FixCostName}, {f.FixCostDescription}, {f.FixCostAmount}");
        }
        foreach (var s in Finance.SubscriptionsList)
        {
            Console.WriteLine($"{s.Id}, {s.SubscriptionName}, {s.SubscriptionDescription}, {s.SubscriptionAmount}");
        }

        Finance.CalcMonthlyMoney();
        Console.WriteLine("\n Financial Data");
        Console.WriteLine($"{Finance.Id}, {Finance.MoneyAmount}, {Finance.MonthlyIncome}");

    }
}
