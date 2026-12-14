#region Task 1
static class Task1
{
    static int[] MakePositive(int[] numbers)
    {
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] < 0)
            {
                numbers [i] *= -1 ;
            }
        }
        return numbers;
    }
    public static void Run()
    {
        int[] arr = { 5, -3, 8, -10, 2 };

        int[] result = MakePositive(arr);

            for (int i = 0; i < result.Length; i++)
        {
            Console.WriteLine(result[i]);
        }
    }
}
#endregion

#region Task 2
static class Task2
{
    static string Repeat(string word, int count = 1)
    {
        string result = "";
        for (int i = 0; i < count; i++)
        {
            result += word;
        }
        return result;
    }
    public static void Run()
    {
        Console.WriteLine(Repeat("Ha!"));     // Ha!
        Console.WriteLine(Repeat("Ha!", 2));  // Ha!Ha!
        Console.WriteLine(Repeat("Ha!", 3));  // Ha!Ha!Ha!
    }
}
#endregion

#region TASK 3
static class Task3
{
    static string RemoveDuplicates(string word)
    {
string result = "";
        for (int i = 0; i < word.Length; i++)
        {
            if (!result.Contains(word[i]))
            {
                result += word[i];
            }
        }
return result;
}
public static void Run()
{
    Console.WriteLine ( RemoveDuplicates("salam"));
}
}
#endregion

#region Task 4
static class Task4
{
    public static void Run()
    {
        string text = "Men CSharp oyrenirem";
        string[] words = text.Split(' ');
        foreach (string word in words)
        {
            Console.WriteLine(word);
        }
    }
}
#endregion

#region Task 5
static class Task5
{
    public static void Run()
    {
        string text = "Helloworld";
        string result = text.Substring(0, 4);
            Console.WriteLine(result);
    }
}

#endregion

#region Task 6
static class Task6
{
    static string GetDomain(string email)
    {
        int index = email.IndexOf('@');
        string domain = email.Substring(index + 1);
        return domain;
    }
    public static void Run()
    {
        string result = GetDomain("test@code.edu.az");
        Console.WriteLine(result);
    }
}
#endregion

#region Task 7
static class Task7
{
    static bool IsOnLyLetters(string text)
    {
        foreach (char letter in text)
        {
            if (!Char.IsLetter(letter))
            {
                return false;
            }
        }
        return true;
    }

    public static void Run()
    {
        bool result = IsOnLyLetters("Salam123");
        Console.WriteLine(result);
    }
}
#endregion

#region Task 8
static class Task8
{
    static string Capitalize(string text)
    {
        string lower = text.ToLower();
        string first = lower.Substring(0, 1).ToUpper();
        string rest = lower.Substring(1);
        string result = first + rest;
        return result;
    }
    public static void Run()
    {
        string text = "saLAm nEceSen";
        string result = Capitalize(text);
        Console.WriteLine(result);
    }
}
#endregion

#region Task 9
static class Task9
{
    static string[] Getnames(string[] fullNames)
    {
        string[] names = new string[fullNames.Length];

        int index = 0;
        foreach (string name in fullNames)
        {
            string[] parts = name.Split(' ');
            names[index] = parts[0];
            index++;
        }
        return names;

    }
    public static void Run()
    {
        string[] fullnames = { "Ali Aliyev", "Leyla Abbasova", "Faiq Yusifov" };
        string[] result = Getnames(fullnames);
        foreach (string name in result)
        {
            Console.WriteLine(name);
        }
    }
}
#endregion

#region 2 ci hisse Task 1
static class Part2Task1
{
    public static void Run()
    {
        string word = Console.ReadLine();
        word = word.ToUpper();
        Console.WriteLine(word);
    }
}
#endregion

