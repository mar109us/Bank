namespace Bank;

public class Account {
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount) {
        if (amount <= 0) {
            throw new ArgumentException("Tried to deposit 0 or negative number");
        }
        Balance += amount;
    }
    public void Withdraw(decimal amount) {
        if (amount <= 0) {
            throw new ArgumentException("Tried to withdraw 0 or negative number");
        }
        if (amount > Balance) {
            throw new InvalidOperationException("Can't deposit more than balance");
        }
        Balance -= amount;
    }
}