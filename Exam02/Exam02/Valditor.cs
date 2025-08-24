using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam02
{
    internal class Valditor
    {
            public static int ValidateInt(string input, int first, int last)
            {
                bool IsParsed;
                int choice;
                do
                {
                    Console.Write(input);
                    IsParsed = int.TryParse(Console.ReadLine(), out choice);
                } while (!IsParsed || (choice > last || choice < first));
                return choice;
            }
    }
}
