namespace ConsoleApp10.Tasks.Task3;

public class Task3
{
    public static void Run()
    {
        var card = new CreditCard
        {
            CardNumber = "1234 5678 9012 3456",
            FullName = "Ivan Ivanov",
            CardExpirationDate = DateTime.Today.AddYears(3),
            CreditLimit = 5000
        };
        
        card.BalanceReplenished += amount => Console.WriteLine($"[EVENT] Баланс поповнено на {amount}");
        card.CreditStarted += credit => Console.WriteLine($"[EVENT] Почато використання кредиту: {credit}");
        card.TargetAmountReached += total => Console.WriteLine($"[EVENT] Досягнута цільова сума! Баланс: {total}");
        card.PinCodeChanged += newPin => Console.WriteLine($"[EVENT] PIN змінено на {newPin}");
        
        
        card.Replenish(2000);        
        card.Spend(500);             
        card.Spend(3000);            
        card.Replenish(8000);       
        card.ChangePinCode("4321"); 
        
        

    }
}