using System;

namespace ConsoleApp
{
    internal class Program
    {
        static void _1(string text)
        {
            int count = 0;

            for (int i = 0; i < text.Length; ++i)
            {
                if (text[i] == 't')
                {
                    ++count;
                }
            }

            Console.WriteLine($"Количество букв t: {count}");
        }

        static void _2(string text)
        {
            int open = text.IndexOf('(');
            int close = text.IndexOf(')');

            if (open >= 0 && close > open)
            {
                Console.WriteLine($"Символы внутри скобок: {text.Substring(open + 1, close - open - 1)}");
            }
            else
            {
                Console.WriteLine("Скобки не найдены");
            }
        }

        static void _3(string text)
        {
            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            bool found = false;

            for (int i = 0; i < words.Length; ++i)
            {
                if (words[i][words[i].Length - 1] == 'x')
                {
                    Console.WriteLine($"Слово, оканчивающееся на x: {words[i]}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Слов, оканчивающихся на x, нет");
            }
        }

        static void _4(string text)
        {
            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < words.Length; ++i)
            {
                char first = words[i][0];
                char last = words[i][words[i].Length - 1];
                bool startsA = first == 'а' || first == 'А' || first == 'a' || first == 'A';
                bool endsY = last == 'y' || last == 'Y' || last == 'у' || last == 'У';

                if (startsA || endsY)
                {
                    Console.WriteLine($"Подходящее слово: {words[i]}");
                }
            }
        }

        static void _5(string text)
        {
            int maxRun = 0;
            int currentRun = 0;

            for (int i = 0; i < text.Length; ++i)
            {
                if (text[i] == 'n')
                {
                    ++currentRun;

                    if (currentRun > maxRun)
                    {
                        maxRun = currentRun;
                    }
                }
                else
                {
                    currentRun = 0;
                }
            }

            Console.WriteLine($"Самая длинная последовательность букв n: {maxRun}");
            Console.WriteLine($"Текст с заменой восклицательных знаков: {text.Replace('!', '.')}");
        }

