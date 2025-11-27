using TodooList;

Utility.Print("\n══════════════════════════════════════════", ConsoleColor.DarkGray);
Utility.Print("       TODO LIST MANAGEMENT SYSTEM", ConsoleColor.Green);
Utility.Print("══════════════════════════════════════════", ConsoleColor.DarkGray);
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine(" [1] Show All Tasks");
Console.WriteLine(" [2] Add New Task");
Console.WriteLine(" [3] Update Task");
Console.WriteLine(" [4] Remove Task");
Console.WriteLine(" [5] Search Task");
Console.WriteLine(" [6] Export To Excel");
Console.WriteLine(" [0] Exit");
Console.ResetColor();

Utility.Print("══════════════════════════════════════════", ConsoleColor.DarkGray);

while (true)
{
    Console.Write(" Select an option: ");
    string choice = Console.ReadLine()!;
    Utility.Print("══════════════════════════════════════════\n", ConsoleColor.DarkGray);

    switch (choice)
    {
        case "1":
            TodoListManger.ShowAllTasks(TodoListManger.TodoItems);
            break;

        case "2":
            TodoListManger.AddToList();
            Utility.Print("Add new task selected...", ConsoleColor.Yellow);
            break;

        case "3":
            Utility.Print("Update task selected...", ConsoleColor.Yellow);
            break;

        case "4":
            Utility.Print("Remove task selected...", ConsoleColor.Yellow);
            break;

        case "5":
            Utility.Print("Search task selected...", ConsoleColor.Yellow);
            break;

        case "6":
            string filename = Console.ReadLine()!;
            TodoListManger.SaveToExcel($" Add your Path {filename}.xlsx");
            Utility.Print("Exporting to Excel...", ConsoleColor.Yellow);
            // TodoListManger.ExportToExcel("Tasks.xlsx");
            break;
        case "0":
            Utility.Print("Goodbye ", ConsoleColor.Red);
            Environment.Exit(0);
            break;

        default:
            Utility.Print(" Invalid choice, try again", ConsoleColor.Red);
            break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
    Console.Clear();
}