#region 2 ci hisse Task 2
static class Part2Task2
{
    public static void Run()
    {
        string sentence = Console.ReadLine();
        sentence = sentence.ToLower();
        Console.WriteLine(sentence);
    }
}
#endregion
#region 2 ci hisse Task 3
static class Part2Task3
{
    public static void Run()
    {
        string word = Console.ReadLine();
        Console.WriteLine(word.Length);
    }
}
#endregion
#region 2 ci hisse Task 4
static class Part2Task4
{
    public static void Run()
    {
        string text = Console.ReadLine();
        text = text.Trim();
        Console.WriteLine(text);
    }
}
#endregion
#region 2 ci hisse Task 5
static class Part2Task5
{
    public static void Run()
    {
        string sentence = Console.ReadLine();
        string word = Console.ReadLine();
        bool IsFound = sentence.Contains(word);
        Console.WriteLine(word);
    }
}
#endregion
#region 2 ci hisse Task 6
static class Part2Task6
{
    public static void Run()
    {
        string email = Console.ReadLine();
        bool isGmail = email.EndsWith("gmail.com");
        Console.WriteLine(isGmail);
    }
}
#endregion
#region 2 ci hisse Task 7
static class Part2Task7
{
    public static void Run()
    {
        string sentence = Console.ReadLine();
        sentence = sentence.Replace("Java", "C#");
        Console.WriteLine(sentence);
    }
}
#endregion
#region 2 ci hisse Task 8
static class Part2Task8
{
    public static void Run()
    {
        string word = Console.ReadLine();
        Console.WriteLine(word[0]);
    }
}
#endregion
#region 2 ci hisse Task 9
static class Part2Task9
{
    public static void Run()
    {
        string word =Console.ReadLine();
        string symbol =Console.ReadLine();
        int index = word.IndexOf(symbol);
        if (index == -1)
        {
            Console.WriteLine("Simvol tapilmadi");
        }
        else
        {
            Console.WriteLine(index);
        }
    }
}
#endregion
#region 3 ci hisse Task 1
static class Part3Task1
{
    public static void Run()
    {
        // * char -C# da yalniz bir simvol saxlamaq ucun istifade olunan deyer tipidir(Value Type)
        // */
        char letter = 'A';
        char symbol = '!';
        char number = '5';
        Console.WriteLine(letter);
        Console.WriteLine(symbol);
        Console.WriteLine(number);
    }
}
#endregion
#region 3 ci hisse Task 2
static class Part3Task2
{
    public static void Run()
    {
        char symbol = Convert.ToChar(Console.ReadLine());
        Console.WriteLine(symbol);
    }
}
#endregion
#region 3 ci hisse Task 3
static class Part3Task3
{
    public static void Run()
    {
        char symbol = Convert.ToChar(Console.ReadLine());
        int ascii = (int)symbol;
        Console.WriteLine(ascii);
    }
}
#endregion
#region 3 ci hisse Task 4
static class Part3Task4
{
    public static void Run()
    {
        string letter = Console.ReadLine();
        letter = letter.ToUpper();
        Console.WriteLine(letter);
    }
}
#endregion
#region 3 ci hisse Task 5
static class Part3Task5
{
    public static void Run()
    {
        string letter = Console.ReadLine();
        letter = letter.ToLower();
        Console.WriteLine(letter);
    }
}
#endregion
#region 3 ci hisse Task 6
static class Part3Task6
{
    public static void Run()
    {
        char symbol = Convert.ToChar(Console.ReadLine());
        bool IsLetter = char.IsLetter(symbol);
        bool IsDigit = char.IsDigit(symbol);
        if (IsLetter)
        {
            Console.WriteLine("reqemdir");
        }
        else if (IsDigit)
        {
            Console.WriteLine("reqemdir");
        }
        else
        {
            Console.WriteLine("hec bir simvol yoxdur");
        }
    }
}
#endregion
#region 3 ci hisse Task 7
static class Part3Task7
{
    public static void Run()
    {
        string letter = Console.ReadLine();
        letter = letter.ToLower();
        char[] vowels = { 'a', 'e', 'i', 'o', 'u' };
        bool isVowel = false;
        foreach (char vowel in vowels)
        {
            if (letter[0] == vowel)
            {
                isVowel = true;
                break;
            }
        }
        if (isVowel)
        {
            Console.WriteLine("saitdir");
        }
        else
        {
            Console.WriteLine("samitdir");
        }
    }
}
#endregion
#region 3 ci hisse Task 8
static class Part3Task8
{
    public static void Run()
    {
        char symbol = Convert.ToChar(Console.ReadLine());
        if (char.IsDigit(symbol))
        {
            Console.WriteLine("digit");
        }
        else
        {
            Console.WriteLine("not digit");
        }
    }
}
#endregion
#region 3 ci hisse Task 9
static class Part3Task9
{
    public static void Run()
    {
        char symbol1= Convert.ToChar(Console.ReadLine());
        char symbol2= Convert.ToChar(Console.ReadLine());
        if (symbol1 == symbol2)
        {
            Console.WriteLine("same");
        }
        else
        {
            Console.WriteLine("not same");
        }
    }
}
#endregion
#region 3 ci hisse Task 10
static class Part3Task10
{
    public static void Run()
    {
        char letter = Convert.ToChar(Console.ReadLine());
        int position = (int)letter - 96;
        Console.WriteLine(position);
    }
}
#endregion

class Program
{
    static void Main()
    {
        // Task1.Run();
        // Task2.Run();
        // Task3.Run();
        // Task4.Run();
        // Task5.Run();
        // Task6.Run();
        // Task7.Run();
        // Task8.Run();
        // Task9.Run();
        // Part2Task1.Run();
        // Part2Task2.Run();
        // Part2Task3.Run();
        // Part2Task4.Run();
        // Part2Task5.Run();
        // Part2Task6.Run();
        // Part2Task7.Run();
        // Part2Task8.Run();
        // Part2Task9.Run();
        // Part3Task1.Run();
        // Part3Task2.Run();
        // Part3Task3.Run();
        // Part3Task4.Run();
        // Part3Task5.Run();
        // Part3Task6.Run();
        // Part3Task7.Run();
        // Part3Task8.Run();
        // Part3Task9.Run();
        Part3Task10.Run();
    }
}
