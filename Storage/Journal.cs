internal class Journal(string databaseFileName)
{
    public string FileName { get; } = databaseFileName + ".journal";

    public void Write(FileStream database, List<int> pages, int originalPageCount)
    {
        using var journal = new FileStream(FileName, FileMode.Create, FileAccess.Write);
        CrashPoint.At("after-journal-created");
        journal.Position = JournalFormat.JOURNAL_HEADER_SIZE;

        var original = new byte[Constants.PAGE_SIZE];

        var recordCount = 0;

        foreach (var pageNumber in pages)
        {
            if (pageNumber >= originalPageCount)
                continue;

            database.Seek(pageNumber * Constants.PAGE_SIZE, SeekOrigin.Begin);
            database.ReadExactly(original, 0, Constants.PAGE_SIZE);

            var bytes = BitConverter.GetBytes(pageNumber);
            journal.Write(bytes, 0, bytes.Length);
            journal.Write(original, 0, Constants.PAGE_SIZE);

            recordCount++;
        }

        journal.Flush(true);

        CrashPoint.At("after-journal-records");

        var header = new byte[JournalFormat.JOURNAL_HEADER_SIZE];

        var magicBytes = BitConverter.GetBytes(JournalFormat.JOURNAL_MAGIC);
        Array.Copy(magicBytes, 0, header, JournalFormat.JOURNAL_MAGIC_OFFSET, magicBytes.Length);
        var originalPageCountBytes = BitConverter.GetBytes(originalPageCount);
        Array.Copy(originalPageCountBytes, 0, header, JournalFormat.JOURNAL_ORIGINAL_PAGE_COUNT_OFFSET, originalPageCountBytes.Length);
        var recordCountBytes = BitConverter.GetBytes(recordCount);
        Array.Copy(recordCountBytes, 0, header, JournalFormat.JOURNAL_RECORD_COUNT_OFFSET, recordCountBytes.Length);

        journal.Position = 0;
        journal.Write(header, 0, header.Length);
        journal.Flush(true);
    }
}
