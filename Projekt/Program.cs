using Projekt.Models;
using Projekt.Services;

//Create service layer
//Uses ML via MlPriorityService to calculate Prio
ITodoService todoService = new TodoService(new MlPriorityService());

//Loop to keep running untill user exits
while (true)
{
    //Show title + task list + menu
    PrintHeader();
    ShowTasks(todoService);
    PrintMenu();

    //Reads user choice and runs action - error message if wrong choice
    Console.Write("\nVälj ett alternativ: ");
    var choice = (Console.ReadLine() ?? "").Trim();

    if (string.IsNullOrWhiteSpace(choice))
        break;

    switch (choice)
    {
        case "1":
            ShowTasks(todoService);
            Pause();
            break;

        case "2":
            AddTaskFlow(todoService);
            Pause();
            break;

        case "3":
            MarkDoneFlow(todoService);
            Pause();
            break;

        case "4":
            RemoveTaskFlow(todoService);
            Pause();
            break;

        default:
            Console.WriteLine("Ogiltigt val. Försök igen.");
            Pause();
            break;
    }
}

Console.WriteLine("Avslutar...");

//----------UI-------------------------------------------------------------------

//Title formatting - set then reset color
static void PrintHeader()
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine('\t' + "~~~ Task Prioritizer ~~~");
    Console.ResetColor();
    Console.WriteLine("__________________________________________");
}

//Menu formatting
static void PrintMenu()
{
    Console.WriteLine("\n        --- MENY ---");
    Console.WriteLine("____________________________ \n");

    Console.WriteLine("(1)       Visa uppgifter");
    Console.WriteLine("(2)       Lägg till uppgift");
    Console.WriteLine("(3)       Markera som klar");
    Console.WriteLine("(4)       Ta bort uppgift");
    Console.WriteLine("(Enter)   Avsluta");
    Console.WriteLine("____________________________");

}

//Task status - change enum into user friendly text in console
static string GetStatusText(TodoStatus status)
{
    return status switch
    {
        TodoStatus.Todo => "Inte klar",
        TodoStatus.Doing => "Pågår",
        TodoStatus.Done => "Klar",
        _ => "Okänd"
    };
}

//Pause so user has chance to read
static void Pause()
{
    Console.WriteLine("\nTryck Enter för att fortsätta...");
    Console.ReadLine();
}
//-------------------------------------------------------------------------------

//--------Task Table-------------------------------------------------------------
//Function to get sorted tasks from storage
static void ShowTasks(ITodoService service)
{
    var tasks = service.GetAll();

    //If no tasks, print message
    if (tasks.Count == 0)
    {
        Console.WriteLine("\nInga uppgifter än.");
        return;
    }

    //Present info in table format
    Console.WriteLine();
    Console.WriteLine("ID | Prioritet |  Deadline  | Timmar | Svår |    Kategori     |     Titel         | Status");
    Console.WriteLine(new string('-', 94));

    //Loop:
        //Set color based on prio
        //Padding so columns align
        //Print row then reset color
    for (int i = 0; i < tasks.Count; i++)
    {
        var t = tasks[i];

        SetPriorityColor(t.Priority);

        string nr = (i + 1).ToString().PadLeft(2);
        string prio = t.Priority.ToString().PadRight(9);
        string deadline = t.DueDate.ToString("yyyy-MM-dd");
        string hours = t.EstimatedHours.ToString("  0.0 ").PadLeft(4);
        string diff = t.Difficulty.ToString("  0 ").PadLeft(3);
        string category = (t.Category ?? "").PadRight(15);
        string title = (t.Title ?? "");
        if (title.Length > 17) title = title[..14] + "...";
        title = title.PadRight(17);
        string status = GetStatusText(t.Status).PadRight(10);

        Console.WriteLine($"{nr} | {prio} | {deadline} | {hours} | {diff} | {category} | {title} | {status}");
        Console.ResetColor();
    }
}
//-------------------------------------------------------------------------------


