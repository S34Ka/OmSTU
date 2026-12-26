using System;

class Program
{
    static void Main() {
        //
    }

    static string _6(string[] lines)
    {
        string[] words = new string[lines.Length];
        int count = 0;

        for (int lineIndex = 0; lineIndex < lines.Length; ++lineIndex)
        {
            string[] parts = lines[lineIndex].Split(new char[] { ' ', '\t', '\r', '\n', '\u00A0' }, StringSplitOptions.RemoveEmptyEntries);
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

            switch (parts[0])
            {
                case "MIX":
                    words[count] = $"MX{body}XM";
                    break;
                case "WATER":
                    words[count] = $"WT{body}TW";
                    break;
                case "DUST":
                    words[count] = $"DT{body}TD";
                    break;
                case "FIRE":
                    words[count] = $"FR{body}RF";
                    break;
            }

            ++count;
        }

        return words[lines.Length - 1];
    }
}
