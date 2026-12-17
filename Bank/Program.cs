namespace Bank;

class Program {
    static void Main(string[] args) {
        var account1 = new Account();
        while (true) {
            MainMenu();
        }

        void ClearScreen() {
            Console.WriteLine("\u001b[H\u001b[2J\u001b[3J");
            Console.SetCursorPosition(0,0);
            Console.WriteLine($"Balance: {account1.Balance}");
        }
        void MainMenu() {
            ClearScreen();
            Console.WriteLine("Q: Deposit | W: Withdraw");
            ConsoleKeyInfo options = Console.ReadKey();
            if (options.Key == ConsoleKey.Q) {
                DepositMenu();
            }
            if (options.Key == ConsoleKey.W) {
                WithdrawMenu();
            }
        }

        void DepositMenu() {
            ClearScreen();
            Console.WriteLine("DEPOSIT");
            Console.Write("Amount: ");
            account1.Deposit(decimal.Parse(Console.ReadLine()));
        }
        void WithdrawMenu() {
            ClearScreen();
            Console.WriteLine("WITHDRAW");
            Console.Write("Amount: ");
            account1.Withdraw(decimal.Parse(Console.ReadLine()));
        }
    }
}