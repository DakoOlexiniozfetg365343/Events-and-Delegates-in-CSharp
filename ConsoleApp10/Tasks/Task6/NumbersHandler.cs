namespace ConsoleApp10.Tasks.Task6;

public class NumbersHandler
{
    public delegate bool  NumberDelegate(int  number);

    public bool IsEven(int number) =>  number % 2 == 0;
    public bool IsOdd(int number) =>  number % 2 != 0;
    public bool IsPositive(int number) =>  number > 0;
    public bool IsNegative(int number) =>  number < 0;
    public bool IsZero(int number) =>  number == 0;
    
    public  bool IsPrime(int number) {
        if (number <= 1) return false; 
        if (number == 2) return true;  
        if (number % 2 == 0) return false; 

        int boundary = (int)Math.Sqrt(number);

        for (var i = 3; i <= boundary; i += 2) if (number % i == 0) return false;
        return true;
    }
    
    public  bool IsFibonacci(int n) {
        if (n < 0) return false;
        
        var x1 = 5 * n * n + 4;
        var x2 = 5 * n * n - 4;

        return IsPerfectSquare(x1) || IsPerfectSquare(x2);
        
        bool IsPerfectSquare(int x)
        {
            var s = (int)Math.Sqrt(x);
            return s * s == x;
        }
    }
}