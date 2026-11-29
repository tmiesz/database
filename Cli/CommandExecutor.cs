static internal class CommandExecutor
{
    public static void Execute(Statement statement, Database database)
    {
        switch (statement.Kind)
        {
            case Kind.INSERT:
                {
                    var result = database.Insert(statement.Row!);

                    if (result == InsertOutcome.Duplicate)
                        Console.WriteLine("Error: Duplicate key.");
                    else Console.WriteLine("Executed.");

                    break;
                }
            case Kind.SELECT:
                {
                    database.Table.Select();
                    Console.WriteLine("Executed.");
                    break;
                }
            case Kind.BEGIN:
                {
                    var result = database.Pager.Begin();
                    if (result == TransactionOutcome.AlreadyOpen)
                        Console.WriteLine("Error: Transaction already open.");
                    else Console.WriteLine("Executed.");
                    break;
                }
            case Kind.COMMIT:
                {
                    var result = database.Pager.Commit();
                    if (result == TransactionOutcome.NotOpen)
                        Console.WriteLine("Error: No transaction open.");
                    else Console.WriteLine("Executed.");
                    break;
                }
            case Kind.ROLLBACK:
                {
                    var result = database.Pager.Rollback();
                    if (result == TransactionOutcome.NotOpen)
                        Console.WriteLine("Error: No transaction open.");
                    else Console.WriteLine("Executed.");
                    break;
                }
            default:
                Console.WriteLine("Unrecognized command.");
                break;
        }

        database.Pager.CompleteStatement();
    }

    public static void HandleMetaInput(string input, Database database)
    {
        var command = input[1..];

        switch (command)
        {
            case "exit":
                database.Close();
                Environment.Exit(0);
                break;
            case "constants":
                ConstantsPrinter.Print(database.Table.Tree.Layout);
                break;
            case "btree":
                Console.WriteLine("Tree:");
                database.Table.Tree.PrintTree(database.Table.RootPageNumber, 0, TableKey.Format);
                break;
            case "index":
                Console.WriteLine("Index:");
                database.UsernameIndex.PrintTree(database.UsernameIndex.RootPageNumber, 0, UsernameKey.Format);
                break;
            case "dirty":
                var dirtyPages = database.Pager.GetDirtyPages();
                Console.WriteLine(dirtyPages.Count > 0
                        ? "Dirty pages: " + string.Join(", ", dirtyPages)
                        : "Dirty pages: none");
                break;
            default:
                Console.WriteLine($"Unrecognized command '{input}'.");
                return;
        }

    }
}
