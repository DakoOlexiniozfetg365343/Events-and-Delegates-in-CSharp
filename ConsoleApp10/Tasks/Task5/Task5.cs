namespace ConsoleApp10.Tasks.Task5;

public class Task5
{
    public static void Run()
    {
        var handler = new MessageHandler();
        MessageHandler.MessageHandlerDelegate multicastDeligate = handler.ShowMessage;
        multicastDeligate +=  handler.SaveMessage;
        multicastDeligate("Hello World");
    }
}