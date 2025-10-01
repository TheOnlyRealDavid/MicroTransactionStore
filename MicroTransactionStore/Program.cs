int playerMoney = 100;

while (playerMoney > 0)
{
    Console.WriteLine($"Du har {playerMoney} kronor kvar");


    Console.WriteLine("Vad vill du köpa?");
    Console.WriteLine("1. Oxfile med bea (25kr)");
    Console.WriteLine("2. RTX 5090 (50kr)");
    Console.WriteLine("3. Honda civic (75kr)");

    string WhatToBuy = "";
    while (WhatToBuy != "1" && WhatToBuy != "2" && WhatToBuy != "3")
    {
        WhatToBuy = Console.ReadLine();
    }

    int pricePerUnit = 0;

    if (WhatToBuy == "1")
    {
        pricePerUnit = 25;
    }
    else if (WhatToBuy == "2")
    {
        pricePerUnit = 50;
    }
    else if (WhatToBuy == "3")
    {
        pricePerUnit = 75;
    }

    Console.WriteLine("Hur många vill du köpa?");
    int numToBuy = 0;
    while (numToBuy == 0)
    {
        string num = Console.ReadLine();
        bool success = int.TryParse(num, out numToBuy);
        if (success == false)
        {
            Console.WriteLine("Du måste skriva en siffra!");
        }
    }
    
 int finalCost = pricePerUnit * numToBuy;

    if (finalCost <= playerMoney)
    {
        Console.WriteLine("Ja, det går bra.");
        playerMoney -= finalCost;
    }
    else
    {
        Console.WriteLine("Nej, det har du inte råd med!");
    }
}

Console.WriteLine("Nu har du slut på pengar!");
Console.WriteLine("Tryck på ENTER för att avsluta");
Console.ReadLine();
