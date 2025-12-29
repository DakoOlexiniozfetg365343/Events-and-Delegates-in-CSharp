namespace ConsoleApp10.Tasks.Task2;

public class Task2
{
    public static void Run()
    {
        var myMethods = new MethodsCollector();
        myMethods.ShowCurrentDate();
        myMethods.ShowCurrentTime();
        myMethods.ShowCurrentDayOfWeek();
        var areaOfMyTriangle = myMethods.FindAreaOfTriangle(4, 6);
        Console.WriteLine(areaOfMyTriangle);
        var areaOfMyRectangle = myMethods.FindAreaOfRectangle(2, 4);
        Console.WriteLine(areaOfMyRectangle);
        
    }
}