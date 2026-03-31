using hometaskinterface.Models;

class Program
{
    static void Main(string[] args)
    {
        User user1 = new User("Yusif Kerimov", "yusif@mail.com", "Abs1234");
        user1.ShowInfo();

        Console.WriteLine("---------------");

        User user2 = new User("Nazim Aliyev", "Nazim@mail.com", "test");
        user2.ShowInfo();
    }
}

