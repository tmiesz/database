internal static class HeaderFormat
{

    public const int DB_HEADER_MAGIC_OFFSET = 0;
    public const int DB_HEADER_COUNT_OFFSET = DB_HEADER_MAGIC_OFFSET + DatabaseHeaderMagicSize;
    public const int DB_HEADER_FIRST_ROOT_SLOT_OFFSET = DB_HEADER_COUNT_OFFSET + DatabaseHeaderCountSize;
    public const int DB_HEADER_SIZE = DB_HEADER_FIRST_ROOT_SLOT_OFFSET;
    public const int DB_HEADER_PAGE_NUMBER = 0;
    public const uint DB_HEADER_MAGIC = 0xe1250900;
    public const int TABLE_TREE = 0;
    public const int USERNAME_INDEX_TREE = 1;
    public const int TREE_COUNT = 2;
    public static int RootSlotOffset(int treeNumber)
        => DB_HEADER_FIRST_ROOT_SLOT_OFFSET + treeNumber * DatabaseHeaderRootSlotSize;

    private const int DatabaseHeaderMagicSize = sizeof(uint);
    private const int DatabaseHeaderCountSize = sizeof(uint);
    private const int DatabaseHeaderRootSlotSize = sizeof(uint);
}
