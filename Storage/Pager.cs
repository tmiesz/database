internal class Pager
{
    private string FileName { get; }
    private string JournalFileName => Journal.FileName;
    private Journal Journal { get; }
    private FileStream FileStream { get; }
    private Page?[] Pages { get; } = new Page?[Constants.MAX_PAGES];
    public int PageCount { get; private set; }
    public bool IsTransactionOpen { get; private set; }

    public Pager(string fileName)
    {
        FileName = fileName;
        FileStream = new FileStream(
                FileName,
                FileMode.OpenOrCreate,
                FileAccess.ReadWrite
                );
        Journal = new Journal(fileName);
        Recover();
        var length = FileStream.Length;
        if (length % Constants.PAGE_SIZE != 0)
            throw new DatabaseException("Db file is not a whole number of pages. Corrupt file.");
        PageCount = (int)(length / Constants.PAGE_SIZE);
    }


    public Page RetrievePage(int pageNumber)
    {
        if (pageNumber >= Constants.MAX_PAGES)
            throw new DatabaseException($"Tried to fetch page number out of bounds. {pageNumber} > {Constants.MAX_PAGES - 1}");

        byte[] buffer;
        var page = Pages[pageNumber];

        if (page is not null)
            return page;

        buffer = new byte[Constants.PAGE_SIZE];

        var offset = pageNumber * Constants.PAGE_SIZE;
        FileStream.Seek(offset, SeekOrigin.Begin);

        _ = FileStream.Read(buffer, 0, Constants.PAGE_SIZE);

        page = new Page(pageNumber, buffer);
        Pages[pageNumber] = page;

        if (pageNumber >= PageCount)
            PageCount = pageNumber + 1;

        return page;
    }

    public void Flush(int pageNumber)
    {
        var page = Pages[pageNumber];

        if (page is null)
            throw new DatabaseException($"Page {pageNumber} is not loaded");

        var offset = pageNumber * Constants.PAGE_SIZE;
        FileStream.Seek(offset, SeekOrigin.Begin);

        FileStream.Write(page.Data, 0, Constants.PAGE_SIZE);
    }

    public int GetUnusedPageNumber()
    {
        return PageCount;
    }

    public List<int> GetDirtyPages()
    {
        var pages = new List<int>();

        foreach (var page in Pages)
        {
            if (page is not null && page.IsDirty)
                pages.Add(page.PageNumber);
        }

        return pages;
    }

    public TransactionOutcome Begin()
    {
        if (IsTransactionOpen)
            return TransactionOutcome.AlreadyOpen;

        IsTransactionOpen = true;

        return TransactionOutcome.Success;
    }

    public TransactionOutcome Commit()
    {
        if (!IsTransactionOpen)
            return TransactionOutcome.NotOpen;

        WritePages();

        IsTransactionOpen = false;

        return TransactionOutcome.Success;
    }

    public void CompleteStatement()
    {
        if (IsTransactionOpen)
            return;

        WritePages();
    }

    public TransactionOutcome Rollback()
    {
        if (!IsTransactionOpen)
            return TransactionOutcome.NotOpen;

        var pages = GetDirtyPages();

        foreach (var page in pages)
            Pages[page] = null;

        PageCount = (int)(FileStream.Length / Constants.PAGE_SIZE);

        IsTransactionOpen = false;

        return TransactionOutcome.Success;
    }

    public void Close()
    {
        FileStream.Dispose();
    }

    public bool Abort()
    {
        var wasOpen = IsTransactionOpen;

        foreach (var page in GetDirtyPages())
            Pages[page] = null;

        PageCount = (int)(FileStream.Length / Constants.PAGE_SIZE);
        IsTransactionOpen = false;

        return wasOpen;
    }

    private void WritePages()
    {
        var pages = GetDirtyPages();
        if (pages.Count == 0)
            return;

        var originalPageCount = (int)FileStream.Length / Constants.PAGE_SIZE;
        Journal.Write(FileStream, pages, originalPageCount);
        CrashPoint.At("after-journal-header");

        for (int i = 0; i < pages.Count; i++)
        {
            Flush(pages[i]);

            if (i == 0)
                CrashPoint.At("after-first-page-write");
        }

        FileStream.Flush(true);

        CrashPoint.At("after-database-written");
        File.Delete(JournalFileName);

        foreach (var page in pages)
            Pages[page]!.ClearDirty();
    }

    private void Recover()
    {
        if (!File.Exists(JournalFileName))
            return;

        using (var journal = new FileStream(JournalFileName, FileMode.Open, FileAccess.Read))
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

                    FileStream.Seek(pageNumber * Constants.PAGE_SIZE, SeekOrigin.Begin);
                    FileStream.Write(record, JournalFormat.JOURNAL_PAGE_DATA_OFFSET, Constants.PAGE_SIZE);
                }
                FileStream.SetLength(originalPageCount * Constants.PAGE_SIZE);
                FileStream.Flush(true);
                CrashPoint.At("after-restore");
            }
        }

        File.Delete(JournalFileName);
    }
}

