namespace ConsoleApp10.Tasks.Task4;

public class Task4
{
    public static void Run()
    {
        
        var handler = new StringDateHandler();
        const string text = "Hello World";

        
        StringDateHandler.StringProcessor vowelsDelegate = handler.CountVowels;
        StringDateHandler.StringProcessor consonantsDelegate = handler.CountConsonants;
        StringDateHandler.StringProcessor lengthDelegate = handler.StringLength;

       
        vowelsDelegate(text);
        consonantsDelegate(text);
        lengthDelegate(text);
        
    }
}