using FinanceService.Models;

namespace FinanceService;

public class Program
{
    public static void Main(string[] args)
    {
        var user = new UserData("paul");
        Console.WriteLine($"{user.Id}, {user.InternalUserId}, {user.UserName}, {user.CreationDate}");
    }
}