A bank has savings accounts and checking accounts.

Both can deposit and withdraw. 

A savings account can never go below 0. 

A checking account can go down to −1000 kr. 

At month end, savings accounts earn 2% interest, and checking accounts pay a 10 kr fee.
```mermaid
classDiagram
%% Arrows: child <|-- parent ... written as Parent <|-- Child
    Account <|-- Checking
    Account <|-- Savings

    class Account {
        Balance
        MinBalance = 0
        
        Deposit()
        Withdraw()
        MonthEnd()
    }

    class Checking {
        MonthlyFee = 10
        MinBalance = -1000
        MonthEnd()
    }

    class Savings {
        Interest = 2%
        MonthEnd()
    }
```

