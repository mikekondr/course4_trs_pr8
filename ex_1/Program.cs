namespace ex_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Метод виконується синхронно");
            int result = ComplexCalculation();
            Console.WriteLine(result); // 116
            Console.WriteLine("Продовжується робота методу Main");
            Console.WriteLine("\nДля продовження натисніть Enter");
            Console.ReadLine();

            Console.WriteLine("Метод виконується асинхронно");
            Test();
            Console.WriteLine("Продовжується робота методу Main");
            Console.ReadLine();
        }
        
        static async void Test()
        {
            int result = await ComplexCalculationAsync();
            Console.WriteLine(result);
        }
        
        static Task<int> ComplexCalculationAsync()
        {
            return Task.Run(() => ComplexCalculation());
        }
        
        static int ComplexCalculation()
        {
            double x = 2;
            for (int i = 1; i < 100000000; i++)
                x += Math.Sqrt(x) / i;
            return (int)x;
        }
    }
}
