namespace ActivityFinals
{
    internal class Program
    {
        static void Main()
        {
            Stack<string> medications = new Stack<string>();
            Dictionary<string, string> medicationData = new Dictionary<string, string>();

            bool running = true;
            Console.Clear();

            while (running)
            {


                Console.WriteLine("=================================");
                Console.WriteLine("   MEDICATION REMINDER SYSTEM");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Add Medication");
                Console.WriteLine("2. View Latest Medication");
                Console.WriteLine("3. Undo  Medication");
                Console.WriteLine("4. View All Medications");
                Console.WriteLine("5. Exit");
                Console.WriteLine("=================================");

                Console.Write("\nEnter choice: ");
                string choice = Console.ReadLine();


                switch (choice)
                {
                    case "1":
                        AddMedication(medications);
                        break;

                    case "2":
                        ViewLatestMedication(medications);
                        break;

                    case "3":
                        UndoMedication(medications);
                        break;

                    case "4":
                        ViewAllMedications(medications);
                        break;

                    case "5":
                        running = false;
                        Console.WriteLine("Stay healthy!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }

            }
        }
        static void AddMedication(Stack<string> medications)
        {
            Console.Clear();
            Console.WriteLine("=== ADD MEDICATION ===");

            Console.WriteLine("Enter medication name: ");
            string medicine = Console.ReadLine();
            if (medicine == "")
            {
                Console.WriteLine("No medictation added. Returning to menu.");

                return;
            }

            Console.WriteLine("Enter time to take it: ");
            string time = Console.ReadLine();
            if (time == "")
            {
                Console.WriteLine("No time added. Returning to menu.");

                return;
            }

            string reminder = "Medicine: " + medicine + " | Time: " + time;

            medications.Push(reminder);
            File.AppendAllText("reminders.txt", reminder + "\n");
            Console.WriteLine("Medication reminder added successfully!");
        }

        static void ViewLatestMedication(Stack<string> medications)
        {
            Console.Clear();
            Console.WriteLine("=== LATEST MEDICATION ===");

            if (medications.Count > 0)
            {
                Console.WriteLine(medications.Peek());
            }
            else
            {
                Console.WriteLine("No medication reminders found.");
            }
        }

        static void UndoMedication(Stack<string> medications)
        {
            Console.Clear();
            Console.WriteLine("=== REMOVE MEDICATION ===");

            if (medications.Count > 0)
            {
                Stack<string> tempStack = new Stack<string>();

                while (medications.Count > 1)
                {
                    tempStack.Push(medications.Pop());
                }

                Console.WriteLine("Removed:");
                Console.WriteLine(medications.Pop());

                while (tempStack.Count > 0)
                {
                    medications.Push(tempStack.Pop());
                }

                File.WriteAllLines("reminders.txt", medications.Reverse());


            }
            else
            {
                Console.WriteLine("No reminders to remove.");
            }
        }

        static void ViewAllMedications(Stack<string> medications)
        {
            Console.Clear();
            Console.WriteLine("=== ALL MEDICATION REMINDERS ===\n");

            if (medications.Count > 0)
            {
                foreach (string med in medications)
                {
                    Console.WriteLine(med);
                }
            }
            else
            {
                Console.WriteLine("No reminders available.");
            }
        }
    }
}
