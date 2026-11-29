if (args.Length < 1)
{
    Console.WriteLine("Must supply a database filename.");
    Environment.Exit(1);
}

Database database;

try
{
    database = Database.Open(args[0]);

}
catch (DatabaseException e)
{
    Console.WriteLine(e.Message);
    Environment.Exit(1);
    return;
}

Repl.Run(database);
