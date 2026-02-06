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
            Console.WriteLine("Hello, World!");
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

        }
    }
}
