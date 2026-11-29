if (args.Length < 1)
{
    Console.WriteLine("Must supply a database filename.");
    Environment.Exit(1);
}

var database = Database.Open(args[0]);
Repl.Run(database);
