using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskUndoMaster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initialize the primary task list and the two history stacks
            List<string> lTask = new List<string>();
            Stack<string> stUndo = new Stack<string>();
            Stack<string> stRedo = new Stack<string>();

            PrintMessage("Welcome To Task Master", '*');

            // Main application loop
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                PrintMessage("Please choose from\nthe following options:\nFor Add Press    (1)\nFor Remove Press (2)\nFor Undo Press   (3)\nFor Redo Press   (4)\nFor End Press    (5)");
                Console.ResetColor();

                // Input validation loop to prevent crashes on invalid inputs
                int nUserChoose;
                while (!int.TryParse(Console.ReadLine(), out nUserChoose) || !(nUserChoose >= 1 && nUserChoose <= 5))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Please Enter a valid Number (1 to 5):");
                    Console.ResetColor();
                }

                // Route the user's choice to the corresponding method
                switch (nUserChoose)
                {
                    case 1:
                        AddTask(lTask, stRedo);
                        break;
                    case 2:
                        RemoveTask(lTask, stUndo, stRedo);
                        break;
                    case 3:
                        Undo(lTask, stUndo, stRedo);
                        break;
                    case 4:
                        Redo(lTask, stUndo, stRedo);
                        break;
                    case 5:
                        // Graceful exit message
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("╔══════════════════════════════════════════════════╗");
                        Console.WriteLine("║    Thank you for using our app! C#Fazza++ 😏     ║");
                        Console.WriteLine("╚══════════════════════════════════════════════════╝");
                        Console.ResetColor();
                        return;
                }
            }
        }

        // Helper method to print visual dividing lines
        static void Pattern(char pattern)
        {
            for (int i = 0; i < 25; i++)
            {
                Console.Write(pattern);
            }
            Console.WriteLine();
        }

        // Helper method to print framed header messages
        static void PrintMessage(string message, char pattern = '-')
        {
            Pattern(pattern);
            Console.WriteLine(message);
            Pattern(pattern);
        }

        // Adds a new task to the list and clears the future history (Redo Stack)
        static void AddTask(List<string> lTaskAdd, Stack<string> stRedo)
        {
            PrintMessage("Please Enter Your Task:");
            string sTask = Console.ReadLine();
            lTaskAdd.Add(sTask);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✅ '{sTask}' Added.");
            Console.ResetColor();
            Pattern('~');

            stRedo.Clear(); // Clearing Redo history because a new timeline branch has started
            Show(lTaskAdd);
        }

        // Removes the last task, saves it into the Undo Stack, and clears Redo history
        static void RemoveTask(List<string> lRemove, Stack<string> stRemove, Stack<string> stRedo)
        {
            // Guard clause to prevent operations on an empty list
            if (lRemove.Count == 0)
            {
                Console.WriteLine("❌ The list is already empty! Nothing to remove.");
                return;
            }

            string sRemove = lRemove[lRemove.Count - 1];
            stRemove.Push(sRemove); // Save to past history before deletion
            lRemove.RemoveAt(lRemove.Count - 1);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"🗑️ '{sRemove}'\nhas been removed.");
            Console.ResetColor();
            Pattern('~');

            stRedo.Clear(); // Clearing Redo history because a new timeline branch has started
            Show(lRemove);
        }

        // Reverts the last removal by moving the item back from Undo Stack to the List
        static void Undo(List<string> lUndo, Stack<string> stUndo, Stack<string> stRedo)
        {
            // Guard clause to handle empty Undo stack
            if (stUndo.Count == 0)
            {
                Console.WriteLine("❌ Nothing to Undo! The Undo stack is empty.");
                return;
            }

            string sUndo = stUndo.Pop();
            lUndo.Add(sUndo); // Put back to the live list
            stRedo.Push(sUndo); // Store in Redo stack in case the user changes their mind
            Show(lUndo);
        }

        // Reverts the last Undo operation by moving the item from Redo Stack back to Undo Stack
        static void Redo(List<string> lTask, Stack<string> stUndo, Stack<string> stRedo)
        {
            // Guard clause to handle empty Redo stack
            if (stRedo.Count == 0)
            {
                Console.WriteLine("❌ Nothing to Redo! The Redo stack is empty.");
                return;
            }

            string sRedo = stRedo.Pop();
            stUndo.Push(sRedo); // Return to past history
            lTask.RemoveAt(lTask.Count - 1); // Re-delete from live list

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"🔄 Redo Done: '{sRedo}' has been removed again.");
            Console.ResetColor();
            Show(lTask);
        }

        // Renders the current list of tasks to the terminal window beautifully
        static void Show(List<string> lShow)
        {
            Pattern('~');
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("📋 Your Current Tasks:");
            Console.ResetColor();

            foreach (string show in lShow)
            {
                Console.WriteLine($" - {show}");
            }
            Pattern('~');
        }
    }
}