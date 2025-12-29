namespace ConsoleApp10.Tasks.Task1;

public class Task1
{
    public static void Run()
    {
        var myMethods = new MethodsCollector();
        
        var myNumbers = new List<int> { 1,2,3,4,5,6,7,8,9,10 };
        var evenNumbers = myMethods.Filter(myNumbers, MethodsCollector.IsEven);
        var oddNumbers = myMethods.Filter(myNumbers, MethodsCollector.IsOdd);
        var primeNumbers = myMethods.Filter(myNumbers, MethodsCollector.IsPrime);
        var fibonacciNumbers = myMethods.Filter(myNumbers, MethodsCollector.IsFibonacci);
        foreach(var number in evenNumbers) Console.WriteLine("Even number: " + number);
        foreach(var number in oddNumbers) Console.WriteLine("Odd number: " + number);
        foreach(var number in primeNumbers) Console.WriteLine("Prime number: " + number);
        foreach(var number in fibonacciNumbers) Console.WriteLine("fibonacci number: " + number);
        
        
    }
}