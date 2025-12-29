namespace ConsoleApp10.Tasks.Task2;

public class MethodsCollector
{
    public readonly Action ShowCurrentTime = () =>  Console.WriteLine("Current time: " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second);
    public readonly Action ShowCurrentDate = () => Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy"));
    public readonly Action ShowCurrentDayOfWeek = () =>  Console.WriteLine(DateTime.Now.DayOfWeek);
    
    public readonly Func<double, double, double> FindAreaOfTriangle = (altitude, baseSide) => 0.5 *  altitude *  baseSide;
    public readonly Func<double, double, double>  FindAreaOfRectangle = (firstSide, secondSide) => firstSide *  secondSide;
}
//я перепрошую,а в якому з цих методів можна було використати Predicate?чо за фігня!