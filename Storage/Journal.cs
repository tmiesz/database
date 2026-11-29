internal class Journal(string databaseFileName)
{
    private string FileName { get; } = databaseFileName + ".journal";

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

    public void Recover(FileStream database)
    {
        if (!File.Exists(FileName))
            return;

        using (var journal = new FileStream(FileName, FileMode.Open, FileAccess.Read))
        {
            var isValid = false;
            var header = new byte[JournalFormat.JOURNAL_HEADER_SIZE];

            if (journal.Length >= JournalFormat.JOURNAL_HEADER_SIZE)
            {
                journal.ReadExactly(header, 0, header.Length);
                isValid = BitConverter.ToUInt32(header, JournalFormat.JOURNAL_MAGIC_OFFSET) == JournalFormat.JOURNAL_MAGIC;
            }

            if (isValid)
            {
                var originalPageCount = BitConverter.ToInt32(header, JournalFormat.JOURNAL_ORIGINAL_PAGE_COUNT_OFFSET);
                var recordCount = BitConverter.ToInt32(header, JournalFormat.JOURNAL_RECORD_COUNT_OFFSET);

                var expectedLength = JournalFormat.JOURNAL_HEADER_SIZE + (long)recordCount * JournalFormat.JOURNAL_RECORD_SIZE;
                if (recordCount < 0
                    || originalPageCount < 0
                    || originalPageCount > Constants.MAX_PAGES
                    || journal.Length != expectedLength)
                    throw new DatabaseException("Journal is damaged: its size does not match its header. Database not changed.");

                var record = new byte[JournalFormat.JOURNAL_RECORD_SIZE];

                for (int i = 0; i < recordCount; i++)
                {
                    journal.ReadExactly(record, 0, record.Length);
                    var pageNumber = BitConverter.ToInt32(record, JournalFormat.JOURNAL_PAGE_NUMBER_OFFSET);

                    if (pageNumber < 0 || pageNumber >= originalPageCount)
                        throw new DatabaseException("Journal is damaged: a record has an invalid page number. Database not changed.");
                }

                journal.Position = JournalFormat.JOURNAL_HEADER_SIZE;

                for (int i = 0; i < recordCount; i++)
                {
                    journal.ReadExactly(record, 0, record.Length);
                    var pageNumber = BitConverter.ToInt32(record, JournalFormat.JOURNAL_PAGE_NUMBER_OFFSET);

                    database.Seek(pageNumber * Constants.PAGE_SIZE, SeekOrigin.Begin);
                    database.Write(record, JournalFormat.JOURNAL_PAGE_DATA_OFFSET, Constants.PAGE_SIZE);
                }
                database.SetLength(originalPageCount * Constants.PAGE_SIZE);
                database.Flush(true);
                CrashPoint.At("after-restore");
            }
        }

        Delete();
    }

    public void Delete()
    {
        File.Delete(FileName);
    }
}
