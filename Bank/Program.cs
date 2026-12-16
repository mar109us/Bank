namespace Bank;

class Program {
    static void Main(string[] args) {
        var account1 = new Account();
        Console.WriteLine($"{account1.Balance}");
        account1.Deposit(100);
        Console.WriteLine($"{account1.Balance}");
    }
}