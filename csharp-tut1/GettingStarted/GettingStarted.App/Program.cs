using System;

namespace GettingStarted.App
{
    class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello Pro Grammer TV!");
            //Console.WriteLine("Test commit");
            //Console.WriteLine("Last line");

            //NO KISS
            Console.WriteLine("NO KISS");
            int sampleNumber = 100;
            string numberString = ConvertToString(sampleNumber);
            Console.WriteLine(numberString);
            
            string ConvertToString(int number)
            {
                return number.ToString();
            }
        }
    }
}
