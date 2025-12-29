namespace ConsoleApp10.Tasks.Task1;

public class MethodsCollector
{
    public delegate bool NumberPredicate(int n);

    public List<int> Filter(List<int> numbers, NumberPredicate predicate)
    {
        var result = new List<int>();
        foreach(var n in numbers)
            if(predicate(n))
                result.Add(n);
        return result;
    }
    
    public static bool IsEven(int n) { return n % 2 == 0; }
    public static bool IsOdd(int n) {return n  % 2 != 0;}
    
    public static bool IsPrime(int n) {
        if (n <= 1) return false; 
        if (n == 2) return true;  
        if (n % 2 == 0) return false; 

        int boundary = (int)Math.Sqrt(n);

        for (var i = 3; i <= boundary; i += 2) if (n % i == 0) return false;
        return true;
    }
    
    public static bool IsFibonacci(int n) {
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