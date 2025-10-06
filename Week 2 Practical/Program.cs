
Main();
void Main() {
    PrintMenu();
    GetMessage();
}
void PrintMenu()
{
    Console.WriteLine("Please enter a valid option from below:");
    Console.WriteLine("1. Hello in French?");
    Console.WriteLine("2. Hello in Spanish");
    Console.WriteLine("3. Hello in German");
    Console.WriteLine("4. Hello in Italian");
    Console.WriteLine("0. Exit application.");

}

static int InputOption()
{
    while (true)
    try
    {
        
        int option = Convert.ToInt32(Console.ReadLine());
        return option;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}. Try again with numbers between 1-4.");
        
    }
    
}

void GetMessage()
{
    int option = InputOption();
    switch (option)
    {
        case 1:
            Console.WriteLine("Bonjour");
            break;
        case 2: 
            Console.WriteLine("Hola");
            break;
        case 3: 
            Console.WriteLine("Hallo");
            break;
        case 4: 
            Console.WriteLine("Ciao");
            break;
        default:
            Console.WriteLine("Please enter a valid number between 1-4");
            break;
     
    }
}


