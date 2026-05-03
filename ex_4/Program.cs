namespace ex_4
{
    class Repository
    {
        string[] data = { "Tom", "Sam", "Kate", "Alice", "Bob" };

        public async IAsyncEnumerable<string> GetDataAsync()
        {
            for (int i = 0; i < data.Length; i++)
            {
                Console.WriteLine($"Отримуємо {i + 1} елемент");
                await Task.Delay(500);
                yield return data[i];
            }
        }
    }

    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Repository repo = new Repository();
            IAsyncEnumerable<string> data = repo.GetDataAsync();
            await foreach (var name in data)
            {
                Console.WriteLine(name);
            }
        }
    }
}