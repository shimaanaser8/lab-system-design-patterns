        using Project_Laboratory_DP.IteratorDesignPatttern;
        using Project_Laboratory_DP.ProxyDesignPattern.contexts;
        using Project_Laboratory_DP.ProxyDesignPattern.Interfeces;
        using Project_Laboratory_DP.SingletonDesignPattern;
        using Project_Laboratory_DP.StateDesignPattern;
        using Project_Laboratory_DP.StrategyDesignPattern.BankCard;
        using Project_Laboratory_DP.StrategyDesignPattern.context;
        using Project_Laboratory_DP.StrategyDesignPattern.PaymentTypes;
        using System;
        using System.Collections.Generic;
        using System.Linq;
        using System.Text;
        using System.Threading.Tasks;

        namespace Project_Laboratory_DP
        {
        internal class Program
        {
        static void Main(string[] args)
        {

            // Singleton: Database
            Singleton_Database_Connection db = Singleton_Database_Connection.GetInstance();
            db.Query("SELECT * FROM Tests");

            // Test Collection
            TestCollection testCollection = new TestCollection();

            // Proxy for test results
            ITestResult testResultProxy = null;

            // Payment context
            PaymentContext paymentContext = new PaymentContext();
            BankCardsContext bankCardsContext = new BankCardsContext();

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("                         ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                Console.WriteLine("                         ~~~      Medical Lab Management System    ~~~");
                Console.WriteLine("                         ~~~            1. Add New Test            ~~~");
                Console.WriteLine("                         ~~~            2. View All Tests          ~~~");
                Console.WriteLine("                         ~~~            3. Change Test State       ~~~");
                Console.WriteLine("                         ~~~            4. View Test Results       ~~~");
                Console.WriteLine("                         ~~~            5. Payment                 ~~~");
                Console.WriteLine("                         ~~~            6. Exit                    ~~~");
                Console.WriteLine("                         ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                

                int choice; bool flag;
                do
                {
                    Console.Write("Please Enter Your Choice : ");


                    flag = int.TryParse(Console.ReadLine(), out choice);
                    Console.WriteLine();

                }
                while (flag == false || choice <= 0);


                switch (choice)
                {
                    case 1:
                        int Number;
                        Console.Write("Enter the Number of tests need to add: ");
                        Number= int.Parse(Console.ReadLine());
                        for (int i = 0; i < Number; i++)
                        {
                            Console.WriteLine();
                            Console.Write("Enter Test Name: ");
                            string testName = Console.ReadLine();
                            testCollection.AddTest(new Test(testName));
                        }
                        Console.WriteLine();
                        Console.WriteLine("Tests added successfully.");
                        break;

                    case 2:
                       
                        if (testCollection.Count() > 0)
                        {
                            Console.WriteLine("=== List of Tests ===");
                            foreach (var test in testCollection)
                            {
                                Console.WriteLine($"- {test.Name} (Current State: {test.State.GetType().Name})");
                            }
                        }
                        else
                        { Console.WriteLine("No Tests In The List"); }    
                        break;

                    case 3:
                        Console.Write("Enter the test name to change its state: ");
                        string testToChange = Console.ReadLine();
                        foreach (var test in testCollection)
                        {
                            if (test.Name.Equals(testToChange, StringComparison.OrdinalIgnoreCase))
                            {
                                test.NextState();
                                Console.WriteLine($"Test '{test.Name}' state has been updated.");
                                break;
                            }
                        }
                        break;

                    case 4:
                        Console.Write("Enter patient name to view results: ");
                        string patientName = Console.ReadLine();
                        testResultProxy = new Proxy_Access_Results(patientName);
                        testResultProxy.Display();
                        break;

                    case 5:
                        Console.WriteLine("Choose Payment Method:");
                        Console.WriteLine();
                        Console.WriteLine("  ============================================");
                        Console.WriteLine("  ============================================");
                        Console.WriteLine();
                        Console.WriteLine("******************** 1. Cash ********************");
                        Console.WriteLine("******************** 2. Mobile ******************");

                        Console.WriteLine("******************** 3. Bank Cards *************");
                        Console.WriteLine();

                        Console.WriteLine("  ============================================");
                        Console.WriteLine("  ============================================");


                        
                        int paymentChoice; bool Flag;
                        do
                        {
                            Console.Write("Please Enter Your Choice : ");


                            Flag = int.TryParse(Console.ReadLine(), out paymentChoice);
                            Console.WriteLine();

                        }
                        while (Flag == false || paymentChoice <= 0);
                        Console.Write("Enter the amount to pay: ");

                        double amount = Convert.ToDouble(Console.ReadLine());

                        switch (paymentChoice)
                        {
                            case 1:
                                paymentContext.SetPaymentStrategy(new CashPayment());
                                Console.WriteLine();
                                break;
                            case 2:
                                    paymentContext.SetPaymentStrategy(new MobilePayment());
                                    Console.WriteLine();


                           

                                break;
                            case 3:
                                        Console.WriteLine("Choose Payment Method:");
                                        Console.WriteLine();
                                        Console.WriteLine("    ============================================");
                                        Console.WriteLine("    ============================================");
                                        Console.WriteLine();
                                        Console.WriteLine("   ***************** 1. Debit   Card *************   ");
                                        Console.WriteLine("   ***************** 2. Credit  Card *************   ");
                                        Console.WriteLine("   ***************** 3. Prepaid Card *************   ");
                                        Console.WriteLine();

                                        Console.WriteLine("    ============================================");
                                        Console.WriteLine("    ============================================");


                                        int typeCard; bool _Flag;
                                        do
                                        {
                                            Console.Write("Please Enter Your Choice : ");


                                            _Flag = int.TryParse(Console.ReadLine(), out typeCard);
                                            Console.WriteLine();

                                        }
                                        while (_Flag == false || typeCard <= 0);

                                        switch (typeCard)

                                        {

                                            case 1:

                                                bankCardsContext.SetBanlCardStrategy(new DebitCards());
                                                break;

                                            case 2:
                                                bankCardsContext.SetBanlCardStrategy(new CreditCards());


                                                break;
                                            case 3:
                                                bankCardsContext.SetBanlCardStrategy(new PrepaidCards());

                                                break;
                                            default:
                                                Console.WriteLine("Invailed Choice ");
                                        continue;

                                        }
                                bankCardsContext.Pay(amount);





                                Console.WriteLine();

                                        break;
                            default:
                                Console.WriteLine("Invalid choice.");
                                continue;
                        }
                       

                        paymentContext.Pay(amount);
                        
                        break;

                    case 6:
                        running = false;
                        Console.WriteLine("Thank you for using the system. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }

                if (running) 
                {
                    Console.Write("\nDo you want to return to the main menu? (yes/no): ");
                    string returnChoice = Console.ReadLine().ToLower();

                    if (returnChoice == "no" || returnChoice == "n")
                    {
                        running = false;
                        Console.WriteLine("Thank you for using the system. Goodbye!");
                    }
                }
            }
        }
        }
        }
