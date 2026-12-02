using System;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
var projectPath = Path.GetFullPath(Path.Combine(baseDirectory, @"..\..\..\"));

var clazz = (Type)null;

//to test the puzzles.
const int SELECTED_DAY = -1;
const int SELECTED_PART = -1;

while (true)
{
    Console.Clear();

    Console.WriteLine("=========================== AoC 2026 ===========================");
    Console.WriteLine();

    Console.Write("-> Select day (1-12): ");

    string input;

    if (clazz == null)
    {
        input = SELECTED_DAY > 0 ? SELECTED_DAY.ToString() : Console.ReadLine();

        if (input.Contains('q') == true)
        {
            Console.WriteLine("\n-> Exiting... See you next time!\n");
            break;
        }

        if (!int.TryParse(input, out var day) || day < 1 || day > 12)
        {
            Console.WriteLine("-> Invalid input. Please, enter a number between 1 and 12. Press any key to return to day selection.");
            Console.ReadKey();
            continue;
        }

        clazz = Type.GetType($"AoC.Day{day}.Solution");

        if (clazz == null || clazz.Namespace == null)
        {
            clazz = null;

            Console.WriteLine("-> Day not yet implemented. Press any key to return to day selection.");
            Console.ReadKey();
            continue;
        }
    }

    var instance = Activator.CreateInstance(clazz);

    Console.Write("-> Select part (1 or 2): ");

    input = SELECTED_PART > 0 ? SELECTED_PART.ToString() : Console.ReadLine();

    if (input != null)
    {
        if (input.Contains('q'))
        {
            Console.WriteLine("\n-> Exiting... See you next time!\n");
            break;
        }
        else if (input.Contains('d'))
        {
            clazz = null;
            continue;
        }
    }

    if (!int.TryParse(input, out var part) || (part != 1 && part != 2))
    {
        Console.WriteLine("-> Invalid input. Please, enter 1 or 2. Press any key to return to part selection.");
        Console.ReadKey();
        continue;
    }

    var method = clazz.GetMethod($"Part{part}");

    if (method == null)
    {
        Console.WriteLine("-> Part not yet implemented. Press any key to return to part selection.");
        Console.ReadKey();
        continue;
    }

    try
    {
        await (Task)method.Invoke(instance, [projectPath]);

        if (SELECTED_DAY > 0 && SELECTED_PART > 0)
        {
            break;
        }

        Console.WriteLine("\n-> Press any key to return to day selection.");
    }
    catch (TargetInvocationException ex)
    {
        Console.WriteLine($"-> An error occurred while executing the solution: {ex.InnerException?.Message}");
    }
    finally
    {
        clazz = null;
    }

    Console.ReadKey();
}
