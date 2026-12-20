using System;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1(string[] lines)
        {
            for (int i = 0; i < lines.Length; ++i)
            {
                Console.WriteLine(lines[i].ToUpper());
            }
        }

        static void _2(string[] lines)
        {
            int minIndex = 0;
            int maxIndex = 0;

            for (int i = 1; i < lines.Length; ++i)
            {
                if (lines[i].Length < lines[minIndex].Length)
                {
                    minIndex = i;
                }

                if (lines[i].Length > lines[maxIndex].Length)
                {
                    maxIndex = i;
                }
            }

            Console.WriteLine($"Минимальная строка: {lines[minIndex]}, индекс {minIndex}");
            Console.WriteLine($"Максимальная строка: {lines[maxIndex]}, индекс {maxIndex}");
        }

        static void _3(string[] lines, char symbol)
        {
            bool found = false;

            for (int i = 0; i < lines.Length; ++i)
            {
                if (lines[i].Length > 0 && lines[i][0] == symbol)
                {
                    Console.WriteLine(lines[i]);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Подходящих строк нет");
            }
        }

        static void _4(string[] lines, string target)
        {
            int count = 0;

            for (int i = 0; i < lines.Length; ++i)
            {
                if (string.Equals(lines[i], target, StringComparison.OrdinalIgnoreCase))
                {
                    ++count;
                }
            }

            Console.WriteLine($"Количество элементов, равных строке: {count}");
        }

        static void _5(string[] lines, string separator)
        {
            Console.WriteLine(string.Join(separator, lines));
        }

        static void _6(string[] lines)
        {
            string[] unique = new string[lines.Length];
            int count = 0;

            for (int i = 0; i < lines.Length; ++i)
            {
                bool exists = false;

                for (int j = 0; j < count; ++j)
                {
                    if (string.Equals(unique[j], lines[i], StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    unique[count] = lines[i];
                    ++count;
                }
            }

            for (int i = 0; i < count; ++i)
            {
                Console.WriteLine(unique[i]);
            }
        }

        static void _7(string[] words)
        {
            string[] distinct = new string[words.Length];
            int[] counts = new int[words.Length];
            int count = 0;

            for (int i = 0; i < words.Length; ++i)
            {
                int index = -1;

                for (int j = 0; j < count; ++j)
                {
                    if (string.Equals(distinct[j], words[i], StringComparison.OrdinalIgnoreCase))
                    {
                        index = j;
                        break;
                    }
                }

                if (index < 0)
                {
                    distinct[count] = words[i];
                    counts[count] = 1;
                    ++count;
                }
                else
                {
                    ++counts[index];
                }
            }

            for (int i = 0; i < count - 1; ++i)
            {
                int best = i;

                for (int j = i + 1; j < count; ++j)
                {
                    if (string.Compare(distinct[j], distinct[best], StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        best = j;
                    }
                }

                if (best != i)
                {
                    string tempWord = distinct[i];
                    distinct[i] = distinct[best];
                    distinct[best] = tempWord;

                    int tempCount = counts[i];
                    counts[i] = counts[best];
                    counts[best] = tempCount;
                }
            }

            for (int i = 0; i < count; ++i)
            {
                Console.WriteLine($"{distinct[i]}: {counts[i]}");
            }
        }

        static void _8(string[] lines)
        {
            for (int i = 1; i < lines.Length; ++i)
            {
                string current = lines[i];
                int j = i - 1;

                while (j >= 0 && (lines[j].Length > current.Length || (lines[j].Length == current.Length && string.CompareOrdinal(lines[j], current) > 0)))
                {
                    lines[j + 1] = lines[j];
                    --j;
                }

                lines[j + 1] = current;
            }

            for (int i = 0; i < lines.Length; ++i)
            {
                Console.WriteLine(lines[i]);
            }
        }

        static void _9(string[] words, string[] required)
        {
            int best = -1;

            for (int left = 0; left < words.Length; ++left)
            {
                bool[] present = new bool[required.Length];
                int found = 0;

                for (int right = left; right < words.Length; ++right)
                {
                    for (int k = 0; k < required.Length; ++k)
                    {
                        if (!present[k] && string.Equals(words[right], required[k], StringComparison.OrdinalIgnoreCase))
                        {
                            present[k] = true;
                            ++found;
                        }
                    }

                    if (found == required.Length)
                    {
                        int length = right - left + 1;

                        if (best < 0 || length < best)
                        {
                            best = length;
                        }

                        break;
                    }
                }
            }

            if (best < 0)
            {
                Console.WriteLine(-1);
            }
            else
            {
                Console.WriteLine($"Минимальная длина подпоследовательности: {best}");
            }
        }

        static void _10(string text, int shift)
        {
            string[] alphabets = { "abcdefghijklmnopqrstuvwxyz", "ABCDEFGHIJKLMNOPQRSTUVWXYZ", "абвгдеёжзийклмнопрстуфхцчшщъыьэюя", "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" };
            char[] encrypted = new char[text.Length];
            char[] decrypted = new char[text.Length];

            for (int i = 0; i < text.Length; ++i)
            {
                encrypted[i] = text[i];

                for (int a = 0; a < alphabets.Length; ++a)
                {
                    int index = alphabets[a].IndexOf(text[i]);

                    if (index >= 0)
                    {
                        int length = alphabets[a].Length;
                        encrypted[i] = alphabets[a][((index + shift) % length + length) % length];
                        break;
                    }
                }
            }

            for (int i = 0; i < encrypted.Length; ++i)
            {
                decrypted[i] = encrypted[i];

                for (int a = 0; a < alphabets.Length; ++a)
                {
                    int index = alphabets[a].IndexOf(encrypted[i]);

                    if (index >= 0)
                    {
                        int length = alphabets[a].Length;
                        decrypted[i] = alphabets[a][((index - shift) % length + length) % length];
                        break;
                    }
                }
            }

            Console.WriteLine($"Зашифрованный текст: {new string(encrypted)}");
            Console.WriteLine($"Расшифрованный текст: {new string(decrypted)}");
        }

        static void _11(string text)
        {
            int letters = 0;
            int digits = 0;
            int spaces = 0;
            int other = 0;

            foreach (char c in text)
            {
                if (char.IsLetter(c) && ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')))
                {
                    ++letters;
                }
                else if (char.IsDigit(c))
                {
                    ++digits;
                }
                else if (char.IsWhiteSpace(c))
                {
                    ++spaces;
                }
                else
                {
                    ++other;
                }
            }

            Console.WriteLine($"Латинских букв: {letters}");
            Console.WriteLine($"Цифр: {digits}");
            Console.WriteLine($"Пробельных символов: {spaces}");
            Console.WriteLine($"Остальных символов: {other}");
        }

        static void _12(string text)
        {
            int balance = 0;
            int insertions = 0;

            foreach (char c in text)
            {
                if (c == '(')
                {
                    ++balance;
                }
                else if (c == ')')
                {
                    if (balance == 0)
                    {
                        ++insertions;
                    }
                    else
                    {
                        --balance;
                    }
                }
            }

            insertions += balance;

            Console.WriteLine($"Минимальное количество скобок для вставки: {insertions}");
        }

        static void _13(string[] students)
        {
            Console.WriteLine("Список всех ФИО:");

            for (int i = 0; i < students.Length; ++i)
            {
                Console.WriteLine(students[i]);
            }

            string[] sorted = new string[students.Length];

            for (int i = 0; i < students.Length; ++i)
            {
                sorted[i] = students[i];
            }

            for (int i = 1; i < sorted.Length; ++i)
            {
                string current = sorted[i];
                int j = i - 1;

                while (j >= 0 && string.Compare(sorted[j], current, StringComparison.CurrentCulture) > 0)
                {
                    sorted[j + 1] = sorted[j];
                    --j;
                }

                sorted[j + 1] = current;
            }

            Console.WriteLine("Список в алфавитном порядке:");

            for (int i = 0; i < sorted.Length; ++i)
            {
                Console.WriteLine(sorted[i]);
            }

            Console.WriteLine("Студенты, имя которых начинается на А:");

            for (int i = 0; i < students.Length; ++i)
            {
                string[] parts = students[i].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length > 1 && parts[1].StartsWith("А"))
                {
                    Console.WriteLine(students[i]);
                }
            }

            int totalLength = 0;

            for (int i = 0; i < students.Length; ++i)
            {
                totalLength += students[i].Length;
            }

            Console.WriteLine($"Общая длина всех строк: {totalLength}");
        }

        static void _14(string[] words)
        {
            bool[] used = new bool[words.Length];
            int anagramCount = 0;

            for (int i = 0; i < words.Length; ++i)
            {
                if (used[i])
                {
                    continue;
                }

                int[] group = new int[words.Length];
                int groupSize = 0;
                group[groupSize] = i;
                ++groupSize;

                for (int j = i + 1; j < words.Length; ++j)
                {
                    if (used[j] || words[j].Length != words[i].Length)
                    {
                        continue;
                    }

                    bool[] taken = new bool[words[j].Length];
                    bool same = true;

                    for (int a = 0; a < words[i].Length; ++a)
                    {
                        bool matched = false;

                        for (int b = 0; b < words[j].Length; ++b)
                        {
                            if (!taken[b] && words[i][a] == words[j][b])
                            {
                                taken[b] = true;
                                matched = true;
                                break;
                            }
                        }

                        if (!matched)
                        {
                            same = false;
                            break;
                        }
                    }

                    if (same)
                    {
                        group[groupSize] = j;
                        ++groupSize;
                        used[j] = true;
                    }
                }

                if (groupSize > 1)
                {
                    used[i] = true;
                    Console.Write("Анаграммы: ");

                    for (int k = 0; k < groupSize; ++k)
                    {
                        Console.Write($"{words[group[k]]} ");
                    }

                    Console.WriteLine();
                    anagramCount += groupSize;
                }
            }

            Console.WriteLine($"Количество слов-анаграмм: {anagramCount}");
        }

        static void _15(string text)
        {
            string[] words = text.Split(' ');
            bool found = false;

            for (int i = 0; i < words.Length; ++i)
            {
                bool palindrome = true;

                for (int left = 0, right = words[i].Length - 1; left < right; ++left, --right)
                {
                    if (words[i][left] != words[i][right])
                    {
                        palindrome = false;
                        break;
                    }
                }

                if (palindrome && words[i] != words[words.Length - 1])
                {
                    Console.WriteLine($"Слово-палиндром: {words[i]}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Подходящих слов нет");
            }
        }

        static void _16(string text)
        {
            string[] words = text.Split(' ');
            int minLength = words[0].Length;

            for (int i = 1; i < words.Length; ++i)
            {
                if (words[i].Length < minLength)
                {
                    minLength = words[i].Length;
                }
            }

            bool found = false;

            for (int position = 0; position < minLength; ++position)
            {
                bool same = true;

                for (int i = 1; i < words.Length; ++i)
                {
                    if (words[i][position] != words[0][position])
                    {
                        same = false;
                        break;
                    }
                }

                if (same)
                {
                    Console.WriteLine($"Позиция {position + 1}: {words[0][position]}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Одинаковых символов на одних и тех же местах нет");
            }
        }

        static void _17(string text)
        {
            char[] result = new char[text.Length * 2];
            int count = 0;
            int i = 0;

            while (i < text.Length)
            {
                int run = 1;

                while (i + run < text.Length && text[i + run] == text[i])
                {
                    ++run;
                }

                result[count] = text[i];
                ++count;

                string number = run.ToString();

                for (int d = 0; d < number.Length; ++d)
                {
                    result[count] = number[d];
                    ++count;
                }

                i += run;
            }

            Console.WriteLine($"RLE: {new string(result, 0, count)}");
        }

        static void Main(string[] args)
        {
            //
        }
    }
}
