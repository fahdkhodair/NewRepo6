namespace task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int persmall = 25;
            int perlarge = 35;
            const double tax = 0.06;
             int estimateDays = 30;
            Console.WriteLine("Estimate for carpet cleaning service");
            Console.WriteLine("enter the number of small carpets::");
            int smallCarpets = int.Parse(Console.ReadLine());
            Console.WriteLine("enter the number of large carpets::");
            int largeCarpets = int.Parse(Console.ReadLine());
            double TotalWithNoTax = (smallCarpets * persmall) + (largeCarpets * perlarge);
            Console.WriteLine($"price per small carpet: {persmall}");
            Console.WriteLine($"price per large carpet: {perlarge}");
            Console.WriteLine($"Tax:  {tax * TotalWithNoTax:C}");
            Console.WriteLine("===============================");
            Console.WriteLine($"Total estimate: {TotalWithNoTax + (tax * TotalWithNoTax):C}");
            Console.WriteLine($"This estimate is valid for {estimateDays} days");
            //Searchtask
            int X = 10;
            int Y = 20;
            Console.WriteLine($"Equation: {X} + {Y} = {X + Y:C}");
            //1.why the output of this Equation = $30.00 ?
            //The output is $30.00 because C# uses the Currency format specifier (:C) to display a number as money.
            //2.what is its benefit ?
            //The benefit of using the Currency format specifier is that it provides a standardized way to display monetary values, making
            //them easier to read and understand.
            //3. try another example with a different specifier with
            //  a screenshot of the output.
            //Let's use a different C# format specifier: Percentage (:P).
            double taxRate = 0.06;
            Console.WriteLine($"Tax Rate: {taxRate:P}");
          //  Explanation
          //- 0.06 represents 6 %.
          //- :P tells C# to format the number as a percentage.
          //- C# automatically multiplies the value by 100 and adds %.
          // - It displays two decimal places by default.

        }
    }
}
