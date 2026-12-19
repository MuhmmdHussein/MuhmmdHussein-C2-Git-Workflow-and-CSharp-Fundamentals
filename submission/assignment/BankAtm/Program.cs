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