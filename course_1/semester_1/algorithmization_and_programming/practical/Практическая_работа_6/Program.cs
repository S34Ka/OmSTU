using System;

class Program
{
    static void Main()
    {
        Console.WriteLine($"{_6()}");
    }

    static string _6()
    {
        string[] words = new string[101];
        int count = 0;
        string line;

        while ((line = Console.ReadLine()) != null)
        {
            string[] parts = line.Split(new char[] { ' ', '\t', '\u00A0' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                continue;
            }

            string body = "";

            for (int i = 1; i < parts.Length; ++i)
            {
                int index;

                if (int.TryParse(parts[i], out index))
                {
                    body += words[index - 1];
                }
                else
                {
                    body += parts[i];
                }
            }

            string type = parts[0];

            if (type == "MIX")
            {
                words[count] = $"MX{body}XM";
            }
            else if (type == "WATER")
            {
                words[count] = $"WT{body}TW";
            }
            else if (type == "DUST")
            {
                words[count] = $"DT{body}TD";
            }
            else if (type == "FIRE")
            {
                words[count] = $"FR{body}RF";
            }
            else
            {
                words[count] = body;
            }

            ++count;
        }

        if (count == 0)
        {
            return "";
        }

        return words[count - 1];
    }
}
