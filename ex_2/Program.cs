namespace ex_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Метод виконується асинхронно");
            DisplayResultAsync();
            for (int i = 0; i < 5; i++)
                Console.WriteLine("Продовжується робота методу Main " + i);
        }

        static async void DisplayResultAsync()
        {
            int num = 3;
            int result = await AsyncMethod(num);
            Console.WriteLine("Асинхронний метод повертає результат: {0}", result);
        }

        static Task<int> AsyncMethod(int x)
        {
            int result = 2;
            return Task.Run(() => {
                result *= x;
                return result;
            });
        }
    }
}
