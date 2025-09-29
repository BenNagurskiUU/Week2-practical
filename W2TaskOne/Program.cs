Main();

static void PrintMenu()
{
    Console.WriteLine("Please enter a valid option from below:");
    Console.WriteLine("1. Hello in French?");
    Console.WriteLine("2. Hello in Spanish?");
    Console.WriteLine("3. Hello in German?");
    Console.WriteLine("4. Hello in Italian?");
    Console.WriteLine("0. Exit application");
}

static int GetOption()
{
    int ans;
    do
    {
        ans = Convert.ToInt32(Console.ReadLine());
    } while (ans < 0 || ans > 4);

    return ans;
}

static void GetMessage(int lang)
{
    switch (lang)
    {
        case 0:
            Console.WriteLine("Goodbye");
            break;

        case 1: 
            Console.WriteLine("Bonjour");
            break;

        case 2:
            Console.WriteLine("Ola");
            break;

        case 3:
            Console.WriteLine("Hallo");
            break;

        case 4:
            Console.WriteLine("Ciao");
            break;

        default:
            Console.WriteLine("Language not found");
            break;
    }
}

void Main()
{
    PrintMenu();
    try
    {
        GetOption();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Please enter a number from 0 - 4");
    }
    finally
    {
        GetMessage(GetOption());
    }
}