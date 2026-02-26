using System.ComponentModel.DataAnnotations;
using FinanceService.Models;

namespace financeBackend;

public class FinancialData
{
    [Key]
    public int Id { get; set; }


    //what is going to be tracked   
    public UserData userData { get; init; }

    public double MoneyAmount { get { return _MoneyAmount; } private set { _MoneyAmount = value; } }
    private double _MoneyAmount;


    public double MonthlyIncome { get { return _MonthlyIncome; } private set { _MonthlyIncome = value; } }
    private double _MonthlyIncome;

    public List<FixCost> FixCost { get { return _FixCost; } private set { _FixCost = value; } }
    private List<FixCost> _FixCost = new List<FixCost>();
    private static int FixCostId = 0;

    public List<Subscriptions> SubscriptionsList { get { return _SubscriptionsList; } private set { _SubscriptionsList = value; } }
    private List<Subscriptions> _SubscriptionsList = new List<Subscriptions>();
    private static int SubcriptionId = 0;

    //UPDATE UPDATE UPDATE
    static FinancialData()
    {
        FixCostId = 1; // inits the FixCost ID at CompileTime, will be Updated Later - just for testing
        SubcriptionId = 1;
    }


    //constructor for the FinancalData class
    public FinancialData(UserData userData)
    {
        //Requered UserData Objekt to init the FinancialData Class
        this.userData = userData;
        Id = this.userData.Id; // adds the UserData ID to the FinancialData ID on Creation 

        // standart amount is init on zerooo, will be addad later through UI
        MoneyAmount = 0;
        MonthlyIncome = 0;
    }

    public void EditMontlyIncom(double Amount)
    {
        //checks if the Amount is over or under 0 to change the the Console Log - for later debugging and Runtime stuff idk 
        if (Amount > 0)
        {
            MonthlyIncome += Amount;
            Console.WriteLine($"Added Money to MonthlyIncome[{MonthlyIncome}]" + Amount);
        }
        else if (Amount < 0 || Amount.ToString().Contains("-"))
        {
            MonthlyIncome += Amount;
            Console.WriteLine($"Removed Money from MontlyIncome [{MonthlyIncome}]" + Amount);
        }
    }

    public void AddFixCost(FixCost f)
    {
        FixCost.Add(new FixCost()
        {
            //inits 
            Id = FixCostId++,
            FixCostName = f.FixCostName,
            FixCostDescription = f.FixCostDescription,
            FixCostAmount = f.FixCostAmount,
        }
        );
        Console.WriteLine($"Added {FixCostId}, {f.FixCostName} Addad to List");
    }

    public void AddSubscirptions(Subscriptions s)
    {
        this.SubscriptionsList.Add(new Subscriptions()
        {
            //inits string Name, string Description, double Amount
            Id = SubcriptionId++,
            SubscriptionName = s.SubscriptionName,
            SubscriptionDescription = s.SubscriptionDescription,
            SubscriptionAmount = s.SubscriptionAmount,
        }
            );
        Console.WriteLine($"Added {FixCostId}, {s.SubscriptionName} Addad to List");
    }


}
