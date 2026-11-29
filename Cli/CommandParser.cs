static internal class CommandParser
{
    public static Outcome Parse(string input, out Statement statement)
    {
        statement = null!;

        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
            return Outcome.UnrecognizedKeyword;

        if (parts[0].Equals("select", StringComparison.OrdinalIgnoreCase))
        {
            statement = new(Kind.SELECT, null);
            return Outcome.Success;
        }

        if (parts[0].Equals("insert", StringComparison.OrdinalIgnoreCase))
        {
            if (parts.Length != 4)
                return Outcome.SyntaxError;

            if (!long.TryParse(parts[1], out var id))
                return Outcome.SyntaxError;
            if (id < 0) return Outcome.NegativeId;
            if (id > uint.MaxValue) return Outcome.SyntaxError;

            if (!Row.TryCreate((uint)id, parts[2], parts[3], out Row row))
            {
                return Outcome.SizeError;
            }

            statement = new(Kind.INSERT, row);
            return Outcome.Success;
        }

        if (parts[0].Equals("begin", StringComparison.OrdinalIgnoreCase))
        {
            if (parts.Length != 1)
                return Outcome.SyntaxError;

            statement = new(Kind.BEGIN, null);
            return Outcome.Success;
        }

        if (parts[0].Equals("commit", StringComparison.OrdinalIgnoreCase))
        {
            if (parts.Length != 1)
                return Outcome.SyntaxError;

            statement = new(Kind.COMMIT, null);
            return Outcome.Success;
        }

        if (parts[0].Equals("rollback", StringComparison.OrdinalIgnoreCase))
        {
            if (parts.Length != 1)
                return Outcome.SyntaxError;

            statement = new(Kind.ROLLBACK, null);
            return Outcome.Success;
        }

        return Outcome.UnrecognizedKeyword;
    }
}
