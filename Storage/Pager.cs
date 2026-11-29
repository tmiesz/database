internal class Pager
{
    private string FileName { get; }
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
        Journal.Recover(FileStream);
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
        var page = Pages[pageNumber] ?? throw new InvalidOperationException($"Page {pageNumber} is not loaded");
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

        Abort();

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
        Journal.Delete();

        foreach (var page in pages)
            Pages[page]!.ClearDirty();
    }
}

