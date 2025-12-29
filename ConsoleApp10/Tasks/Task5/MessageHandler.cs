namespace ConsoleApp10.Tasks.Task5;

public class MessageHandler
{
    private const string FileName = "messages.txt";
    public delegate void MessageHandlerDelegate(string message);

    public void ShowMessage(string message) => Console.WriteLine(message);

    public void SaveMessage(string message)
    {
        
        var projectPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..");
        var filePath = Path.Combine(projectPath, "messages.txt");
        
        filePath = Path.GetFullPath(filePath);//це якась діч жостка я 30 хв шукав як сохраняти файл прямо в проэкті
    
        File.WriteAllText(filePath, message);
        Console.WriteLine("File was created here: " + filePath);
    }



}