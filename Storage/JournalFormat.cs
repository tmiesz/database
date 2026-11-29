internal static class JournalFormat
{
    public const int JOURNAL_MAGIC_OFFSET = 0;
    public const int JOURNAL_ORIGINAL_PAGE_COUNT_OFFSET = JOURNAL_MAGIC_OFFSET + JournalMagicSize;
    public const int JOURNAL_RECORD_COUNT_OFFSET = JOURNAL_ORIGINAL_PAGE_COUNT_OFFSET + JournalOriginalPageCountSize;
    public const int JOURNAL_PAGE_NUMBER_OFFSET = 0;
    public const int JOURNAL_PAGE_DATA_OFFSET = JOURNAL_PAGE_NUMBER_OFFSET + JournalPageNumberSize;
    public const int JOURNAL_HEADER_SIZE = JournalMagicSize + JournalOriginalPageCountSize + JournalRecordCountSize;
    public const int JOURNAL_RECORD_SIZE = JournalPageNumberSize + Constants.PAGE_SIZE;
    public const uint JOURNAL_MAGIC = 0xf0928480;

    private const int JournalMagicSize = 4;
    private const int JournalOriginalPageCountSize = 4;
    private const int JournalRecordCountSize = 4;
    private const int JournalPageNumberSize = 4;
}
