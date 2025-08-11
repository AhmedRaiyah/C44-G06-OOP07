namespace Session14_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Add: {Maths.Add(10, 5)}");
            Console.WriteLine($"Subtract: {Maths.Subtract(10, 5)}");
            Console.WriteLine($"Multiply: {Maths.Multiply(10, 5)}");
            Console.WriteLine($"Divide: {Maths.Divide(10, 5)}");
            Console.WriteLine($"Power: {Maths.Power(2, 3)}");
            Console.WriteLine($"Average: {Maths.Average(new double[] { 1, 2, 3, 4, 5 })}");


            Maths.ShowOperationCount();
        }
    }
}