//-----Collect input, create task + ML result------------------------------------
static void AddTaskFlow(ITodoService service)
{
    Console.WriteLine("\n--- Lägg till uppgift ---");

    string title = ReadNonEmptyString("Titel: ");
    string category = ReadNonEmptyString("Kategori (t.ex. Matte/Programmering/Svenska/Databaser): ");

    //Calculate date based on how many days the user inputs
    int daysUntilDue = ReadInt("Hur många dagar tills deadline? ", min: 0, max: 365);
    DateTime dueDate = DateTime.Today.AddDays(daysUntilDue);

    float hours = ReadFloat("Uppskattad tidsåtgång (timmar): ", min: 0.0f, max: 1000f);
    float difficulty = ReadFloat("Svårighetsgrad (1-5): ", min: 1f, max: 5f);

    //Adds info to task list
    var created = service.AddTask(title, category, dueDate, hours, difficulty);

    Console.WriteLine("\nUppgift skapad!");
    Console.Write("Predikterad prioritet: ");
    SetPriorityColor(created.Priority);
    Console.WriteLine(created.Priority);
    Console.ResetColor();
}
//-------------------------------------------------------------------------------

//--------Task flows-------------------------------------------------------------
//Mark finished
static void MarkDoneFlow(ITodoService service)
{
    Console.WriteLine("\n--- Markera som klar ---");
    var tasks = service.GetAll();

    //Checks for tasks (shows if none)
    if (tasks.Count == 0)
    {
        Console.WriteLine("Inga uppgifter att markera.");
        return;
    }

    //Finds corresponding task + marks it + prints message
    int nr = ReadInt("Ange uppgiftsnummer (#): ", 1, tasks.Count);
    var id = tasks[nr - 1].Id;

    bool ok = service.MarkDone(id);
    Console.WriteLine(ok ? "Uppgiften markerades som klar." : "Något gick fel.");
}

//Remove task
static void RemoveTaskFlow(ITodoService service)
{
    Console.WriteLine("\n--- Ta bort uppgift ---");
    var tasks = service.GetAll();

    //Checks for tasks
    if (tasks.Count == 0)
    {
        Console.WriteLine("Inga uppgifter att ta bort.");
        return;
    }

    //Finds task - remove - mess
    int nr = ReadInt("Ange uppgiftsnummer (#): ", 1, tasks.Count);
    var id = tasks[nr - 1].Id;

    bool ok = service.Remove(id);
    Console.WriteLine(ok ? "Uppgiften togs bort." : "Något gick fel.");
}
//-------------------------------------------------------------------------------


//---------Validation------------------------------------------------------------
//Makes sure user input isnt empty + message
static string ReadNonEmptyString(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var s = (Console.ReadLine() ?? "").Trim();
        if (!string.IsNullOrWhiteSpace(s))
            return s;

        Console.WriteLine("Får inte vara tomt. Försök igen.");
    }
}

//Makes sure user int input is valid + within min/max
static int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        var s = (Console.ReadLine() ?? "").Trim();

        if (int.TryParse(s, out int value) && value >= min && value <= max)
            return value;

        Console.WriteLine($"Ogiltigt värde. Ange ett heltal mellan {min} och {max}.");
    }
}

//Makes sure user float input is valid + within min/max
static float ReadFloat(string prompt, float min, float max)
{
    while (true)
    {
        Console.Write(prompt);
        var s = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

        if (float.TryParse(s, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out float value)
            && value >= min && value <= max)
            return value;

        Console.WriteLine($"Ogiltigt värde. Ange ett tal mellan {min} och {max}.");
    }
}

//Set priority colors then resets back to normal
    //High prio-red
    //Med prio-yellow
    //Low prio-green
static void SetPriorityColor(PriorityTier tier)
{
    switch (tier)
    {
        case PriorityTier.High:
            Console.ForegroundColor = ConsoleColor.Red;
            break;
        case PriorityTier.Medium:
            Console.ForegroundColor = ConsoleColor.Yellow;
            break;
        case PriorityTier.Low:
            Console.ForegroundColor = ConsoleColor.Green;
            break;
        default:
            Console.ResetColor();
            break;
    }
}