using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CharSwapApp
{


namespace CharSwapApp
    {
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Metin giriniz:");
                string input = Console.ReadLine();

                string[] words = input.Split(' ');
                foreach (var word in words)
                {
                    string swapped = SwapCharacters(word);
                    Console.Write(swapped + " ");
                }

                Console.WriteLine();
            }

            static string SwapCharacters(string text)
            {
                if (string.IsNullOrEmpty(text))
                    return text;

                if (text.Length == 1)
                    return text;

                char[] chars = text.ToCharArray();

                for (int i = 0; i < chars.Length - 1; i++)
                {
                    char temp = chars[i];
                    chars[i] = chars[i + 1];
                    chars[i + 1] = temp;
                    i++; // çift çift değiştiği için
                }

                return new string(chars);
            }
        }
    }

}
    