        static void _6(string text, string word)
        {
            string[] words = text.Split(new char[] { ' ', ',', '.', '!', '?', ';', ':', '-', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int count = 0;

            for (int i = 0; i < words.Length; ++i)
            {
                if (words[i] == word)
                {
                    ++count;
                }
            }

            Console.WriteLine($"Слово встречается {count} раз");
        }

        static void _7(string text)
        {
            Console.Write("Строчные латинские буквы: ");

            for (int i = 0; i < text.Length; ++i)
            {
                if (text[i] >= 'a' && text[i] <= 'z')
                {
                    Console.Write(text[i]);
                }
            }

            Console.WriteLine();
        }

        static void _8(string text)
        {
            int countA = 0;
            int countB = 0;

            for (int i = 0; i < text.Length; ++i)
            {
                if (text[i] == 'a')
                {
                    ++countA;
                }

                if (text[i] == 'b')
                {
                    ++countB;
                }
            }

            Console.WriteLine($"Буква a встречается {countA} раз");
            Console.WriteLine($"Буква b встречается {countB} раз");
        }

        static void _9(string text)
        {
            int index = text.IndexOf('y');

            if (index >= 0)
            {
                Console.WriteLine($"Порядковый номер символа y: {index + 1}");
            }
            else
            {
                Console.WriteLine("Символ y не найден");
            }
        }

        static void _10(string text)
        {
            bool[] present = new bool[26];

            for (int i = 0; i < text.Length; ++i)
            {
                if (text[i] >= 'a' && text[i] <= 'z')
                {
                    present[text[i] - 'a'] = true;
                }
            }

            Console.Write("Различные строчные буквы в алфавитном порядке: ");

            for (int i = 0; i < 26; ++i)
            {
                if (present[i])
                {
                    Console.Write($"{(char)('a' + i)} ");
                }
            }

            Console.WriteLine();
        }

        static void _11(string text)
        {
            bool symmetric = true;

            for (int left = 0, right = text.Length - 1; left < right; ++left, --right)
            {
                if (text[left] != text[right])
                {
                    symmetric = false;
                    break;
                }
            }

            if (symmetric)
            {
                Console.WriteLine($"Строка {text} является симметричной");
            }
            else
            {
                Console.WriteLine($"Строка {text} не является симметричной");
            }
        }

        static void _12(string text)
        {
            char[] result = new char[text.Length];
            int count = 0;

            for (int i = 0; i < text.Length; ++i)
            {
                if (text[i] == 'b' && i > 0 && text[i - 1] == 'c')
                {
                    continue;
                }

                result[count] = text[i];
                ++count;
            }

            Console.WriteLine($"Результат: {new string(result, 0, count)}");
        }

        static void _13(string text)
        {
            string vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";
            bool found = false;

            Console.Write("Номера позиций гласных букв: ");

            for (int i = 0; i < text.Length; ++i)
            {
                if (vowels.IndexOf(text[i]) >= 0)
                {
                    Console.Write($"{i + 1} ");
                    found = true;
                }
            }

            Console.WriteLine();

            if (!found)
            {
                Console.WriteLine("Гласных букв нет");
            }
        }

        static void _14(string text)
        {
            bool[] seen = new bool[char.MaxValue + 1];
            char[] result = new char[text.Length];
            int count = 0;

            for (int i = 0; i < text.Length; ++i)
            {
                if (!seen[text[i]])
                {
                    seen[text[i]] = true;
                    result[count] = text[i];
                    ++count;
                }
            }

            Console.WriteLine($"Результат: {new string(result, 0, count)}");
        }

        static void _15(string text)
        {
            string trimmed = text.Trim();

            if (trimmed.EndsWith("."))
            {
                trimmed = trimmed.Substring(0, trimmed.Length - 1);
            }

            string[] words = trimmed.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int count = 0;

            for (int i = 0; i < words.Length; ++i)
            {
                if (words[i].Length % 2 == 0)
                {
                    ++count;
                }
            }

            Console.WriteLine($"Количество слов с четным числом символов: {count}");
        }

        static void _16(string text)
        {
            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length < 2)
            {
                Console.WriteLine(text);
                return;
            }

            string temp = words[0];
            words[0] = words[words.Length - 1];
            words[words.Length - 1] = temp;

            Console.WriteLine($"Результат: {string.Join(" ", words)}");
        }

        static void _17(string text)
        {
            string trimmed = text.Trim();

            if (trimmed.EndsWith("."))
            {
                trimmed = trimmed.Substring(0, trimmed.Length - 1);
            }

            string[] words = trimmed.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            char[] result = new char[text.Length];
            int count = 0;

            for (int i = words.Length - 1; i >= 0; --i)
            {
                string word = words[i].Trim();

                for (int j = 0; j < word.Length; ++j)
                {
                    result[count] = word[j];
                    ++count;
                }

                if (i > 0)
                {
                    result[count] = ',';
                    ++count;
                    result[count] = ' ';
                    ++count;
                }
            }

            result[count] = '.';
            ++count;

            Console.WriteLine($"Слова в обратном порядке: {new string(result, 0, count)}");
        }

        static void _18(string text)
        {
            bool binary = text.Length > 0;
            bool decimalNumber = text.Length > 0;
            bool hexadecimal = text.Length > 0;

            for (int i = 0; i < text.Length; ++i)
            {
                char c = char.ToUpper(text[i]);

                if (c != '0' && c != '1')
                {
                    binary = false;
                }

                if (c < '0' || c > '9')
                {
                    decimalNumber = false;
                }

                if (!((c >= '0' && c <= '9') || (c >= 'A' && c <= 'F')))
                {
                    hexadecimal = false;
                }
            }

            if (binary)
            {
                Console.WriteLine($"{text} — двоичная запись целого числа");
            }
            else if (decimalNumber)
            {
                Console.WriteLine($"{text} — десятичная запись целого числа");
            }
            else if (hexadecimal)
            {
                Console.WriteLine($"{text} — шестнадцатеричная запись целого числа");
            }
            else
            {
                Console.WriteLine($"{text} не является записью целого числа");
            }
        }

        static void _19(string text)
        {
            string[] words = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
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

                if (palindrome)
                {
                    Console.WriteLine($"Слово-палиндром: {words[i]}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Слов-палиндромов нет");
            }
        }

        static void _20(string text, int shift)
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

        static void Main(string[] args)
        {
            _1("This test text contains the letter t many times");
            _2("Пример текста (содержимое внутри скобок) конец");
            _3("max box fox boxer six index");
            _4("апрель август арбуз ананас кошка story");
            _5("nn banana! nnnn! no!");
            _6("кот и котенок и снова кот", "кот");
            _7("Abc123 Hello World!!");
            _8("abracadabra");
            _9("find y here");
            _10("The Quick Brown Fox Jumps Over The Lazy Dog While Beautiful Birds Sing And Dance In Green Forest");
            _11("шалаш");
            _12("abcbbacb");
            _13("Привет, мир!");
            _14("hello world hello world hello world hello world hello world");
            _15("солнце светит ярко над нашим домом.");
            _16("первое второе третье четвертое");
            _17("один, два, три, пять, семь.");
            _18("1A3F");
            _19("шалаш казак привет радар");
            _20("Привет, мир!", 3);
        }
    }
}
