using System;
using System.Data.Common;
using System.Diagnostics;
using System.Text;

namespace ConsoleApp02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");
            #region Question01

            //////string productList = "";

            //////for  (int i = 1; i <= 5000; i++)
            //////{
            //////    productList += "PROD-" + i + ",";
            //////    Console.WriteLine(productList);

            //////}

            //////(a) Explain why this code is inefficient. Reference what happens in memory.

            ////because using string :Immutable - creates new object each change


            //////(b) Rewrite this code using StringBuilder to be more efficient.



            //StringBuilder productList = new StringBuilder();

            //for (int i = 1;i <= 5000; i++)
            //{
            //    productList.Append("PROD-" + i.ToString());

            //}






            ////(c) Add timing code (using Stopwatch) to both versions and report the time difference.


            //Stopwatch sw = Stopwatch.StartNew();

            //StringBuilder productList01 = new StringBuilder();

            //for (int i = 1; i <= 5000; i++)
            //{
            //    productList01.Append("PROD-" + i.ToString());

            //}

            //sw.Stop();
            //Console.WriteLine($"stringBuilder Time:{sw.ElapsedMilliseconds}ms");





            //Stopwatch sw2 = Stopwatch.StartNew();
            //string productList02 = "";

            //for (int i = 1; i <= 5000; i++)
            //{
            //    productList02 += "PROD-" + i + ",";


            //}
            //sw2.Stop();

            //Console.WriteLine($"string Time : {sw2.ElapsedMilliseconds}ms");



            #endregion



            #region Question02

            //Console.Write("Enter your age : ");
            //int age = int.Parse(Console.ReadLine());

            //Console.Write("Enter day (1 - 7) : ");
            //int day = int.Parse(Console.ReadLine());

            //Console.Write("student ID ? (yes/no) :");
            //bool studentId = Console.ReadLine() =="yes";

            //double price = 0.00;
            //string breakdown = "";

            //if (age < 5)
            //{
            //    price = 0;
            //    breakdown = "this ticket is free";

            //}
            //else if (age <= 12)
            //{
            //    price = 30;
            //}
            //else if (age <= 59)
            //{
            //    price = 50;
            //}
            //else
            //{
            //    price = 25;
            //}

            //if(age >= 5 && (day == 6 || day == 7))
            //{
            //    price += 10;
            //    breakdown += "\nWeekend surcharge +10";

            //}

            //if(studentId == true)
            //{
            //    price = price * 0.20;
            //    breakdown += "\nStudent discount 20%";
            //}


            //Console.WriteLine($"full price : {price}LE");
            //Console.WriteLine(breakdown);





            #endregion


            #region Question03

            //string fileExtension = ".pdf";

            //// (a)

            ////switch (fileExtension)
            ////{
            ////    case ".pdf":
            ////        Console.WriteLine("PDF Document");
            ////        break;
            ////    case ".docx" or ".doc":
            ////        Console.WriteLine("word Document");
            ////        break;
            ////    case ".xIsx" or ".xIs":
            ////        Console.WriteLine("Excel Spreadsheet");
            ////        break;
            ////    case ".jpg" or ".png" or ".gif":
            ////        Console.WriteLine("Image File");
            ////        break;
            ////    default:
            ////        Console.WriteLine("Unknown");
            ////        break;
            ////}







            //// (b)

            ////string fileType = fileExtension switch
            ////{
            ////    ".pdf" => "PDF Document",
            ////    ".docx" or ".doc" => "word Document",
            ////    ".xIsx" or ".xIs" => "Excel Spreadsheet",
            ////    ".jpg" or ".png" or ".gif" => "Image File",

            ////    _ => "Unknown"

            ////};
            ////Console.WriteLine(fileType);


            #endregion


            #region Question04

            //int temperature =35;

            //string weatherAdvice =
            //    temperature < 0 ? weatherAdvice = "Freezing! Stay indoors" :
            //    temperature < 15 ? weatherAdvice = "Cold. Wear a jacket" :
            //    temperature < 25 ? weatherAdvice = "Pleasant Weather" :
            //    temperature < 35 ? weatherAdvice = "Warm. Stay hydrated" : weatherAdvice = "Hot! Avoid sun exposure";

            //Console.WriteLine(weatherAdvice);


            ///* When to use each?

            //     Use ternary when:

            //    Condition is simple

            //    One-line assignment
            // */

            ///* Use if-else when:

            //    Logic is complex

            //    Multiple operations are needed

            //    Readability is important
            // */
            #endregion


            #region Question05


            // I Do not Know
            #endregion



            #region Question06


            int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };

            ////(a) Find and display all failing scores (below 50)

            //foreach (int i in scores)
            //{
            //    if (i < 50)
            //    {
            //        Console.Write(i);
            //        Console.WriteLine("  failing scores");
            //    }
            //}

            ////(b) Find the first score above 90 and stop searching immediately


            //foreach (int i in scores)
            //{
            //    if (i > 90 )
            //    {
            //        Console.Write(i);
            //        break;

            //    }
            //}

            ////(c) Calculate the class average, excluding any scores below 40(considered absent)

            //int sum = 0;
            //int count = 0;

            //foreach (int i in scores)
            //{
            //    if (i >= 40)
            //    {
            //        sum += i;
            //        count++;
            //    }
            //}
            //Console.WriteLine($"Average = {sum / count}");



            ////(d) Count how many students scored in each grade range:
            //int A = 0, B = 0, C = 0, D = 0, F = 0;
            //foreach (int i in scores)
            //{
                
            //    if (i >= 90)
            //    {
            //        A++;
            //    }
            //    else if (i >= 80)
            //    {
            //        B++;
            //    }
            //    else if(i >= 70)
            //    {
            //        C++;
            //    }
            //    else if(i >= 60)
            //    {
            //        D++;
            //    }
            //    else
            //    {
            //        F++;
            //    }
            //}

            //Console.WriteLine($"A :{A} , B :{B} , C :{C} , D :{D} , F :{F}");

            #endregion

        }
    }
}
