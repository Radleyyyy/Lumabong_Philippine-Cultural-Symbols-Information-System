using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lumabong_Philippine_Cultural_Symbols_Information_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable symbols = new Hashtable();

            symbols.Add("Pambansang Awit", "Lupang Hinirang");
            symbols.Add("Pambansang Ibon", "Philippine Eagle");
            symbols.Add("Pambansang Bulaklak", "Sampaguita");
            symbols.Add("Pambansang Bayani", "Jose Rizal");

            int choice = 0;

            do
            {
                Console.Clear();
                Console.WriteLine(" PHILIPPINE CULTURAL SYMBOLS INFORMATION SYSTEM");
                Console.WriteLine("===============================================");
                Console.WriteLine("1. Display All Cultural Symbols");
                Console.WriteLine("2. Add New Cultural Symbol");
                Console.WriteLine("3. Edit Existing Symbol");
                Console.WriteLine("4. Remove Symbol");
                Console.WriteLine("5. Search Symbol");
                Console.WriteLine("6. Exit System");
                Console.WriteLine("===============================================");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("❌ Invalid input! Enter a number.");
                    Pause();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        Console.WriteLine("=== LIST OF CULTURAL SYMBOLS ===\n");
                        if (symbols.Count == 0)
                        {
                            Console.WriteLine("No symbols found.");
                        }
                        else
                        {
                            foreach (DictionaryEntry item in symbols)
                            {
                                Console.WriteLine($"Symbol: {item.Key}");
                                Console.WriteLine($"Description: {item.Value}");
                                Console.WriteLine("--------------------------------------");
                            }
                        }
                        Pause();
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine("=== ADD NEW CULTURAL SYMBOL ===");
                        Console.Write("Enter Symbol Name: ");
                        string newSymbol = Console.ReadLine().Trim();
                        if (newSymbol == "")
                        {
                            Console.WriteLine("❌ Symbol name cannot be empty.");
                            Pause();
                            break;
                        }
                        if (symbols.ContainsKey(newSymbol))
                        {
                            Console.WriteLine("❌ Symbol already exists!");
                            Pause();
                            break;
                        }
                        Console.Write("Enter Description: ");
                        string newDesc = Console.ReadLine().Trim();
                        if (newDesc == "")
                        {
                            Console.WriteLine("❌ Description cannot be empty.");
                            Pause();
                            break;
                        }
                        symbols.Add(newSymbol, newDesc);
                        Console.WriteLine("✅ Symbol added successfully!");
                        Pause();
                        break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine("=== EDIT SYMBOL ===");
                        Console.Write("Enter Symbol Name to Edit: ");
                        string editSymbol = Console.ReadLine().Trim();
                        if (!symbols.ContainsKey(editSymbol))
                        {
                            Console.WriteLine("❌ Symbol not found!");
                            Pause();
                            break;
                        }
                        Console.WriteLine($"Current Description: {symbols[editSymbol]}");
                        Console.Write("Enter New Description: ");
                        string editDesc = Console.ReadLine().Trim();
                        if (editDesc == "")
                        {
                            Console.WriteLine("❌ Description cannot be empty.");
                            Pause();
                            break;
                        }
                        symbols[editSymbol] = editDesc;
                        Console.WriteLine("✅ Description updated successfully!");
                        Pause();
                        break;

                    case 4:
                        Console.Clear();
                        Console.WriteLine("=== REMOVE SYMBOL ===");
                        Console.Write("Enter Symbol Name to Remove: ");
                        string removeSymbol = Console.ReadLine().Trim();
                        if (!symbols.ContainsKey(removeSymbol))
                        {
                            Console.WriteLine("❌ Symbol not found!");
                        }
                        else
                        {
                            symbols.Remove(removeSymbol);
                            Console.WriteLine("✅ Symbol removed successfully!");
                        }
                        Pause();
                        break;

                    case 5:
                        Console.Clear();
                        Console.WriteLine("=== SEARCH SYMBOL ===");
                        Console.Write("Enter Symbol Name: ");
                        string searchSymbol = Console.ReadLine().Trim();
                        if (!symbols.ContainsKey(searchSymbol))
                        {
                            Console.WriteLine("❌ Symbol not found!");
                        }
                        else
                        {
                            Console.WriteLine($"Symbol: {searchSymbol}");
                            Console.WriteLine($"Description: {symbols[searchSymbol]}");
                        }
                        Pause();
                        break;

                    case 6:
                        Console.Write("Are you sure you want to exit? (Y/N): ");
                        string confirm = Console.ReadLine().Trim().ToUpper();
                        if (confirm == "Y")
                        {
                            Console.WriteLine("Exiting system... Goodbye!");
                            return;
                        }
                        break;

                    default:
                        Console.WriteLine("❌ Invalid menu option! Enter 1-6 only.");
                        Pause();
                        break;
                }

            } while (true);

            void Pause()
            {
                Console.WriteLine("\nPress ENTER to return to menu...");
                Console.ReadLine();
            }

        }
    }
}
