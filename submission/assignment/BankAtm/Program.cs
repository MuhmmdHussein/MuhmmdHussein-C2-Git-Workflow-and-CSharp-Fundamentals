string pin = "1234";
int triesLeft = 3;
bool isAuthenticated = false;
decimal dailyWithdrawn = 0;
const decimal minWithdraw = 100;
const decimal maxWithdraw = 5000;
const decimal dailyLimit = 10000;
int notes200 = 20;
int notes100 = 30;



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

        if (amt < minWithdraw)
        {
            Console.WriteLine("Min is 100 EGP.");
            continue;
        }

        if (amt > maxWithdraw)
        {
            Console.WriteLine("Max per withdrawal is 5000 EGP.");
            continue;
        }

        if (amt % 100 != 0)
        {
            Console.WriteLine("Must be a multiple of 100.");
            continue;
        }

        if (amt > balance)
        {
            Console.WriteLine("Not enough balance.");
            continue;
        }

        decimal leftToday = dailyLimit - dailyWithdrawn;
        if (amt > leftToday)
        {
            Console.WriteLine($"Daily limit reached. Left today: {leftToday:F2}");
            continue;
        }

        int need = (int)amt;
        int take200 = need / 200;
        if (take200 > notes200)
            take200 = notes200;

        int rest = need - (take200 * 200);
        int take100 = rest / 100;

        if (take100 > notes100 || (take200 * 200 + take100 * 100) != need)
        {
            Console.WriteLine("Can't give exact notes.");
            continue;
        }

        notes200 -= take200;
        notes100 -= take100;
        dailyWithdrawn += amt;
        balance -= amt;

        Console.WriteLine($"Dispensed: {take200} x 200, {take100} x 100");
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