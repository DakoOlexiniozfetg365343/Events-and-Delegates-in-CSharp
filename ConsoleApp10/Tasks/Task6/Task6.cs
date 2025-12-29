namespace ConsoleApp10.Tasks.Task6;

public class Task6
{
    public static void Run()
    {
        var handler = new NumbersHandler();
        var checks = new List<NumbersHandler.NumberDelegate>
        {
            handler.IsEven,
            handler.IsOdd,
            handler.IsFibonacci,
            handler.IsPrime,
            handler.IsPositive,
            handler.IsNegative,
            handler.IsZero
        };

        const int number = 65;

        foreach (var check in checks)
        {
            Console.WriteLine($"{check.Method.Name}({number}) => {check(number)}");
        }

    }
}