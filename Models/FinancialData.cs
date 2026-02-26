using System.ComponentModel.DataAnnotations;
using FinanceService.Models;

namespace financeBackend;

public class FinancialData
{
    [Key]
    public int Id { get; set; }


    //what is going to be tracked   
    public required UserData userData { get; init; }

    public double MoneyAmount { get { return _MoneyAmount; } private set { _MoneyAmount = value; } }
    private double _MoneyAmount;


    public double MonthlyIncome { get { return _MonthlyIncome; } private set { _MonthlyIncome = value; } }
    private double _MonthlyIncome;

    public List<FixCost> FixCost { get { return _FixCost; } private set { _FixCost = value; } }
    private List<FixCost> _FixCost = new List<FixCost>();
    private static int FixCostId = 0;

    public double Subscriptions { get { return _Subscriptions; } private set { _Subscriptions = value; } }
    private double _Subscriptions;

    //UPDATE UPDATE UPDATE
    static FinancialData() => FixCostId = 1; // inits the FixCost ID at CompileTime, will be Updated Later - just for testing


    //constructor for the FinancalData class
    public FinancialData(UserData userData)
    {
        //Requered UserData Objekt to init the FinancialData Class
        this.userData = userData;
        Id = this.userData.Id; // adds the UserData ID to the FinancialData ID on Creation 

        // standart amount is init on zerooo, will be addad later through UI
        MoneyAmount = 0;
        MonthlyIncome = 0;
        Subscriptions = 0;
    }

    public void EditMontlyIncom(double Amount)
    {
        //checks if the Amount is over or under 0 to change the the Console Log - for later debugging and Runtime stuff idk 
        if (Amount > 0)
        {
            MonthlyIncome += Amount;
            Console.WriteLine("Added Money to MonthlyIncome" + Amount);
        }
        else if (Amount < 0 || Amount.ToString().Contains("-"))
        {
            MonthlyIncome += Amount;
            Console.WriteLine("Removed Money from MontlyIncome" + Amount);
        }
    }

    public void AddFixCost(string Name, string Description, double Amount)
    {
        FixCost.Add(new FixCost()
        {
            //inits 
            Id = FixCostId + 1,
            FixCostName = Name,
            FixCostDescription = Description,
            FixCostAmount = Amount,
        }
        );


    }

}
