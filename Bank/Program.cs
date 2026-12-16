namespace Bank;

class Program {
    static void Main(string[] args) {
        var account1 = new Account();
        while (true) {
            Console.WriteLine($"{account1.Balance}");
            account1.Deposit(decimal.Parse(Console.ReadLine()));
            Console.WriteLine($"{account1.Balance}");
        }
    }
}