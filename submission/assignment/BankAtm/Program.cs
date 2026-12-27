string pin = "1234";
int triesLeft = 3;
bool isAuthenticated = false;
decimal dailyWithdrawn = 0;
const decimal minWithdraw = 100;
const decimal maxWithdraw = 5000;
const decimal dailyLimit = 10000;
int notes200 = 20;
int notes100 = 30;



const decimal maxDeposit = 20000;
decimal openingBalance = 15000;
decimal balance = openingBalance;
decimal totalDeposited = 0;
decimal totalWithdrawn = 0;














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
        Console.Write("How many banknotes: ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Invalid count.");
            continue;
        }

        decimal accepted = 0;
        int added200 = 0;
        int added100 = 0;

        for (int i = 1; i <= count; i++)
        {
            Console.Write($"Note {i}: ");
            string rawNote = (Console.ReadLine() ?? "").Trim();

            if (rawNote == "200")
            {
                if (accepted + 200 > maxDeposit)
                {
                    Console.WriteLine("Deposit limit reached, stopping.");
                    break;
                }

                accepted += 200;
                added200++;
            }
            else if (rawNote == "100")
            {
                if (accepted + 100 > maxDeposit)
                {
                    Console.WriteLine("Deposit limit reached, stopping.");
                    break;
                }

                accepted += 100;
                added100++;
            }
            else
            {
                Console.WriteLine("Rejected note.");
            }
        }

        if (accepted == 0)
        {
            Console.WriteLine("No deposit was made.");
            continue;
        }

        balance += accepted;
        notes200 += added200;
        notes100 += added100;
        totalDeposited += accepted;

        Console.WriteLine($"Accepted: {accepted:F2} EGP");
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
        totalWithdrawn += amt;

        Console.WriteLine($"Dispensed: {take200} x 200, {take100} x 100");
        Console.WriteLine($"Done. Balance: {balance:F2}");
    }
    else if (choice == "4")
    {
        string status = balance > openingBalance
            ? "Increased"
            : balance < openingBalance
                ? "Decreased"
                : "Unchanged";

        Console.WriteLine();
        Console.WriteLine("===== SESSION SUMMARY =====");
        Console.WriteLine($"Opening balance : {openingBalance:N2} EGP");
        Console.WriteLine($"Total withdrawn : {totalWithdrawn:N2} EGP");
        Console.WriteLine($"Total deposited : {totalDeposited:N2} EGP");
        Console.WriteLine($"Final balance   : {balance:N2} EGP");
        Console.WriteLine($"Balance status  : {status}");
        break;
    }
}