// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;
            string answer;
            int result;

            Console.WriteLine("Hello welcome to the calculator hehe!!!");
            Console.WriteLine("Please input the first number you want to use to calculate::");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the second number you want to calculate the second");
            num2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Your first number is::"+num1);
            Console.WriteLine("Your second number is::" + num2);
            Console.WriteLine("Write 'a' for addition, 's' for subtraction , 'm' for multiplication, 'd' for division");
            answer = Console.ReadLine();
            if (answer == "a")
            {
                result = num1 + num2;
            }
            else if (answer == "s")
            {
                result = num1 - num2;
            }
            else if (answer == "m")
            {
                result = num1 * num2;
            }

            else if (answer == "d")
            {
                result = num1 / num2;
            }
            else
            {
                Console.WriteLine("Please give a valid input");
                result = 0;
            }
            Console.WriteLine("Your result is::"+result);
            Console.WriteLine("Thank you for using the calculator");
            Console.ReadLine();

        }
    }
}
