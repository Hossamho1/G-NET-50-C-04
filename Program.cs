using System.Diagnostics;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Linq;
using System.Transactions;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region q1
            Console.WriteLine("Strings are immutable. Each time you create or concatenate a string, a new object is created on the heap, consuming memory , opposite of stringbuilder ");

            int iterations = 50000;

            Stopwatch sw1 = Stopwatch.StartNew();

            string s = "";
            for (int i = 1; i < iterations; i++)
            {
                s += "sb" + i + ",";
            }

            sw1.Stop();
            Console.WriteLine("String time: " + sw1.ElapsedMilliseconds + " ms");


            Stopwatch sw2 = Stopwatch.StartNew();

            StringBuilder sb = new StringBuilder();
            for (int i = 1; i < iterations; i++)
            {
                sb.Append("sb").Append(i).Append(',');
            }

            sw2.Stop();
            Console.WriteLine("StringBuilder time: " + sw2.ElapsedMilliseconds + " ms");


            Console.ReadLine();
            #endregion

           
            #region q2
            int age = 0;
            bool validInput = false;



            while (!validInput)
            {
                Console.WriteLine("Enter your age: ");
                validInput = int.TryParse(Console.ReadLine(), out age);


                if (!validInput)
                {
                    Console.WriteLine("please enter valid number");

                }

            }
            int price = 0;

            if (age < 5)
            {

                Console.WriteLine($"your price is Free");
            }
            else if (age <= 12)
            {
                price = 30;

                Console.WriteLine($"your price is {price}");
            }
            else if (age <= 59)
            {
                price = 50;
                Console.WriteLine($"your price is {price}");
            }
            else
            {
                price = 25;
                Console.WriteLine($"your price is {price}");
            }
            DayOfWeek today = DateTime.Now.DayOfWeek;
            Console.WriteLine($"today is {today}");

            if (today == DayOfWeek.Friday || today == DayOfWeek.Saturday && price > 5)
            {
                price += 10;
                Console.WriteLine("today is a Weekend so we add 10 EGP to the Total  price ");
                Console.WriteLine($"Now the Total Price is {price}");


            }
            else
            {
                Console.WriteLine(price);
            }

            if (age >= 8)
            {

                Console.Write("Do you have a student ID? (yes/no): ");
                String studentInput = Console.ReadLine()!.ToUpper();
                bool isStudent = studentInput == "YES";
                if (isStudent)
                {
                    price = (int)(price * 0.8);
                    Console.WriteLine("Student discount: -20%");
                    Console.WriteLine($"now Total Price is {price}");

                }

                return;

            }

            #endregion

            #region q3

            string fileExtenstion = ".pdf";
            string fileType;

            switch (fileExtenstion)
            {


                case ".pdf":
                    fileType = "pdf Documnet ";
                    break;
                case ".docx" or ".doc":
                    fileType = "Word Documnet";
                    break;
                case ".xlsx" or ".xls":
                    fileType = "exxel spreadsheet";
                    break;
                case ".jpg" or ".png":
                    fileType = "Image File";
                    break;
                default:
                    fileType = "UnKnown File Type";
                    break;

            }
            Console.WriteLine(fileType);

            string fileTypee = fileExtenstion switch
            {
                ".pdf" => "PDF Document",
                ".docx" or ".doc" => "Word Document",
                ".xlsx" or ".xls" => "Excel Spreadsheet",
                ".jpg" or ".png" => "Image File",
                _ => "Unknown File Type"
            };


            #endregion

            #region q4
            int tempreture = 35;
            string weatherAdvice;

            weatherAdvice = (tempreture < 0 ? "Freezing stay indoors." : tempreture < 15 ? "Cold Wear jackt" : tempreture < 25 ? "pleasent weather" : tempreture < 35 ? "warm .stay hydrated" : "Hot Avoid sun exposure");
            Console.WriteLine(weatherAdvice);
            Console.WriteLine("i choose the ternary operator when the condition doesn't complex and i prefer using if condition when the condition is complex ");




            #endregion

            #region q5

            int attempts = 0;
            const int maxAttempts = 5;
            string password;
            bool isvalid = false;
            do
            {

                attempts++;


                Console.WriteLine("Enter your password");
                password = Console.ReadLine() ?? "";

                bool lenghOk = password.Length >= 8;
                bool hasUpper = password.Any(char.IsUpper);
                bool hasDigit = password.Any(char.IsDigit);
                bool noSpaces = !password.Any(char.IsWhiteSpace);
                isvalid = lenghOk && hasUpper && hasDigit && noSpaces;
                if (!isvalid)
                {
                    Console.WriteLine("Password invalid. Rules violated:");
                    if (!lenghOk)
                        Console.WriteLine("- Minimum 8 characters required.");
                    if (!noSpaces)
                        Console.WriteLine("  No spaces allowed");
                    if (!hasDigit)
                        Console.WriteLine("- At least one digit required.");
                    if (!hasUpper)
                        Console.WriteLine("- At least one uppercase letter required.");

                }
                else
                {
                    Console.WriteLine("Password accepted!");

                }
              



            }
            while (!isvalid && attempts < maxAttempts);
            if (!isvalid)
            {
                Console.WriteLine("Account locked.");

                #endregion

                #region q6
                int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
                foreach(var i in scores)
                {
                    if (i < 50)
                    {
                        Console.WriteLine($"failing scores are {i} ");
                    }

                    if(i > 90)
                    {
                        Console.WriteLine(i);
                        break;
                    }

                    double total = i + i;
                    double avg = total/scores.Length;
                    Console.WriteLine($"the agerage is {avg}");
                }
                #endregion


            }
        }
    }
}
