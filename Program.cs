using FinanceService.Models;
using financeBackend;
namespace FinanceService;

public class Program
{
    public static void Main(string[] args)
    {
        //Add some more Tests, after new addition od the Models Subscription and FixCost. 
        var test = new TestFinanceData();
        test.Test();
    }
}