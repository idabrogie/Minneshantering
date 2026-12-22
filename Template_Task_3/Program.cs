using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    { 
        SeedProducts();

        bool running = true;

       do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while(running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        products["SAFT"] = new Product("SAFT", "Saft", 10.00m, 30);
        products["BANAN"] = new Product("BANAN", "Banan", 5.00m, 150);
        products["ÄPPLE"] = new Product("ÄPPLE", "Äpple", 5.00m, 50);
        products["BULLE"] = new Product("BULLE", "Kanelbulle", 25.00m, 100);
        products["LUSSEKATT"] = new Product("LUSSEKATT", "Lussekatt", 35.00m, 75);
        products["PEPPARKAKA"] = new Product("PEPPARKAKA", "Pepparkaka", 10.00m, 150);
        products["SOCKERVADD"] = new Product("SOCKERVADD", "Sockervadd", 30.00m, 45);
        products["GLÖGG"] = new Product("GLÖGG", "Glögg", 20.00m, 50);
        products["KÄRLEKSMUMS"] = new Product("KÄRLEKSMUMS", "Kärleksmums", 35.00m, 50);
        products["PEPPARKAKSHUS"] = new Product("PEPPARKAKSHUS", "Pepparkakshus", 115.00m, 25);
     }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");

        decimal stockworth = 0;
        foreach (var key in products.Keys)
        {
            Console.WriteLine(products[key].ToString());
            stockworth += products[key].Price * products[key].Stock;
        }



        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine("Svar: Det ger en enkel uppslagning för varje produkt");
    }

    static void FindProduct()
    {
        // Hämta produktens code
        string productCode = InputHelpers.ReadString("Ange produktkod:");
        // Gör koden till stora bokstäver med .ToUpper()
        productCode = productCode.ToUpper();
        Product product;

        // Slå upp produkten med TryGetValue
        if (products.TryGetValue(productCode, out product))
        {
            // Om produkten finns, skriv ut den.
            Console.WriteLine(product.ToString());
        }
        else
        {
            // Om produkten saknas, skriv ett felmeddelande.
            Console.WriteLine($"Ingen produkt med produkt kod: {productCode}");
        }

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("Svar: TryGetValue hanterar att nyckeln inte finns i dictionaryn utan att krascha. Uppslag med ogilitg nycket ger en krasch.");
    }

    static void AddProduct()
    {
        string newProductCode = InputHelpers.ReadString("Ange ny prduktkod:"); 
        newProductCode = newProductCode.ToUpper();

        if (products.TryGetValue(newProductCode, out Product existingProduct))
        {
            Console.WriteLine("En produkt med denna kod finns redan, välj en annan kod.");
            return;
        }

        string newProductName = InputHelpers.ReadString("Ange produktnamn:");
        decimal newProductPrice = InputHelpers.ReadDecimal("Ange pris:");
        int newProductInStock = InputHelpers.ReadInt("Ange lagersaldo:");

        Product newProduct = new Product(newProductCode, newProductName, newProductPrice, newProductInStock);
        products.Add(newProductCode, newProduct);

        logMessages.Add($"New product with code {newProductCode} was added.");

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine($"Svar: nyckeln är {newProductCode} och värdet är:{Environment.NewLine}{products[newProductCode]}");
    }

    static void ChangeStock()
    {
        string productCode = InputHelpers.ReadString("Ange productkod:").ToUpper();
        if (products.TryGetValue(productCode, out Product product))
        {
            int stock = product.Stock;
            int newStock = InputHelpers.ReadInt("Ange nytt lagersaldo:");
            if (newStock > 0)
            {
                product.Stock = newStock;
            }
            else
            {
                Console.WriteLine("Ogiltigt värde på nytt lagersaldo.");
                return;
            }
            Console.WriteLine(product.ToString());
            logMessages.Add($"Update {productCode} with new in stock to {newStock}");
        }
    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {

        Dictionary<string, int> prices = new Dictionary<string, int>
        {
            { "KAF", 15 },
            { "TE", 15 },
            { "BUL",18 },
            { "MCK", 35 }
        };

        if (prices.TryGetValue(code, out int price))
        {
            return price;
        }

        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        Console.WriteLine("Svar: en dictionary-lösning är snabbare att slå i eftersom den inte behöver gå igenom alla fall och jämföra för att hitta rätt.");

        return -1;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {        
        string newCustomerName = InputHelpers.ReadString("Ange namn på kund:");
        Customer newCustomer = new Customer(newCustomerName);
        customerQueue.Enqueue(newCustomer);
        string logMessage = $"Ny kund {newCustomer.ToString()} har lagts till med köplats {customerQueue.Count}";
        Console.WriteLine(logMessage);
        logMessages.Add(logMessage);

        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine("Svar: FIFO betyder first in first out");
    }

    static void ServeNextCustomer()
    {
        if (customerQueue.Count < 1)
        {
            Console.WriteLine("Kön är tom.");
            return;
        }

        Customer customer = customerQueue.Dequeue();
        string logMessage = $"{customer} belv betjänad.";
        Console.WriteLine(logMessage);
        logMessages.Add(logMessage);
        
        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("Svar: En kö passar bättre än stack här eftersom kön tar First In First Out. dvs den som kommer först blir betjänad först.");
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        if (customerQueue.Count < 1)
        {
            Console.WriteLine("Kön är tom.");
            return;
        }

        int counter = 0;
        foreach (var customer in customerQueue)
        {
            Console.WriteLine($"{++counter}. {customer}");

        }        
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {

        if (customerQueue.Count < 1)
        {
            Console.WriteLine("Kön är tom.");
            return;
        }

        Customer customer = customerQueue.Peek();
        string productCode = InputHelpers.ReadString("Ange produktkod:").ToUpper();

        if (products.TryGetValue(productCode, out Product product))
        {
            if (!(product.Stock > 0))
            {
                Console.WriteLine($"{product.Name} är slut på lager.");
                return;
            }
            int newStock = product.Stock;
            newStock--;
            product.Stock = newStock;
            Sale sale = new Sale(product.Code, product.Name, product.Price, customer.Name);
            saleHistory.Push(sale);

            logMessages.Add($"{sale}");
        }

        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        Console.WriteLine("Kunden ska tas bort från kön när kunden har handlat klart.");

        // Fråga:
        // Varför sparar vi försäljningar i en Stack?
        Console.WriteLine("Svar: vi sparar försäljingnar i en stack för att kunna ångra senaste köpet.");
    }

    static void UndoLastSale()
    {
        if (saleHistory.Count < 1)
        {
            Console.WriteLine("Inga köpta varor.");
            return;
        }

        Sale returnSale = saleHistory.Pop();
        Product product = products[returnSale.ProductCode];
        int newStock = product.Stock;
        newStock++; 
        product.Stock = newStock;

        logMessages.Add($"{returnSale.ProductCode} returnerade {returnSale.ProductName} för {returnSale.Price}");

        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("Svar: LIFO betyder: Last in first out");
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");

        string text = InputHelpers.ReadString("Ange en text:");
        char[] characters = text.ToCharArray();

        foreach (var item in characters.Reverse())
        {
            Console.Write(item);
        }
        Console.WriteLine();
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        if (!(logMessages.Count() > 0))
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
        }

        foreach (var log in logMessages)
        {
            Console.WriteLine(log);
        }

        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("Svar: för att vi endast behöver håll ordning på vilket objekt som las till i vilken ordning.");
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        shoppingList.Remove("Ost");
        PrintListInfo(shoppingList, "Efter Remove");

        List<string> productToShop = new List<string> { "Havremjölk", "Fisk-ish-pinnar", "Fejkon", "Kålrot" };

        for (int i = 0; i < productToShop.Count; i++)
        {
            shoppingList.Add(productToShop[i]);
        }

        Console.WriteLine("Slutlig shoppinglista:");
        foreach (string shoppingItem in shoppingList)
        {
            Console.WriteLine(shoppingItem);
        }

        PrintListInfo(shoppingList, "Efter ytterligare 4 produkter att shoppa");


        // Fråga 1:
        // Vad betyder Count?
        Console.WriteLine("Svar 1: Count betyder antal objekt i listan");

        // Fråga 2:
        // Vad betyder Capacity?
        Console.WriteLine("Svar 2: Capacity visar hur många objekt listan kan lagra.");

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        Console.WriteLine("Svar 3: Capacity ökar med antal byte i steg om fyra. Den ökar när den har behov av det.");

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine("Svar 4: Capacity minskar inte när object tas bort.");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

        // TODO:
        // Skriv ut alla veckodagar med en for-loop.
        // Tips: använd weekdays.Length för att veta hur många element det finns.

        // TODO:
        // Skriv ut alla veckodagar med foreach.

        Console.WriteLine("TODO: Implementera utskrifter i ArrayLab.");

        // Fråga 1:
        // När passar en array bättre än en List?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        //ToDo: Skriv koden för CountWords
        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        // TODO:
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }

        
    }

    static bool CheckParentheses(string text)
    {
        // TODO:
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        // Tips Stack:
        // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
        // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
        //
        // Fråga:
        // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");

        return false;
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5: TODO - skriv ditt svar här");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6: TODO - skriv ditt svar här");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7: TODO - skriv ditt svar här");
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
