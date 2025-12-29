namespace ConsoleApp10.Tasks.Task4;

public class StringDateHandler
{
    public delegate void StringProcessor(string input);
    
    public void CountVowels(string input)
    {
        const string vowels = "aeiouAEIOU";
        var count = input.Count(c => vowels.Contains(c));
        Console.WriteLine($"Vowels: {count}");
    }
    public void CountConsonants(string input)
    {
        const string vowels = "aeiouAEIOU";
        var count = input.Count(c => char.IsLetter(c) && !vowels.Contains(c));
        Console.WriteLine($"Consonants: {count}");
    }
    public void StringLength(string input)
    {
        Console.WriteLine($"Length of linne: {input.Length}");
    }
    

}