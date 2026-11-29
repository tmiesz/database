static internal class Repl
{
    public static void Run(Database database)
    {
        while (true)
        {
            PrintPrompt();
            try
            {
                HandleInput(ReadInput(), database);
            }
            catch (DatabaseException e)
            {
                Console.WriteLine(e.Message);
                if (database.Pager.Abort())
                    Console.WriteLine("Transaction rolled back");
            }
        }
    }

    private static void HandleInput(string input, Database database)
    {
        if (input.StartsWith('.'))
        {
            CommandExecutor.HandleMetaInput(input, database);
            return;
        }

        var result = CommandParser.Parse(input, out var statement);

        switch (result)
        {
            case Outcome.Success:
                break;
            case Outcome.SyntaxError:
                Console.WriteLine("Syntax error. Could not parse statement.");
                return;
            case Outcome.UnrecognizedKeyword:
                Console.WriteLine($"Unrecognized keyword at start of '{input}'.");
                return;
            case Outcome.SizeError:
                Console.WriteLine("String is too long.");
                return;
            case Outcome.NegativeId:
                Console.WriteLine("ID must be positive.");
                return;

        }

        CommandExecutor.Execute(statement, database);
    }

    private static string ReadInput()

    {
        var input = Console.ReadLine();

        if (input is null)
        {
            Console.WriteLine("Error reading input");
            Environment.Exit(1);

            return null;
        }

        else return input;
    }

    private static void PrintPrompt()
    {
        Console.Write("db > ");
    }
}
