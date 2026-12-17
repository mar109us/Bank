namespace Bank.Tests;


public class Tests {
    [Test]
    public void AccountStartZero() {
        var newAccount = new Account();
        Assert.That(newAccount.Balance, Is.EqualTo(0));
    }
    [Test]
    public void DepositWorks() {
        var newAccount = new Account();
        newAccount.Deposit(100);
        Assert.That(newAccount.Balance, Is.EqualTo(100));
    }
    [Test]
    public void WithdrawWorks() {
        var newAccount = new Account();
        newAccount.Deposit(100);
        newAccount.Withdraw(100);
        Assert.That(newAccount.Balance, Is.EqualTo(0));
    }
    [Test]
    public void DepositZero() {
        var newAccount = new Account();
        Assert.Throws<ArgumentException>(() =>                 
            newAccount.Deposit(0)); 
    }
    [Test]
    public void DepositNegativeValue() {
        var newAccount = new Account();
        Assert.Throws<ArgumentException>(() =>                 
            newAccount.Deposit(-100)); 
    }
    [Test]
    public void WithdrawZero() {
        var newAccount = new Account();
        Assert.Throws<ArgumentException>(() =>                 
            newAccount.Withdraw(0)); 
    }
    [Test]
    public void WithdrawMoreThanBalance() {
        var newAccount = new Account();
        newAccount.Deposit(100);
        Assert.Throws<InvalidOperationException>(() =>                 
            newAccount.Withdraw(200)); 
    }
}