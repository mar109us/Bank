namespace Bank;

public class Account {
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount) {
        if (amount <= 0) {
            throw new ArgumentException("Tried to deposit 0 or negative number");
        }
        Balance += amount;
    }
}