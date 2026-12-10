namespace ClassWall.Core.Students;

public class OmarSoliman07 : IStudent
{
    public string Name => "Omar Soliman";
    public string GitHubUsername => "OmarSoliman07";
    public string Bio => "UI & Integration Developer exploring C#, .NET, and enterprise portals.";

    public string Greet(string visitorName)
    {
        if (string.IsNullOrWhiteSpace(visitorName))
        {
            return "Hello visitor, welcome to my Class Wall page!";
        }

        return $"Hello {visitorName.Trim()}, welcome to my Class Wall page!";
    }

    public string GradeFor(int score)
    {
        if (score < 0 || score > 100)
        {
            return "Invalid";
        }

        if (score >= 90)
        {
            return "A";
        }

        if (score >= 80)
        {
            return "B";
        }

        if (score >= 70)
        {
            return "C";
        }

        if (score >= 50)
        {
            return "D";
        }

        return "F";
    }

    public string FizzBuzz(int n)
    {
        if (n <= 0)
        {
            return string.Empty;
        }

        List<string> items = new List<string>(n);

        for (int i = 1; i <= n; i++)
        {
            bool divBy3 = i % 3 == 0;
            bool divBy5 = i % 5 == 0;

            if (divBy3 && divBy5)
            {
                items.Add("FizzBuzz");
            }
            else if (divBy3)
            {
                items.Add("Fizz");
            }
            else if (divBy5)
            {
                items.Add("Buzz");
            }
            else
            {
                items.Add(i.ToString());
            }
        }

        return string.Join(", ", items);
    }

    public int CountVowels(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        int count = 0;

        foreach (char c in text)
        {
            char lower = char.ToLowerInvariant(c);
            if (lower == 'a' || lower == 'e' || lower == 'i' || lower == 'o' || lower == 'u')
            {
                count++;
            }
        }

        return count;
    }

    public Dictionary<string, int> WordCount(string text)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();

        if (string.IsNullOrWhiteSpace(text))
        {
            return counts;
        }

        System.Text.StringBuilder cleaned = new System.Text.StringBuilder(text.Length);

        foreach (char c in text)
        {
            if (!char.IsPunctuation(c))
            {
                cleaned.Append(char.ToLowerInvariant(c));
            }
        }

        string[] words = cleaned.ToString().Split((char[])null!, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            if (counts.TryGetValue(word, out int current))
            {
                counts[word] = current + 1;
            }
            else
            {
                counts[word] = 1;
            }
        }

        return counts;
    }

    public List<int> EvenSorted(List<int> numbers)
    {
        List<int> evens = new List<int>();

        if (numbers == null || numbers.Count == 0)
        {
            return evens;
        }

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                evens.Add(number);
            }
        }

        evens.Sort();
        return evens;
    }
}