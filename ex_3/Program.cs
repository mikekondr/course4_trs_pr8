namespace ex_3
{
    internal class Program
    {
        record class Person(string Name, int Age);
        
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Person person = await GetPersonAsync("Tom", 20);
            Console.WriteLine(person.Name);
            // Tom
            Console.WriteLine(person.Age);
            // 20
        }

        static async Task<Person> GetPersonAsync(string name, int age)
        {
            await Task.Delay(0);
            return new Person(name, age);
        }
    }
}