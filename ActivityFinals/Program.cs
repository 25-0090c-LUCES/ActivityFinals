namespace ActivityFinals
{
    internal class Program
    {
        static void Main()
        {
            Dictionary<string, string> medications = new Dictionary<string, string>();
            Stack<string> historyStack = new Stack<string>();


            Dictionary<string, string> medsdictionary = new Dictionary<string, string>()
            {
                { "bioflu", "Used for flu, clogged nose, and fever." },
                { "biogesic", "Used for headache relief and reducing fever." },
                { "vitamin c", "Used to boost your immune system." },
                { "aspirin", "Used to relieve pain and reduce swelling." },
                { "neozep", "Used for fast relief of clogged nose, runny nose, and sneezing." },
            };

            bool running = true;
            Console.Clear();

            while (running)
            {
                Console.WriteLine("=================================");
                Console.WriteLine("   MEDICATION REMINDER SYSTEM");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Add Medication Reminder");
                Console.WriteLine("2. Search for a Medication");
                Console.WriteLine("3. Remove Medication Reminder");
                Console.WriteLine("4. View All Medications");
                Console.WriteLine("5. Exit");
                Console.WriteLine("=================================");

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddMedication(medications, historyStack);
                        break;

                    case "2":

                        SearchMedication(medications, medsdictionary);
                        break;

                    case "3":
                        RemoveMedication(medications, historyStack);
                        break;

                    case "4":
                        ViewAllMedications(medications, historyStack);
                        break;

                    case "5":
                        running = false;
                        Console.Clear();
                        Console.WriteLine("Stay healthy!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("Press any key to continue.");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void AddMedication(Dictionary<string, string> medications, Stack<string> historyStack)
        {
            Console.Clear();
            Console.WriteLine("=== ADD MEDICATION REMINDER ===");

            Console.Write("Enter medication name: ");
            string medicine = Console.ReadLine().ToLower();
            if (medicine == "")
            {
                Console.WriteLine("No medication added. Returning to menu.");
                return;
            }

            Console.Write("Enter time to take it: ");
            string time = Console.ReadLine();
            if (time == "")
            {
                Console.WriteLine("No time added. Returning to menu.");
                return;
            }

            medications[medicine] = time;
            historyStack.Push(medicine);

            Console.WriteLine("Medication reminder added!");
        }

        static void SearchMedication(Dictionary<string, string> medications, Dictionary<string, string> medsdictionary)
        {
            Console.Clear();
            Console.WriteLine("=== SEARCH MEDICATION ===");

            Console.Write("Enter medication name to look up: ");
            string searchKey = Console.ReadLine().ToLower();
            if (searchKey == "")
            {
                Console.WriteLine("No medication added. Returning to menu.");
                return;
            }


            if (medications.TryGetValue(searchKey, out string time))
            {
                Console.WriteLine("[REMINDER]: Take " + searchKey + " at " + time + ".");
            }
            else
            {
                Console.WriteLine("[REMINDER]: No active reminder schedule set for " + searchKey + ".");
            }


            if (medsdictionary.TryGetValue(searchKey, out string purpose))
            {
                Console.WriteLine("[WHAT IT IS FOR]: " + purpose);
            }
            else
            {
                Console.WriteLine("[WHAT IT IS FOR]: No medical description found for this item.");
            }
        }

        static void RemoveMedication(Dictionary<string, string> medications, Stack<string> historyStack)
        {
            Console.Clear();
            Console.WriteLine("=== REMOVE MEDICATION REMINDER ===");

            if (historyStack.Count == 0)
            {
                Console.WriteLine("No medication reminder to remove.");
                return;
            }

            foreach (string medicineName in historyStack)
            {
                if (medications.ContainsKey(medicineName))
                {
                    string time = medications[medicineName];
                    Console.WriteLine("Medicine: " + medicineName + " | Time: " + time);
                }
            }

            Console.Write("Enter the exact name of the medication to remove: ");
            string targetMedicine = Console.ReadLine().ToLower();

            if (targetMedicine == "")
            {
                Console.WriteLine("No input entered. Returning to menu.");
                return;
            }

            if (medications.ContainsKey(targetMedicine))
            {
                medications.Remove(targetMedicine);

                Stack<string> tempStack = new Stack<string>();
                while (historyStack.Count > 0)
                {
                    string current = historyStack.Pop();
                    if (current != targetMedicine)
                    {
                        tempStack.Push(current);
                    }
                }
                while (tempStack.Count > 0)
                {
                    historyStack.Push(tempStack.Pop());
                }

                Console.WriteLine("Successfully removed '" + targetMedicine + "' from the list.");
            }
            else
            {
                Console.WriteLine("Medication not found. Returning to menu.");
            }
        }

        static void ViewAllMedications(Dictionary<string, string> medications, Stack<string> historyStack)
        {
            Console.Clear();
            Console.WriteLine("=== ALL MEDICATION REMINDERS ===");

            if (historyStack.Count > 0)
            {
                foreach (string medicineName in historyStack)
                {
                    string time = medications[medicineName];
                    Console.WriteLine("Medicine: " + medicineName + " | Time: " + time);
                }
            }
            else
            {
                Console.WriteLine("No reminders available.");
            }
        }
    }
}
