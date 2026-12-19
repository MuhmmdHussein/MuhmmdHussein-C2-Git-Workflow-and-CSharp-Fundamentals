string pin = "1234";
int triesLeft = 3;
bool isAuthenticated = false;

while (triesLeft > 0)
{
    Console.Write("PIN: ");
    string input = (Console.ReadLine() ?? "").Trim();

    if (input == pin)
    {
        isAuthenticated = true;
        break;
    }

    triesLeft--;
    if (triesLeft > 0)
        Console.WriteLine($"Wrong PIN, {triesLeft} left.");
}

if (!isAuthenticated)
{
    Console.WriteLine("Card locked.");
    return;
}

Console.WriteLine("Logged in.");








decimal balance = 15000;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Balance");
    Console.WriteLine("2 - Deposit");
    Console.WriteLine("3 - Withdraw");
    Console.WriteLine("4 - Exit");
    Console.Write("Choice: ");

    string choice = (Console.ReadLine() ?? "").Trim();

    if (choice == "1")
    {
        Console.WriteLine($"Balance: {balance:F2}");
    }
    else if (choice == "2")
    {
        Console.Write("Amount: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal amt) || amt <= 0)
        {
            Console.WriteLine("Invalid amount.");
            continue;
        }

        balance += amt;
        Console.WriteLine($"Done. Balance: {balance:F2}");
    }
    else if (choice == "3")
    {
        Console.Write("Amount: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal amt) || amt <= 0)
        {
            Console.WriteLine("Invalid amount.");
            continue;
        }

        if (amt > balance)
        {
            Console.WriteLine("Not enough balance.");
            continue;
        }

        balance -= amt;
        Console.WriteLine($"Done. Balance: {balance:F2}");
    }
    else if (choice == "4")
    {
        Console.WriteLine("Bye.");
        break;
    }
    else
    {
        Console.WriteLine("Bad choice.");
    }
}